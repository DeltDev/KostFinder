import { describe, expect, it } from "vitest";
import { editUserRoleSchema } from "./edit-user-role-dialog.schema";

function messagesFor(role: unknown): string[] {
  const result = editUserRoleSchema.safeParse({ role });
  return result.success
    ? []
    : result.error.issues.map((issue) => issue.message);
}

describe("editUserRoleSchema", () => {
  it("accepts every supported role", () => {
    for (const role of ["Admin", "HumanResources", "KostOwner", "User"]) {
      expect(editUserRoleSchema.safeParse({ role }).success).toBe(true);
    }
  });

  it("rejects an unknown role", () => {
    expect(messagesFor("SuperAdmin")).toEqual(["Pilih hak akses yang valid."]);
  });

  it("rejects a missing role", () => {
    expect(messagesFor(undefined)).toEqual(["Pilih hak akses yang valid."]);
  });
});
