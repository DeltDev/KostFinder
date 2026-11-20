import { describe, expect, it } from "vitest";
import { getPortalRole } from "./portal-role";

describe("getPortalRole", () => {
  it("returns the admin workspace for an Admin account", () => {
    expect(getPortalRole(["Admin"])).toBe("admin");
  });

  it("returns the HR workspace for HumanResources and HR accounts", () => {
    expect(getPortalRole(["HumanResources"])).toBe("hr");
    expect(getPortalRole(["HR"])).toBe("hr");
  });

  it("returns the owner workspace for a KostOwner account", () => {
    expect(getPortalRole(["KostOwner"])).toBe("owner");
  });

  it("prioritizes admin over HR and owner roles", () => {
    expect(getPortalRole(["KostOwner", "HumanResources", "Admin"])).toBe(
      "admin",
    );
  });

  it("prioritizes HR over the owner role", () => {
    expect(getPortalRole(["KostOwner", "HumanResources"])).toBe("hr");
  });

  it("ignores case when matching roles", () => {
    expect(getPortalRole(["kostowner"])).toBe("owner");
    expect(getPortalRole(["ADMIN"])).toBe("admin");
  });

  it("returns null for regular users and missing roles", () => {
    expect(getPortalRole(["User"])).toBeNull();
    expect(getPortalRole([])).toBeNull();
    expect(getPortalRole(null)).toBeNull();
    expect(getPortalRole(undefined)).toBeNull();
  });
});
