import { act, renderHook } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { DEFAULT_DEBOUNCE_DELAY_MS, useDebounceValue } from "./use-debounce";

describe("useDebounceValue", () => {
  beforeEach(() => {
    vi.useFakeTimers();
  });

  it("returns the initial value immediately", () => {
    const { result } = renderHook(() => useDebounceValue("first"));

    expect(result.current).toBe("first");
  });

  it("updates the value only after the delay elapses", () => {
    const { result, rerender } = renderHook(
      ({ value }) => useDebounceValue(value, 300),
      { initialProps: { value: "first" } },
    );

    rerender({ value: "second" });
    act(() => {
      vi.advanceTimersByTime(299);
    });
    expect(result.current).toBe("first");

    act(() => {
      vi.advanceTimersByTime(1);
    });
    expect(result.current).toBe("second");
  });

  it("uses a 300 ms default delay", () => {
    const { result, rerender } = renderHook(
      ({ value }) => useDebounceValue(value),
      { initialProps: { value: "first" } },
    );

    rerender({ value: "second" });
    act(() => {
      vi.advanceTimersByTime(DEFAULT_DEBOUNCE_DELAY_MS - 1);
    });
    expect(result.current).toBe("first");

    act(() => {
      vi.advanceTimersByTime(1);
    });
    expect(result.current).toBe("second");
  });

  it("restarts the timer when the value changes again", () => {
    const { result, rerender } = renderHook(
      ({ value }) => useDebounceValue(value, 300),
      { initialProps: { value: "a" } },
    );

    rerender({ value: "b" });
    act(() => {
      vi.advanceTimersByTime(200);
    });

    rerender({ value: "c" });
    act(() => {
      vi.advanceTimersByTime(299);
    });
    expect(result.current).toBe("a");

    act(() => {
      vi.advanceTimersByTime(1);
    });
    expect(result.current).toBe("c");
  });
});
