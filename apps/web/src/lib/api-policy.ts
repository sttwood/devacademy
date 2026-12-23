const allowedPaths = new Set([
  "health/live",
  "health/ready",
  "foundation",
  "session",
  "session/pair",
  "settings/theme",
]);
export function isAllowedApiPath(path: string): boolean {
  return allowedPaths.has(path);
}
export function isTrustedWebHost(host: string | null): boolean {
  return host === "127.0.0.1:3000";
}
