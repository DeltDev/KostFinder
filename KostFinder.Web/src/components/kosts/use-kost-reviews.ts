import { getApiReviewsKostByKostIdQueryKey } from "@/api/@tanstack/react-query.gen";
import { getApiReviewsKostByKostId } from "@/api/sdk.gen";
import type { PublicReviewDto } from "@/api/types.gen";
import { useInfiniteQuery } from "@tanstack/react-query";
import { useMemo } from "react";
import { summarizeReviews } from "./utils";

/**
 * The public review listing of one kost, loaded 15 reviews per page (API default 25, max 50), newest
 * first. Pages are merged into one deduplicated list, and the summary approximates the score
 * from the loaded reviews only.
 *
 * The endpoint is anonymous, so this hook works on the public kost page before sign-in.
 */
export function useKostReviews(kostId?: string) {
  const query = useInfiniteQuery({
    queryKey: getApiReviewsKostByKostIdQueryKey({
      path: { kostId: kostId ?? "" },
    }),
    queryFn: async ({ pageParam, signal }) => {
      const { data } = await getApiReviewsKostByKostId({
        path: { kostId: kostId ?? "" },
        query: { PageNumber: pageParam, PageSize: 15 },
        signal,
        throwOnError: true,
      });

      return data;
    },
    initialPageParam: 1,
    getNextPageParam: (lastPage) =>
      lastPage.hasNextPage ? (lastPage.pageNumber ?? 1) + 1 : undefined,
    enabled: !!kostId,
  });

  // A new review shifts the pages, so a review can appear on two pages while the list is being
  // refreshed; deduplicating by id keeps React keys and the summary stable.
  const items = useMemo(() => {
    const seen = new Set<string>();
    const merged: PublicReviewDto[] = [];

    for (const page of query.data?.pages ?? []) {
      for (const review of page.items ?? []) {
        if (!review.id || seen.has(review.id)) continue;

        seen.add(review.id);
        merged.push(review);
      }
    }

    return merged;
  }, [query.data]);

  const totalCount = query.data?.pages[0]?.totalCount ?? items.length;
  const pageSize = query.data?.pages[0]?.pageSize ?? 0;
  const summary = useMemo(() => summarizeReviews(items), [items]);

  return { ...query, items, totalCount, pageSize, summary };
}
