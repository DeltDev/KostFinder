import type { ErrorResponse } from "@/api/types.gen";

/**
 * Extracts a user-friendly error message from an ErrorResponse.
 */
export function getErrorMessage(
  error?: ErrorResponse | null,
  fallbackMessage = "An unexpected error occurred. Please try again.",
): string {
  if (!error) return fallbackMessage;

  const details = error.errors?.filter(Boolean).join(", ");
  if (details) return details;

  if (error.message?.trim()) {
    return error.message.trim();
  }

  return fallbackMessage;
}
