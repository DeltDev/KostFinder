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

  const err = error as Record<string, unknown>;

  // Check array of errors first so specific validation issues are displayed
  if (Array.isArray(err.errors) && err.errors.length > 0) {
    const errorList = err.errors.filter(
      (e): e is string => typeof e === "string" && e.trim().length > 0,
    );
    if (errorList.length > 0) {
      return errorList.join(", ");
    }
  }

  // ASP.NET ProblemDetails validation errors dictionary: { Field: ["error1", "error2"] }
  if (err.errors && typeof err.errors === "object" && !Array.isArray(err.errors)) {
    const messages = Object.values(err.errors).flatMap((val) =>
      Array.isArray(val)
        ? val.filter((e): e is string => typeof e === "string" && e.trim().length > 0)
        : [],
    );
    if (messages.length > 0) {
      return messages.join(", ");
    }
  }

  if (typeof err.message === "string" && err.message.trim().length > 0) {
    return err.message;
  }

  if (typeof err.detail === "string" && err.detail.trim().length > 0) {
    return err.detail;
  }

  if (typeof err.title === "string" && err.title.trim().length > 0) {
    return err.title;
  }

  if ("message" in error && typeof (error as Error).message === "string") {
    return (error as Error).message;
  }

  return fallbackMessage;
}

