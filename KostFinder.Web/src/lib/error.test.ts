import { describe, expect, it } from "vitest";
import { getErrorMessage } from "./error";

describe("getErrorMessage", () => {
  const fallback = "An unexpected error occurred. Please try again.";

  it("returns the default fallback when the error is empty", () => {
    expect(getErrorMessage()).toBe(fallback);
    expect(getErrorMessage(undefined)).toBe(fallback);
    expect(getErrorMessage(null)).toBe(fallback);
  });

  it("returns a custom fallback when provided", () => {
    expect(getErrorMessage(null, "Gagal menyimpan.")).toBe("Gagal menyimpan.");
  });

  it("returns a non-empty string error as-is, trimmed", () => {
    expect(getErrorMessage("  Server sedang sibuk  ")).toBe(
      "Server sedang sibuk",
    );
  });

  it("falls back when the string error is only whitespace", () => {
    expect(getErrorMessage("   ")).toBe(fallback);
  });

  it("joins an array of error details", () => {
    expect(
      getErrorMessage({ errors: ["Email tidak valid", "", "Password wajib"] }),
    ).toBe("Email tidak valid, Password wajib");
  });

  it("flattens ASP.NET style validation errors", () => {
    expect(
      getErrorMessage({
        errors: {
          Email: ["Email sudah terdaftar"],
          Password: ["Password minimal 6 karakter", "Password terlalu lemah"],
        },
      }),
    ).toBe("Email sudah terdaftar, Password minimal 6 karakter, Password terlalu lemah");
  });

  it("prefers validation details over message and title", () => {
    expect(
      getErrorMessage({
        errors: { Name: ["Nama wajib diisi"] },
        message: "Bad Request",
        title: "One or more validation errors occurred.",
      }),
    ).toBe("Nama wajib diisi");
  });

  it("falls back to message when there are no validation details", () => {
    expect(getErrorMessage({ message: "  Kost tidak ditemukan  " })).toBe(
      "Kost tidak ditemukan",
    );
  });

  it("falls back to title when message is empty", () => {
    expect(getErrorMessage({ message: "   ", title: "Not Found" })).toBe(
      "Not Found",
    );
  });

  it("returns the fallback for non-object errors", () => {
    expect(getErrorMessage(42)).toBe(fallback);
    expect(getErrorMessage(true)).toBe(fallback);
  });
});
