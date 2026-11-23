import { getApiKostsQueryKey } from "@/api/@tanstack/react-query.gen";
import { getApiKosts } from "@/api/sdk.gen";
import type { GetApiKostsData, KostSummaryDto } from "@/api/types.gen";
import { useInfiniteQuery } from "@tanstack/react-query";
import { useMemo } from "react";

/** Number of kosts fetched per page by the public explorer. */
export const KOST_EXPLORER_PAGE_SIZE = 25;

type KostCatalogQuery = Omit<
  NonNullable<GetApiKostsData["query"]>,
  "PageNumber" | "PageSize"
>;

/**
 * Paginated public kost catalog for the explorer sidebar. Pages are loaded on demand and merged
 * into one list; duplicates are dropped because a kost can shift between pages when data changes.
 */
export function useKostExplorerKosts(query: KostCatalogQuery) {
  const baseQuery = { ...query, PageSize: KOST_EXPLORER_PAGE_SIZE };

  const kostQuery = useInfiniteQuery({
    queryKey: getApiKostsQueryKey({ query: baseQuery }),
    initialPageParam: 1,
    queryFn: async ({ pageParam, signal }) => {
      const { data } = await getApiKosts({
        query: { ...baseQuery, PageNumber: pageParam },
        signal,
        throwOnError: true,
      });
      return data;
    },
    getNextPageParam: (lastPage) =>
      lastPage.hasNextPage ? (lastPage.pageNumber ?? 1) + 1 : undefined,
    enabled: !!query.OfficeId,
  });

  const kosts = useMemo<KostSummaryDto[]>(() => {
    const seen = new Set<string>();
    const merged: KostSummaryDto[] = [];

    for (const page of kostQuery.data?.pages ?? []) {
      for (const kost of page.items ?? []) {
        if (!kost.id || seen.has(kost.id)) continue;
        seen.add(kost.id);
        merged.push(kost);
      }
    }

    return merged;
  }, [kostQuery.data]);

  return {
    ...kostQuery,
    kosts,
    totalCount: kostQuery.data?.pages[0]?.totalCount ?? 0,
  };
}
