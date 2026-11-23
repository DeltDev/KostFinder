import { describe, expect, it } from "vitest";
import { getSafeRedirect, loginSearchSchema } from "./auth-redirect";

describe("getSafeRedirect", () => {
  it("keeps internal absolute paths", () => {
    expect(getSafeRedirect("/manage/kosts")).toBe("/manage/kosts");
    expect(getSafeRedirect("/")).toBe("/");
  });

  it("keeps the query string and hash of the target", () => {
    expect(getSafeRedirect("/manage/kosts?status=Public#list")).toBe(
      "/manage/kosts?status=Public#list",
    );
  });

  it("rejects missing and non-string values", () => {
    expect(getSafeRedirect(undefined)).toBeNull();
    expect(getSafeRedirect(null)).toBeNull();
    expect(getSafeRedirect(42)).toBeNull();
  });

  it("rejects external and protocol-relative URLs", () => {
    expect(getSafeRedirect("https://evil.example")).toBeNull();
    expect(getSafeRedirect("//evil.example")).toBeNull();
    expect(getSafeRedirect("/\\evil.example")).toBeNull();
    expect(getSafeRedirect("manage/kosts")).toBeNull();
  });

  it("rejects control characters and the login page itself", () => {
    expect(getSafeRedirect("/manage\n/kosts")).toBeNull();
    expect(getSafeRedirect("/auth/login")).toBeNull();
    expect(getSafeRedirect("/auth/login?redirect=%2Fmanage")).toBeNull();
  });
});

describe("loginSearchSchema", () => {
  it("parses an optional redirect param", () => {
    expect(loginSearchSchema.parse({})).toEqual({ redirect: undefined });
    expect(loginSearchSchema.parse({ redirect: "/manage/kosts" })).toEqual({
      redirect: "/manage/kosts",
    });
  });

  it("drops non-string redirect values", () => {
    expect(loginSearchSchema.parse({ redirect: 1 })).toEqual({
      redirect: undefined,
    });
  });
});
