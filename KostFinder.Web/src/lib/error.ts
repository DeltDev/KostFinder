import type { ErrorResponse } from "@/api/types.gen";

/**
 * Extracts a user-friendly error message from an ErrorResponse or generic error.
 */
export function getErrorMessage(
  error: ErrorResponse | Error | unknown,
  fallbackMessage = "An unexpected error occurred. Please try again.",
): string {
  if (!error || typeof error !== "object") return fallbackMessage;

  const err = error as Record<string, unknown>;

  const errors = Array.isArray(err.errors)
    ? err.errors
    : err.errors && typeof err.errors === "object"
      ? Object.values(err.errors).flat()
      : [];

  const details = errors.filter(Boolean).join(", ");
  if (details) return details;

  if (typeof err.message === "string" && err.message.trim()) {
    return err.message;
  }

  if (typeof err.detail === "string" && err.detail.trim()) {
    return err.detail;
  }

  if (typeof err.title === "string" && err.title.trim()) {
    return err.title;
  }

  return fallbackMessage;
}
