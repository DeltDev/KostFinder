import { act, renderHook } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { useIsMobile } from "./use-mobile";

const MOBILE_BREAKPOINT = 768;

function setViewportWidth(width: number) {
  Object.defineProperty(window, "innerWidth", {
    configurable: true,
    writable: true,
    value: width,
  });
}

function mockMatchMedia() {
  const listeners = new Set<() => void>();
  const removeEventListener = vi.fn((_: string, listener: () => void) => {
    listeners.delete(listener);
  });

  vi.spyOn(window, "matchMedia").mockReturnValue({
    matches: false,
    media: "",
    onchange: null,
    addEventListener: (_: string, listener: () => void) => {
      listeners.add(listener);
    },
    removeEventListener,
    addListener: () => {},
    removeListener: () => {},
    dispatchEvent: () => false,
  } as unknown as MediaQueryList);

  return {
    removeEventListener,
    emitChange: () => listeners.forEach((listener) => listener()),
  };
}

describe("useIsMobile", () => {
  it("reports a mobile viewport below the breakpoint", () => {
    mockMatchMedia();
    setViewportWidth(MOBILE_BREAKPOINT - 1);

    const { result } = renderHook(() => useIsMobile());

    expect(result.current).toBe(true);
  });

  it("reports a desktop viewport at or above the breakpoint", () => {
    mockMatchMedia();
    setViewportWidth(MOBILE_BREAKPOINT);

    const { result } = renderHook(() => useIsMobile());

    expect(result.current).toBe(false);
  });

  it("updates when the media query changes", () => {
    const media = mockMatchMedia();
    setViewportWidth(1280);

    const { result } = renderHook(() => useIsMobile());
    expect(result.current).toBe(false);

    setViewportWidth(480);
    act(() => media.emitChange());

    expect(result.current).toBe(true);
  });

  it("removes the media query listener on unmount", () => {
    const media = mockMatchMedia();

    const { unmount } = renderHook(() => useIsMobile());
    unmount();

    expect(media.removeEventListener).toHaveBeenCalledTimes(1);
  });
});
