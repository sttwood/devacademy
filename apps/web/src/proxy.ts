import { NextResponse, type NextRequest } from "next/server";
import { isTrustedWebHost } from "@/lib/api-policy";
export function proxy(request: NextRequest) {
  if (!isTrustedWebHost(request.headers.get("host")))
    return NextResponse.json({ title: "Untrusted host" }, { status: 403 });
  return NextResponse.next();
}
export const config = {
  matcher: ["/((?!_next/static|_next/image|favicon.ico).*)"],
};
