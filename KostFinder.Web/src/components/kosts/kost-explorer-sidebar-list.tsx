import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { SidebarContent } from "@/components/ui/sidebar";
import { Skeleton } from "@/components/ui/skeleton";
import { publicKostMessages, publicKostValueMessages } from "@/i18n/messages/public-kosts";
import { useInfiniteScroll } from "@/hooks/use-infinite-scroll";
import { AlertCircle, Loader2, RefreshCw, SearchX } from "lucide-react";
import { useEffect, useRef } from "react";
import { useIntl } from "react-intl";
import { KostExplorerItemCard } from "./kost-explorer-item-card";

export interface KostExplorerSidebarListProps {
  kosts: KostSummaryDto[];
  totalCount: number;
  isLoading: boolean;
  isError: boolean;
  hasNextPage: boolean;
  isFetchingNextPage: boolean;
  onLoadMore: () => void;
  /** Changing this value (a filter/search/office change) scrolls the list back to the top. */
  resetScrollKey: string;
  selectedKost: KostSummaryDto | null;
  selectedOffice: OfficeResponseDto | null;
  onSelectKost: (kost: KostSummaryDto) => void;
  onRetry: () => void;
  onResetFilters: () => void;
}

export function KostExplorerSidebarList({
  kosts,
  totalCount,
  isLoading,
  isError,
  hasNextPage,
  isFetchingNextPage,
  onLoadMore,
  resetScrollKey,
  selectedKost,
  selectedOffice,
  onSelectKost,
  onRetry,
  onResetFilters,
}: KostExplorerSidebarListProps) {
  const intl = useIntl();
  const scrollRef = useRef<HTMLDivElement | null>(null);
  const loadMoreRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (scrollRef.current) scrollRef.current.scrollTop = 0;
  }, [resetScrollKey]);

  useInfiniteScroll(loadMoreRef, {
    onLoadMore,
    enabled: hasNextPage && !isFetchingNextPage && !isLoading && !isError,
  });

  return (
    <SidebarContent
      ref={scrollRef}
      className="flex-1 overflow-y-auto p-3 flex flex-col gap-3"
    >
      {isLoading ? (
        <div className="flex flex-col gap-3">
          {Array.from({ length: 4 }).map((_, i) => (
            <Card
              size="sm"
              key={i}
              className="border-border/60 bg-card"
            >
              <CardContent className="flex flex-row gap-3">
                <Skeleton className="size-24 rounded-xl shrink-0" />
                <div className="flex-1 flex flex-col justify-between py-0.5">
                  <div className="flex flex-col gap-1.5">
                    <Skeleton className="h-4 w-3/4 rounded" />
                    <Skeleton className="h-3 w-1/2 rounded" />
                    <Skeleton className="h-3 w-2/3 rounded" />
                  </div>
                  <div className="pt-2 flex justify-between items-center border-t border-border/40 mt-1.5">
                    <Skeleton className="h-4 w-1/3 rounded" />
                    <Skeleton className="h-5 w-16 rounded-full" />
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      ) : isError ? (
        <div className="flex flex-col items-center justify-center h-64 text-center p-6 gap-3">
          <div className="flex size-12 items-center justify-center rounded-2xl bg-destructive/10 text-destructive">
            <AlertCircle className="size-6" />
          </div>
          <div className="flex flex-col gap-1">
            <h4 className="font-heading font-semibold text-sm text-foreground">
              {intl.formatMessage(publicKostMessages.sidebarListErrorTitle)}
            </h4>
            <p className="text-xs text-muted-foreground max-w-xs leading-relaxed">
              {intl.formatMessage(
                publicKostMessages.sidebarListErrorDescription
              )}
            </p>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={onRetry}
            className="gap-1.5 cursor-pointer mt-1"
          >
            <RefreshCw className="size-3.5" />
            <span>{intl.formatMessage(publicKostMessages.commonRetry)}</span>
          </Button>
        </div>
      ) : kosts.length === 0 ? (
        <div className="flex flex-col items-center justify-center h-64 text-center p-6 gap-3">
          <div className="flex size-12 items-center justify-center rounded-2xl bg-muted text-muted-foreground">
            <SearchX className="size-6" />
          </div>
          <div className="flex flex-col gap-1">
            <h4 className="font-heading font-semibold text-sm text-foreground">
              {intl.formatMessage(publicKostMessages.sidebarListEmptyTitle)}
            </h4>
            <p className="text-xs text-muted-foreground max-w-xs leading-relaxed">
              {intl.formatMessage(
                publicKostMessages.sidebarListEmptyDescription
              )}
            </p>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={onResetFilters}
            className="cursor-pointer mt-1"
          >
            {intl.formatMessage(publicKostMessages.commonResetAllFilters)}
          </Button>
        </div>
      ) : (
        <>
          <div className="flex items-center justify-between px-1 text-[11px] text-muted-foreground">
            <span>
              {intl.formatMessage(
                publicKostValueMessages.listResultSummary,
                { shown: kosts.length, total: totalCount }
              )}
            </span>
          </div>

          <div className="flex flex-col gap-3">
            {kosts.map((kost) => (
              <KostExplorerItemCard
                key={kost.id}
                kost={kost}
                isSelected={selectedKost?.id === kost.id}
                distanceMeters={kost.distanceToOfficeMeters ?? 0}
                selectedOfficeName={selectedOffice?.name}
                onSelect={onSelectKost}
              />
            ))}
          </div>

          {hasNextPage && (
            <div
              ref={loadMoreRef}
              className="flex flex-col items-center gap-1 pt-1"
            >
              {isFetchingNextPage ? (
                <span className="flex items-center gap-1.5 text-[11px] text-muted-foreground">
                  <Loader2 className="size-3.5 animate-spin" />
                  {intl.formatMessage(
                    publicKostMessages.sidebarListLoadingMore
                  )}
                </span>
              ) : (
                <Button
                  variant="ghost"
                  size="sm"
                  onClick={onLoadMore}
                  className="cursor-pointer text-xs"
                >
                  {intl.formatMessage(publicKostMessages.sidebarListLoadMore)}
                </Button>
              )}
            </div>
          )}

          {!hasNextPage && (
            <p className="text-center text-[11px] text-muted-foreground">
              {intl.formatMessage(publicKostMessages.sidebarListAllShown)}
            </p>
          )}
        </>
      )}
    </SidebarContent>
  );
}
