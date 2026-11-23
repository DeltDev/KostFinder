// @vitest-environment jsdom

import { act, renderHook } from "@testing-library/react";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { useInfiniteScroll } from "./use-infinite-scroll";

describe("useInfiniteScroll", () => {
  let observerCallback: (entries: Partial<IntersectionObserverEntry>[]) => void;
  let observeMock: ReturnType<typeof vi.fn>;
  let disconnectMock: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    vi.useFakeTimers();
    observeMock = vi.fn();
    disconnectMock = vi.fn();

    class MockIntersectionObserver implements IntersectionObserver {
      readonly root: Element | Document | null = null;
      readonly rootMargin: string = "";
      readonly thresholds: ReadonlyArray<number> = [];

      constructor(callback: IntersectionObserverCallback) {
        observerCallback = callback as typeof observerCallback;
      }

      observe = observeMock as unknown as (target: Element) => void;
      disconnect = disconnectMock as unknown as () => void;
      unobserve = vi.fn() as unknown as (target: Element) => void;
      takeRecords = (() => []) as unknown as () => IntersectionObserverEntry[];
    }

    globalThis.IntersectionObserver = MockIntersectionObserver as unknown as typeof IntersectionObserver;
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("observes the target element when enabled", () => {
    const el = document.createElement("div");
    const targetRef = { current: el };
    const onLoadMore = vi.fn();

    renderHook(() => useInfiniteScroll(targetRef, { onLoadMore, enabled: true }));

    expect(observeMock).toHaveBeenCalledWith(el);
  });

  it("does not observe when enabled is false or target is null", () => {
    const targetRef = { current: null };
    const onLoadMore = vi.fn();

    renderHook(() => useInfiniteScroll(targetRef, { onLoadMore, enabled: true }));
    expect(observeMock).not.toHaveBeenCalled();

    const el = document.createElement("div");
    renderHook(() => useInfiniteScroll({ current: el }, { onLoadMore, enabled: false }));
    expect(observeMock).not.toHaveBeenCalled();
  });

  it("calls onLoadMore immediately when intersecting without debounce", () => {
    const el = document.createElement("div");
    const onLoadMore = vi.fn();

    renderHook(() => useInfiniteScroll({ current: el }, { onLoadMore, enabled: true }));

    act(() => {
      observerCallback([{ isIntersecting: true }]);
    });

    expect(onLoadMore).toHaveBeenCalledTimes(1);
  });

  it("debounces onLoadMore calls when debounceMs is provided", () => {
    const el = document.createElement("div");
    const onLoadMore = vi.fn();

    renderHook(() =>
      useInfiniteScroll({ current: el }, { onLoadMore, enabled: true, debounceMs: 300 }),
    );

    act(() => {
      observerCallback([{ isIntersecting: true }]);
    });

    expect(onLoadMore).not.toHaveBeenCalled();

    act(() => {
      vi.advanceTimersByTime(299);
    });
    expect(onLoadMore).not.toHaveBeenCalled();

    act(() => {
      vi.advanceTimersByTime(1);
    });
    expect(onLoadMore).toHaveBeenCalledTimes(1);
  });

  it("resets debounce timer on rapid intersection events", () => {
    const el = document.createElement("div");
    const onLoadMore = vi.fn();

    renderHook(() =>
      useInfiniteScroll({ current: el }, { onLoadMore, enabled: true, debounceMs: 300 }),
    );

    act(() => {
      observerCallback([{ isIntersecting: true }]);
      vi.advanceTimersByTime(200);
      observerCallback([{ isIntersecting: true }]);
    });

    act(() => {
      vi.advanceTimersByTime(200);
    });
    expect(onLoadMore).not.toHaveBeenCalled();

    act(() => {
      vi.advanceTimersByTime(100);
    });
    expect(onLoadMore).toHaveBeenCalledTimes(1);
  });

  it("disconnects observer and clears pending timers on unmount", () => {
    const el = document.createElement("div");
    const onLoadMore = vi.fn();

    const { unmount } = renderHook(() =>
      useInfiniteScroll({ current: el }, { onLoadMore, enabled: true, debounceMs: 300 }),
    );

    act(() => {
      observerCallback([{ isIntersecting: true }]);
    });

    unmount();
    expect(disconnectMock).toHaveBeenCalled();

    act(() => {
      vi.advanceTimersByTime(300);
    });
    expect(onLoadMore).not.toHaveBeenCalled();
  });
});
