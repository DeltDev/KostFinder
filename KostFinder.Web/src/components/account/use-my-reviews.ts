import { getApiReviewsMeQueryKey } from "@/api/@tanstack/react-query.gen";
import { getApiReviewsMe } from "@/api/sdk.gen";
import type { ReviewDto } from "@/api/types.gen";
import { useInfiniteQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export interface UseMyReviewsOptions {
  searchTerm?: string;
  rating?: number;
  maxRating?: number;
  kostId?: string;
  pageSize?: number;
  enabled?: boolean;
}

/**
 * Loads reviews written by the currently authenticated user page by page using infinite scrolling.
 *
 * Scoped to the caller's user token. Deduplicates items across loaded pages to guarantee
 * stable identity when items shift during concurrent mutations.
 */
export function useMyReviews({
  searchTerm,
  rating,
  maxRating,
  kostId,
  pageSize = 10,
  enabled = true,
}: UseMyReviewsOptions = {}) {
  const query = useInfiniteQuery({
    queryKey: getApiReviewsMeQueryKey({
      query: {
        SearchTerm: searchTerm || undefined,
        Rating: rating,
        MaxRating: maxRating,
        KostId: kostId,
        PageSize: pageSize,
      },
    }),
    queryFn: async ({ pageParam, signal }) => {
      const { data } = await getApiReviewsMe({
        query: {
          SearchTerm: searchTerm || undefined,
          Rating: rating,
          MaxRating: maxRating,
          KostId: kostId,
          PageSize: pageSize,
          PageNumber: pageParam,
        },
        signal,
        throwOnError: true,
      });

      return data;
    },
    initialPageParam: 1,
    getNextPageParam: (lastPage) =>
      lastPage.hasNextPage ? (lastPage.pageNumber ?? 1) + 1 : undefined,
    enabled,
  });

  const items = useMemo(() => {
    const seen = new Set<string>();
    const merged: ReviewDto[] = [];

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
  const totalPages = query.data?.pages[0]?.totalPages ?? 0;
  const isAllFetched =
    !query.isLoading &&
    !query.hasNextPage &&
    items.length > 0;

  return {
    ...query,
    items,
    totalCount,
    totalPages,
    isAllFetched,
  };
}
