import { useEffect, useState } from "react";

/** Default debounce delay across search and filter inputs (300ms). */
export const DEFAULT_DEBOUNCE_DELAY_MS = 300;

/**
 * Custom hook that returns a debounced version of the passed value.
 *
 * @param value The value to be debounced.
 * @param delayMs Delay in milliseconds before updating the debounced value (defaults to DEFAULT_DEBOUNCE_DELAY_MS).
 * @returns The debounced value.
 */
export function useDebounceValue<T>(
  value: T,
  delayMs: number = DEFAULT_DEBOUNCE_DELAY_MS,
): T {
  const [debouncedValue, setDebouncedValue] = useState<T>(value);

  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedValue(value);
    }, delayMs);

    return () => clearTimeout(timer);
  }, [value, delayMs]);

  return debouncedValue;
}
