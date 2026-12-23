import { type NextRequest } from "next/server";
import { isAllowedApiPath, isTrustedWebHost } from "@/lib/api-policy";

const MAX_BODY_BYTES = 4096;
const ALLOWED_ORIGIN = "http://127.0.0.1:3000";
async function forward(
  request: NextRequest,
  context: { params: Promise<{ path: string[] }> },
) {
  const { path } = await context.params;
  const target = path.join("/");
  if (!isTrustedWebHost(request.headers.get("host")))
    return Response.json({ title: "Untrusted host" }, { status: 403 });
  if (!isAllowedApiPath(target))
    return Response.json({ title: "Unknown capability" }, { status: 404 });
  const mutation = request.method !== "GET";
  if (mutation && request.headers.get("origin") !== ALLOWED_ORIGIN)
    return Response.json({ title: "Untrusted origin" }, { status: 403 });
  if (
    mutation &&
    !request.headers.get("content-type")?.startsWith("application/json")
  )
    return Response.json({ title: "JSON required" }, { status: 415 });
  const headers = new Headers({
    accept: "application/json",
    host: "127.0.0.1:5100",
  });
  for (const name of ["cookie", "content-type", "origin", "x-csrf-token"]) {
    const value = request.headers.get(name);
    if (value) headers.set(name, value);
  }
  let body: Uint8Array | undefined;
  if (mutation && request.body) {
    const reader = request.body.getReader();
    const chunks: Uint8Array[] = [];
    let bytes = 0;
    while (true) {
      const result = await reader.read();
      if (result.done) break;
      bytes += result.value.byteLength;
      if (bytes > MAX_BODY_BYTES) {
        await reader.cancel();
        return Response.json({ title: "Request too large" }, { status: 413 });
      }
      chunks.push(result.value);
    }
    body = new Uint8Array(bytes);
    let offset = 0;
    for (const chunk of chunks) {
      body.set(chunk, offset);
      offset += chunk.byteLength;
    }
  }
  try {
    const upstream = await fetch(`http://127.0.0.1:5100/api/v1/${target}`, {
      method: request.method,
      headers,
      body: body as BodyInit | undefined,
      cache: "no-store",
      redirect: "error",
      signal: AbortSignal.timeout(5000),
    });
    const responseHeaders = new Headers({
      "content-type":
        upstream.headers.get("content-type") ?? "application/json",
      "cache-control": "no-store",
    });
    for (const cookie of upstream.headers.getSetCookie())
      responseHeaders.append("set-cookie", cookie);
    return new Response(upstream.body, {
      status: upstream.status,
      headers: responseHeaders,
    });
  } catch {
    return Response.json(
      { title: "Local API unavailable", status: 503 },
      { status: 503 },
    );
  }
}
export { forward as GET, forward as POST, forward as PUT, forward as DELETE };
