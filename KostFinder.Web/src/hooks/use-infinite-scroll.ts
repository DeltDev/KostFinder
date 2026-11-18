import { useEffect, useRef, type RefObject } from "react";

export interface UseInfiniteScrollOptions {
  /** Called once each time the sentinel scrolls into view. */
  onLoadMore: () => void;
  /** Set false to detach the observer (no next page, or a page is already loading). */
  enabled?: boolean;
  /** How early to fire before the sentinel is fully visible. */
  rootMargin?: string;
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
  { onLoadMore, enabled = true, rootMargin = "200px" }: UseInfiniteScrollOptions,
) {
  // Held in a ref so a new callback identity does not rebuild the observer on every render.
  const onLoadMoreRef = useRef(onLoadMore);

  useEffect(() => {
    onLoadMoreRef.current = onLoadMore;
  }, [onLoadMore]);

  useEffect(() => {
    const target = targetRef.current;

    if (!enabled || !target || typeof IntersectionObserver === "undefined") {
      return;
    }

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
          onLoadMoreRef.current();
        }
      },
      { rootMargin },
    );

    observer.observe(target);

    return () => observer.disconnect();
  }, [targetRef, enabled, rootMargin]);
}
