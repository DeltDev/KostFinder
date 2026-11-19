import { describe, expect, it } from "vitest";
import { validationMessages } from "@/i18n/messages/validation";
import { loginSchema } from "./login-form.schema";

function firstError(result: ReturnType<typeof loginSchema.safeParse>) {
  return result.success ? undefined : result.error.issues[0]?.message;
}

describe("loginSchema", () => {
  it("accepts valid credentials", () => {
    expect(
      loginSchema.safeParse({
        email: "user@example.com",
        password: "secret123",
      }).success,
    ).toBe(true);
  });

  it("rejects an invalid email", () => {
    expect(
      firstError(
        loginSchema.safeParse({ email: "not-an-email", password: "secret123" }),
      ),
    ).toBe(validationMessages.emailInvalid.defaultMessage);
  });

  it("requires a password", () => {
    expect(
      firstError(loginSchema.safeParse({ email: "user@example.com", password: "" })),
    ).toBe(validationMessages.passwordRequired.defaultMessage);
  });

  it("requires at least six password characters", () => {
    expect(
      firstError(
        loginSchema.safeParse({ email: "user@example.com", password: "12345" }),
      ),
    ).toBe(validationMessages.passwordMinLength.defaultMessage);
  });
});
