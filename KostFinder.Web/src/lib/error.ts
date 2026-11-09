import type { ErrorResponse } from "@/api/types.gen";

/**
 * Extracts a user-friendly error message from an ErrorResponse or generic error.
 */
export function getErrorMessage(
  error: unknown,
  fallbackMessage = "An unexpected error occurred. Please try again.",
): string {
  if (!error || typeof error !== "object") {
    return fallbackMessage;
  }

  const err = error as ErrorResponse;

  if (err.message && err.message.trim().length > 0) {
    return err.message;
  }

  if (Array.isArray(err.errors) && err.errors.length > 0) {
    return err.errors.join(", ");
  }

  if ("message" in error && typeof (error as Error).message === "string") {
    return (error as Error).message;
  }

  return fallbackMessage;
}
