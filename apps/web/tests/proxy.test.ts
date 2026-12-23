import { describe, it, expect } from "vitest";
import { isAllowedApiPath, isTrustedWebHost } from "@/lib/api-policy";
describe("local API policy", () => {
  it("should reject an arbitrary target when a caller selects an unregistered path", () => {
    expect(isAllowedApiPath("http://example.com")).toBe(false);
    expect(isAllowedApiPath("../settings/theme")).toBe(false);
    expect(isAllowedApiPath("sql/execute")).toBe(false);
  });
  it("should allow only the exact loopback authority when validating a host", () => {
    expect(isTrustedWebHost("127.0.0.1:3000")).toBe(true);
    expect(isTrustedWebHost("localhost:3000")).toBe(false);
    expect(isTrustedWebHost("malicious.example:3000")).toBe(false);
  });
  it("should allow the health and protected foundation routes when their paths are exact", () => {
    expect(isAllowedApiPath("health/live")).toBe(true);
    expect(isAllowedApiPath("session/pair")).toBe(true);
    expect(isAllowedApiPath("foundation")).toBe(true);
  });
});
