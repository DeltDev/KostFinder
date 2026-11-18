import { describe, expect, it } from "vitest";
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
    ).toBe("Please enter a valid email address.");
  });

  it("requires a password", () => {
    expect(
      firstError(loginSchema.safeParse({ email: "user@example.com", password: "" })),
    ).toBe("Password is required.");
  });

  it("requires at least six password characters", () => {
    expect(
      firstError(
        loginSchema.safeParse({ email: "user@example.com", password: "12345" }),
      ),
    ).toBe("Password must be at least 6 characters.");
  });
});
