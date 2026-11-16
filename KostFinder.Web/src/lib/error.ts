/**
 * Extracts a user-friendly error message from an ErrorResponse, ValidationProblemDetails, or unknown error.
 */
export function getErrorMessage(
  error?: unknown,
  fallbackMessage = "An unexpected error occurred. Please try again.",
): string {
  if (!error) return fallbackMessage;

  if (typeof error === "string") {
    return error.trim() || fallbackMessage;
  }

  if (typeof error === "object") {
    const err = error as {
      message?: string | null;
      title?: string | null;
      errors?: Array<string> | Record<string, string[]> | null;
    };

    if (Array.isArray(err.errors)) {
      const details = err.errors.filter(Boolean).join(", ");
      if (details) return details;
    } else if (err.errors && typeof err.errors === "object") {
      const messages = Object.values(err.errors).flat().filter(Boolean);
      if (messages.length > 0) return messages.join(", ");
    }

    if (err.message?.trim()) {
      return err.message.trim();
    }

    if (err.title?.trim()) {
      return err.title.trim();
    }
  }

  return fallbackMessage;
}
