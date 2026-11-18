import { describe, expect, it } from "vitest";
import { editUserSchema } from "./edit-user-dialog.schema";

const validUser = {
  fullName: "Budi Santoso",
  email: "budi@example.com",
};

function issues(overrides: Record<string, unknown> = {}) {
  const result = editUserSchema.safeParse({ ...validUser, ...overrides });
  return result.success ? [] : result.error.issues;
}

function messagesFor(overrides: Record<string, unknown>, path: string): string[] {
  return issues(overrides)
    .filter((issue) => issue.path.join(".") === path)
    .map((issue) => issue.message);
}

/** Builds an email of the requested total length. */
function emailOfLength(length: number): string {
  const domain = "@example.com";
  return "a".repeat(length - domain.length) + domain;
}

describe("editUserSchema", () => {
  it("accepts a complete valid payload and trims the values", () => {
    const parsed = editUserSchema.parse({
      fullName: "  Budi Santoso  ",
      email: "  budi@example.com  ",
    });

    expect(parsed).toEqual({
      fullName: "Budi Santoso",
      email: "budi@example.com",
    });
  });

  it("requires a full name and caps it at 150 characters", () => {
    expect(messagesFor({ fullName: "   " }, "fullName")).toContain(
      "Nama lengkap wajib diisi.",
    );
    expect(
      editUserSchema.safeParse({ ...validUser, fullName: "a".repeat(150) })
        .success,
    ).toBe(true);
    expect(messagesFor({ fullName: "a".repeat(151) }, "fullName")).toContain(
      "Nama lengkap maksimal 150 karakter.",
    );
  });

  it("requires a valid email and caps it at 256 characters", () => {
    expect(messagesFor({ email: "   " }, "email")).toContain(
      "Email wajib diisi.",
    );
    expect(messagesFor({ email: "not-an-email" }, "email")).toContain(
      "Format email tidak valid.",
    );
    expect(
      editUserSchema.safeParse({ ...validUser, email: emailOfLength(256) })
        .success,
    ).toBe(true);
    expect(messagesFor({ email: emailOfLength(257) }, "email")).toContain(
      "Email maksimal 256 karakter.",
    );
  });
});
