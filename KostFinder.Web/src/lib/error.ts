import type { ErrorResponse } from "@/api/types.gen";

/**
 * Extracts a user-friendly error message from an ErrorResponse or generic error.
 */
export function getErrorMessage(
  error: ErrorResponse | Error | unknown,
  fallbackMessage = "An unexpected error occurred. Please try again.",
): string {
  if (!error || typeof error !== "object") return fallbackMessage;

  const err = error as ErrorResponse;

  const details = err.errors?.filter(Boolean).join(", ");
  if (details) return details;

  if (typeof err.message === "string" && err.message.trim()) {
    return err.message;
  }

  return fallbackMessage;
}
