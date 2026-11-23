import { useEffect, useRef, type RefObject } from "react";

export interface UseInfiniteScrollOptions {
  /** Called once each time the sentinel scrolls into view. */
  onLoadMore: () => void;
  /** Set false to detach the observer (no next page, or a page is already loading). */
  enabled?: boolean;
  /** How early to fire before the sentinel is fully visible. */
  rootMargin?: string;
  /** Delay in milliseconds to debounce load-more invocations. */
  debounceMs?: number;
}

/**
 * Calls `onLoadMore` when the element behind `targetRef` becomes visible.
 *
 * The observer uses the viewport as its root, which also works when the list lives in an
 * `overflow-auto` panel such as the explorer sidebar: intersection is clipped by scroll ancestors.
 * Lists should still render a "load more" button as a fallback and for keyboard users.
 */
export function useInfiniteScroll(
  targetRef: RefObject<Element | null>,
  {
    onLoadMore,
    enabled = true,
    rootMargin = "200px",
    debounceMs = 0,
  }: UseInfiniteScrollOptions,
) {
  // Held in a ref so a new callback identity does not rebuild the observer on every render.
  const onLoadMoreRef = useRef(onLoadMore);
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(() => {
    onLoadMoreRef.current = onLoadMore;
  }, [onLoadMore]);

  useEffect(() => {
    return () => {
      if (timeoutRef.current) {
        clearTimeout(timeoutRef.current);
      }
    };
  }, []);

  useEffect(() => {
    const target = targetRef.current;

    if (!enabled || !target || typeof IntersectionObserver === "undefined") {
      return;
    }

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
          if (debounceMs > 0) {
            if (timeoutRef.current) {
              clearTimeout(timeoutRef.current);
            }
            timeoutRef.current = setTimeout(() => {
              onLoadMoreRef.current();
            }, debounceMs);
          } else {
            onLoadMoreRef.current();
          }
        }
      },
      { rootMargin },
    );

    observer.observe(target);

    return () => {
      observer.disconnect();
      if (timeoutRef.current) {
        clearTimeout(timeoutRef.current);
      }
    };
  }, [targetRef, enabled, rootMargin, debounceMs]);
}
