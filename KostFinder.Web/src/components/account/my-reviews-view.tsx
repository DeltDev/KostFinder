import { useRef, useState } from "react";
import type { PublicReviewDto, ReviewDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import {
  Empty,
  EmptyContent,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Skeleton } from "@/components/ui/skeleton";
import {
  DeleteKostReviewDialog,
  KostReviewDialog,
} from "@/components/kosts";
import { useDebounceValue, useInfiniteScroll } from "@/hooks";
import { accountMessages, accountValueMessages } from "@/i18n/messages/portal";
import { Link } from "@tanstack/react-router";
import {
  AlertCircle,
  CheckCircle2,
  FilterX,
  Loader2,
  MessageSquareQuote,
  RotateCcw,
  Search,
  Star,
  X,
} from "lucide-react";
import { useIntl } from "react-intl";
import { MyReviewCard } from "./my-review-card";
import { useMyReviews } from "./use-my-reviews";

export function MyReviewsView() {
  const intl = useIntl();
  const [searchQuery, setSearchQuery] = useState("");
  const [ratingFilter, setRatingFilter] = useState<string>("all");
  const [editingReview, setEditingReview] = useState<ReviewDto | null>(null);
  const [deletingReview, setDeletingReview] = useState<ReviewDto | null>(null);

  // Debounce search query so API calls are throttled while user is typing
  const debouncedSearchTerm = useDebounceValue(searchQuery, 300);

  const selectedRating = ratingFilter !== "all" ? Number(ratingFilter) : undefined;

  const {
    items,
    totalCount,
    isAllFetched,
    fetchNextPage,
    hasNextPage,
    isFetchingNextPage,
    isLoading,
    isError,
    refetch,
  } = useMyReviews({
    searchTerm: debouncedSearchTerm,
    rating: selectedRating,
    pageSize: 10,
  });

  // Infinite scroll sentinel observed with debounce to throttle rapid scroll events
  const sentinelRef = useRef<HTMLDivElement | null>(null);
  useInfiniteScroll(sentinelRef, {
    onLoadMore: () => {
      if (hasNextPage && !isFetchingNextPage) {
        fetchNextPage();
      }
    },
    enabled: Boolean(hasNextPage && !isFetchingNextPage),
    debounceMs: 300,
  });

  const hasActiveFilters = Boolean(searchQuery.trim() || ratingFilter !== "all");

  const resetFilters = () => {
    setSearchQuery("");
    setRatingFilter("all");
  };

  return (
    <div className="container mx-auto flex max-w-3xl flex-col gap-6 px-4 py-8 sm:px-6">
      {/* Title & Subtitle */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
            {intl.formatMessage(accountMessages.reviewsTitle)}
          </h1>
          <p className="mt-1 text-sm text-muted-foreground">
            {intl.formatMessage(accountMessages.reviewsSubtitle)}
          </p>
        </div>

        {!isLoading && !isError && totalCount > 0 && (
          <Badge variant="secondary" className="self-start sm:self-auto text-xs">
            {intl.formatMessage(accountValueMessages.reviewsTotalCount, {
              count: totalCount,
            })}
          </Badge>
        )}
      </div>

      {/* Search and Rating Filter Bar */}
      <div className="flex flex-col sm:flex-row gap-3">
        <div className="flex-1">
          <InputGroup>
            <InputGroupAddon>
              <Search className="size-4" />
            </InputGroupAddon>
            <InputGroupInput
              placeholder={intl.formatMessage(
                accountMessages.reviewsSearchPlaceholder,
              )}
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  onClick={() => setSearchQuery("")}
                  aria-label="Clear search"
                >
                  <X className="size-4" />
                </InputGroupButton>
              </InputGroupAddon>
            )}
          </InputGroup>
        </div>

        <div className="w-full sm:w-44">
          <Select
            value={ratingFilter}
            onValueChange={(val) => {
              if (val) setRatingFilter(val);
            }}
          >
            <SelectTrigger className="w-full">
              <SelectValue>
                {ratingFilter === "all"
                  ? intl.formatMessage(accountMessages.reviewsFilterAll)
                  : intl.formatMessage(accountValueMessages.reviewsFilterStars, {
                      rating: Number(ratingFilter),
                    })}
              </SelectValue>
            </SelectTrigger>
            <SelectContent>
              <SelectGroup>
                <SelectItem value="all">
                  {intl.formatMessage(accountMessages.reviewsFilterAll)}
                </SelectItem>
                {[5, 4, 3, 2, 1].map((r) => (
                  <SelectItem key={r} value={String(r)}>
                    <span className="flex items-center gap-1.5">
                      <Star className="size-3.5 fill-amber-500 text-amber-500" />
                      <span>
                        {intl.formatMessage(accountValueMessages.reviewsFilterStars, {
                          rating: r,
                        })}
                      </span>
                    </span>
                  </SelectItem>
                ))}
              </SelectGroup>
            </SelectContent>
          </Select>
        </div>
      </div>

      {/* Initial Loading Skeletons */}
      {isLoading && (
        <div className="space-y-4">
          {[1, 2, 3].map((i) => (
            <Card key={i} className="p-5 space-y-4">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-3">
                  <Skeleton className="size-10 rounded-lg" />
                  <div className="space-y-1.5">
                    <Skeleton className="h-5 w-40" />
                    <Skeleton className="h-3 w-24" />
                  </div>
                </div>
                <Skeleton className="h-4 w-28" />
              </div>
              <Skeleton className="h-12 w-full" />
              <Skeleton className="h-8 w-64" />
            </Card>
          ))}
        </div>
      )}

      {/* Error State */}
      {isError && !isLoading && (
        <Card className="p-6 border-destructive/40 bg-destructive/5 text-center flex flex-col items-center gap-3">
          <AlertCircle className="size-8 text-destructive" />
          <div className="space-y-1">
            <h3 className="font-semibold text-destructive">
              {intl.formatMessage(accountMessages.reviewsLoadError)}
            </h3>
          </div>
          <Button
            variant="outline"
            size="sm"
            onClick={() => refetch()}
            className="gap-2 cursor-pointer mt-1"
          >
            <RotateCcw className="size-3.5" />
            <span>{intl.formatMessage(accountMessages.reviewsRetry)}</span>
          </Button>
        </Card>
      )}

      {/* Empty State when no items */}
      {!isLoading && !isError && items.length === 0 && (
        <>
          {hasActiveFilters ? (
            <Empty className="border bg-card">
              <EmptyHeader>
                <EmptyMedia variant="icon">
                  <FilterX />
                </EmptyMedia>
                <EmptyTitle>
                  {intl.formatMessage(accountMessages.reviewsNoResultsTitle)}
                </EmptyTitle>
                <EmptyDescription>
                  {intl.formatMessage(
                    accountMessages.reviewsNoResultsDescription,
                  )}
                </EmptyDescription>
              </EmptyHeader>
              <EmptyContent>
                <Button variant="outline" onClick={resetFilters}>
                  <RotateCcw className="size-4" />
                  <span>
                    {intl.formatMessage(accountMessages.reviewsResetFilters)}
                  </span>
                </Button>
              </EmptyContent>
            </Empty>
          ) : (
            <Empty className="border bg-card">
              <EmptyHeader>
                <EmptyMedia variant="icon">
                  <MessageSquareQuote />
                </EmptyMedia>
                <EmptyTitle>
                  {intl.formatMessage(accountMessages.reviewsEmptyTitle)}
                </EmptyTitle>
                <EmptyDescription>
                  {intl.formatMessage(accountMessages.reviewsEmptyDescription)}
                </EmptyDescription>
              </EmptyHeader>
              <EmptyContent>
                <Button render={<Link to="/kosts" />} nativeButton={false}>
                  <Search />
                  <span>{intl.formatMessage(accountMessages.reviewsExplore)}</span>
                </Button>
              </EmptyContent>
            </Empty>
          )}
        </>
      )}

      {/* Reviews List with Infinite Scrolling */}
      {!isLoading && items.length > 0 && (
        <div className="space-y-4">
          {items.map((review) => (
            <MyReviewCard
              key={review.id}
              review={review}
              onEdit={(r) => setEditingReview(r)}
              onDelete={(r) => setDeletingReview(r)}
            />
          ))}

          {/* Infinite Scroll Sentinel element */}
          {hasNextPage && <div ref={sentinelRef} className="h-4 w-full" />}

          {/* Loading more spinner */}
          {isFetchingNextPage && (
            <div className="flex items-center justify-center gap-2 py-4 text-sm text-muted-foreground">
              <Loader2 className="size-4 animate-spin text-primary" />
              <span>{intl.formatMessage(accountMessages.reviewsLoadingMore)}</span>
            </div>
          )}

          {/* Manual Load More button fallback for accessibility / keyboard users */}
          {hasNextPage && !isFetchingNextPage && (
            <div className="flex justify-center pt-2">
              <Button
                variant="outline"
                size="sm"
                onClick={() => fetchNextPage()}
                className="cursor-pointer"
              >
                {intl.formatMessage(accountMessages.reviewsLoadMore)}
              </Button>
            </div>
          )}

          {/* All fetched end indicator */}
          {isAllFetched && (
            <div className="flex flex-col items-center justify-center gap-1.5 py-6 text-center text-sm text-muted-foreground">
              <CheckCircle2 className="size-5 text-emerald-500" />
              <span>
                {intl.formatMessage(accountValueMessages.reviewsAllLoaded, {
                  count: totalCount,
                })}
              </span>
            </div>
          )}
        </div>
      )}

      {/* Edit Review Dialog */}
      {editingReview && editingReview.kostId && (
        <KostReviewDialog
          open={Boolean(editingReview)}
          onOpenChange={(open) => {
            if (!open) setEditingReview(null);
          }}
          kostId={editingReview.kostId}
          kostName={editingReview.kostName}
          review={editingReview as PublicReviewDto}
          onSuccess={() => {
            setEditingReview(null);
            refetch();
          }}
        />
      )}

      {/* Delete Review Dialog */}
      {deletingReview && deletingReview.kostId && (
        <DeleteKostReviewDialog
          open={Boolean(deletingReview)}
          onOpenChange={(open) => {
            if (!open) setDeletingReview(null);
          }}
          reviewId={deletingReview.id}
          kostId={deletingReview.kostId}
          kostName={deletingReview.kostName}
          isStaff={false}
        />
      )}
    </div>
  );
}
