import { describe, expect, it } from "vitest";
import { updateNameSchema } from "./update-name-dialog.schema";

function messagesFor(fullName: string): string[] {
  const result = updateNameSchema.safeParse({ fullName });
  return result.success ? [] : result.error.issues.map((issue) => issue.message);
}

describe("updateNameSchema", () => {
  it("trims the full name", () => {
    expect(updateNameSchema.parse({ fullName: "  Budi Santoso  " })).toEqual({
      fullName: "Budi Santoso",
    });
  });

  it("requires a non-empty full name", () => {
    expect(messagesFor("   ")).toContain("Nama lengkap wajib diisi.");
  });

  it("caps the full name at 150 characters", () => {
    expect(updateNameSchema.safeParse({ fullName: "a".repeat(150) }).success).toBe(
      true,
    );
    expect(messagesFor("a".repeat(151))).toContain(
      "Nama lengkap maksimal 150 karakter.",
    );
  });
});
