import { describe, expect, it } from "vitest";
import { changePasswordSchema } from "./change-password-dialog.schema";

const validPayload = {
  currentPassword: "old-password",
  newPassword: "new-password",
  confirmPassword: "new-password",
};

function messagesFor(
  overrides: Record<string, unknown>,
  path: string,
): string[] {
  const result = changePasswordSchema.safeParse({
    ...validPayload,
    ...overrides,
  });

  return result.success
    ? []
    : result.error.issues
        .filter((issue) => issue.path.join(".") === path)
        .map((issue) => issue.message);
}

describe("changePasswordSchema", () => {
  it("accepts a valid payload", () => {
    expect(changePasswordSchema.safeParse(validPayload).success).toBe(true);
  });

  it("requires the current password", () => {
    expect(messagesFor({ currentPassword: "" }, "currentPassword")).toContain(
      "Password saat ini wajib diisi.",
    );
  });

  it("requires a new password of at least 6 characters", () => {
    expect(messagesFor({ newPassword: "12345" }, "newPassword")).toContain(
      "Password baru minimal 6 karakter.",
    );
  });

  it("requires the confirmation to match the new password", () => {
    expect(
      messagesFor({ confirmPassword: "other-password" }, "confirmPassword"),
    ).toContain("Konfirmasi password tidak cocok.");
  });

  it("rejects a new password equal to the current one", () => {
    expect(
      messagesFor(
        {
          currentPassword: "same-password",
          newPassword: "same-password",
          confirmPassword: "same-password",
        },
        "newPassword",
      ),
    ).toContain("Password baru harus berbeda dari password saat ini.");
  });
});
