import { describe, expect, it } from "vitest";
import { createUserSchema } from "./create-user-dialog.schema";

const validUser = {
  fullName: "Budi Santoso",
  email: "budi@example.com",
  password: "secret123",
  role: "KostOwner" as const,
};

function issues(overrides: Record<string, unknown> = {}) {
  const result = createUserSchema.safeParse({ ...validUser, ...overrides });
  return result.success ? [] : result.error.issues;
}

function messagesFor(overrides: Record<string, unknown>, path: string): string[] {
  return issues(overrides)
    .filter((issue) => issue.path.join(".") === path)
    .map((issue) => issue.message);
}

describe("createUserSchema", () => {
  it("accepts a complete valid payload", () => {
    expect(createUserSchema.safeParse(validUser).success).toBe(true);
  });

  it("accepts every supported role", () => {
    for (const role of ["Admin", "HumanResources", "KostOwner", "User"]) {
      expect(createUserSchema.safeParse({ ...validUser, role }).success).toBe(
        true,
      );
    }
  });

  it("requires a full name and caps it at 100 characters", () => {
    expect(messagesFor({ fullName: "" }, "fullName")).toContain(
      "Nama lengkap wajib diisi.",
    );
    expect(createUserSchema.safeParse({ ...validUser, fullName: "a".repeat(100) }).success).toBe(true);
    expect(messagesFor({ fullName: "a".repeat(101) }, "fullName")).toContain(
      "Nama lengkap maksimal 100 karakter.",
    );
  });

  it("rejects an invalid email", () => {
    expect(messagesFor({ email: "not-an-email" }, "email")).toContain(
      "Format email tidak valid.",
    );
  });

  it("requires a password of at least 6 characters", () => {
    expect(messagesFor({ password: "" }, "password")).toContain(
      "Password wajib diisi.",
    );
    expect(messagesFor({ password: "12345" }, "password")).toContain(
      "Password minimal 6 karakter.",
    );
    expect(createUserSchema.safeParse({ ...validUser, password: "123456" }).success).toBe(true);
  });

  it("rejects an unknown role", () => {
    expect(messagesFor({ role: "SuperAdmin" }, "role")).toContain(
      "Pilih hak akses yang valid.",
    );
    expect(messagesFor({ role: undefined }, "role")).toContain(
      "Pilih hak akses yang valid.",
    );
  });
});
