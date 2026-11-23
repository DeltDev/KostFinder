import type { PublicReviewDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { useAuth, useInfiniteScroll } from "@/hooks";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { cn } from "cn";
import { useNavigate, useRouterState } from "@tanstack/react-router";
import { getLoginRedirectTarget } from "@/lib/auth-redirect";
import {
  AlertCircle,
  Loader2,
  PencilLine,
  ShieldCheck,
  Sparkles,
  Star,
} from "lucide-react";
import { useRef, useState } from "react";
import { useIntl } from "react-intl";
import { DeleteKostReviewDialog } from "../delete-kost-review-dialog";
import { KostReviewCard } from "../kost-review-card";
import { KostReviewDialog } from "../kost-review-dialog";
import { KostUserReviewCard } from "../kost-user-review-card";
import { getReviewPermissions } from "../review-identity";
import type { KostReviewSummary } from "../types";
import { formatAverage } from "../utils";

export interface KostDetailReviewsProps {
  kostId: string;
  kostName: string;
  /** Averages over the loaded reviews; the API has no aggregate endpoint yet. */
  summary: KostReviewSummary;
  /** Exact number of reviews of this kost, from the paged result. */
  totalCount: number;
  reviews: PublicReviewDto[];
  /** The signed-in author's review, if one could be resolved. */
  myReview: PublicReviewDto | null;
  isLoading?: boolean;
  isError?: boolean;
  onRetry?: () => void;
  hasNextPage?: boolean;
  isFetchingNextPage?: boolean;
  onLoadMore?: () => void;
  className?: string;
}

export function KostDetailReviews({
  kostId,
  kostName,
  summary,
  totalCount,
  reviews,
  myReview,
  isLoading = false,
  isError = false,
  onRetry,
  hasNextPage = false,
  isFetchingNextPage = false,
  onLoadMore,
  className,
}: KostDetailReviewsProps) {
  const intl = useIntl();
  const { user } = useAuth();
  const navigate = useNavigate();
  const currentLocation = useRouterState({ select: (s) => s.location });
  const [isReviewDialogOpen, setIsReviewDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [isEditing, setIsEditing] = useState(false);

  const permissions = getReviewPermissions(user, myReview);

  const loadMoreRef = useRef<HTMLDivElement>(null);
  useInfiniteScroll(loadMoreRef, {
    enabled: hasNextPage && !isFetchingNextPage,
    onLoadMore: () => onLoadMore?.(),
  });

  const otherReviews = myReview
    ? reviews.filter((review) => review.id !== myReview.id)
    : reviews;

  const isPartial = hasNextPage;
  const loadedCount = summary.totalReviews;

  const openWriteDialog = () => {
    if (!permissions.isAuthenticated) {
      navigate({
        to: "/auth/login",
        search: { redirect: getLoginRedirectTarget(currentLocation) },
      });
      return;
    }

    setIsEditing(false);
    setIsReviewDialogOpen(true);
  };

  const openEditDialog = () => {
    setIsEditing(true);
    setIsReviewDialogOpen(true);
  };

  return (
    <section
      id="reviews-section"
      className={cn("space-y-6 scroll-mt-20", className)}
    >
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold tracking-tight text-foreground">
            {intl.formatMessage(kostDetailValueMessages.reviewsHeading, {
              count: totalCount,
            })}
          </h2>
          <p className="text-xs text-muted-foreground mt-0.5">
            {intl.formatMessage(kostDetailMessages.reviewsSubtitle)}
          </p>
        </div>
      </div>

      {/* First load */}
      {isLoading && reviews.length === 0 ? (
        <div className="space-y-4">
          <Skeleton className="h-40 w-full rounded-xl" />
          <Skeleton className="h-28 w-full rounded-xl" />
          <Skeleton className="h-28 w-full rounded-xl" />
        </div>
      ) : isError && reviews.length === 0 ? (
        <Card className="p-4 border-destructive/30 bg-destructive/5 shadow-none">
          <div className="flex items-center justify-between gap-3 text-sm text-destructive">
            <div className="flex items-center gap-2">
              <AlertCircle className="size-4 shrink-0" />
              <span>{intl.formatMessage(kostDetailMessages.reviewsLoadError)}</span>
            </div>
            <Button
              variant="outline"
              size="sm"
              onClick={() => onRetry?.()}
              className="cursor-pointer"
            >
              {intl.formatMessage(kostDetailMessages.retry)}
            </Button>
          </div>
        </Card>
      ) : (
        <>
          {/* Score Overview Box */}
          {totalCount > 0 ? (
            <Card className="p-6 bg-muted/30 border-border/80 shadow-none">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-center">
                <div className="text-center md:border-r border-border/70 pr-4">
                  <div className="text-4xl font-extrabold text-foreground">
                    {formatAverage(summary.averageRating)}
                  </div>
                  <div className="flex items-center justify-center text-amber-500 mt-1">
                    {[...Array(5)].map((_, i) => (
                      <Star key={i} className="size-4 fill-amber-500" />
                    ))}
                  </div>
                  <div className="text-xs text-muted-foreground mt-1">
                    {isPartial
                      ? intl.formatMessage(
                          kostDetailValueMessages.reviewsBasedOnPartial,
                          { loaded: loadedCount, total: totalCount },
                        )
                      : intl.formatMessage(
                          kostDetailValueMessages.reviewsBasedOn,
                          { count: totalCount },
                        )}
                  </div>
                </div>

                <div className="md:col-span-2 space-y-3">
                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <Star className="size-3.5 text-amber-500" />{" "}
                      {intl.formatMessage(kostDetailMessages.reviewsOverall)}
                    </span>
                    <span className="font-bold text-foreground">
                      {formatAverage(summary.averageRating)} / 5.0
                    </span>
                  </div>

                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <Sparkles className="size-3.5 text-primary" />{" "}
                      {intl.formatMessage(kostDetailMessages.reviewsCleanliness)}
                    </span>
                    <span className="font-bold text-foreground">
                      {formatAverage(summary.cleanlinessRating)} / 5.0
                    </span>
                  </div>

                  <div className="flex items-center justify-between text-xs">
                    <span className="flex items-center gap-1.5 text-muted-foreground">
                      <ShieldCheck className="size-3.5 text-emerald-500" />{" "}
                      {intl.formatMessage(kostDetailMessages.reviewsSafety)}
                    </span>
                    <span className="font-bold text-foreground">
                      {formatAverage(summary.safetyRating)} / 5.0
                    </span>
                  </div>
                </div>
              </div>
            </Card>
          ) : (
            <div className="py-6 text-center text-sm text-muted-foreground border border-dashed rounded-lg p-4">
              {intl.formatMessage(kostDetailMessages.reviewsEmpty)}
            </div>
          )}

          {/* Current user's review, or the write-review call to action */}
          {myReview ? (
            <KostUserReviewCard
              review={myReview}
              variant="full"
              onEdit={permissions.canEdit ? openEditDialog : undefined}
              onDelete={
                permissions.canDelete
                  ? () => setIsDeleteDialogOpen(true)
                  : undefined
              }
            />
          ) : permissions.canWrite ? (
            <Card className="p-5 border-primary/30 bg-primary/5 shadow-none space-y-3">
              <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
                <div className="flex items-start gap-3">
                  <div className="size-9 rounded-full bg-primary/10 text-primary flex items-center justify-center shrink-0">
                    <PencilLine className="size-4" />
                  </div>
                  <div className="space-y-0.5">
                    <div className="font-bold text-sm text-foreground">
                      {intl.formatMessage(kostDetailMessages.reviewsCtaTitle)}
                    </div>
                    <p className="text-xs text-muted-foreground leading-relaxed">
                      {intl.formatMessage(
                        kostDetailMessages.reviewsCtaDescription,
                      )}
                    </p>
                    {!permissions.isAuthenticated && (
                      <p className="text-[11px] text-amber-600 font-medium pt-0.5">
                        {intl.formatMessage(
                          kostDetailMessages.reviewsLoginRequired,
                        )}
                      </p>
                    )}
                  </div>
                </div>

                <Button
                  variant="default"
                  size="sm"
                  onClick={openWriteDialog}
                  className="gap-1.5 shrink-0 font-semibold cursor-pointer"
                >
                  <Star className="size-4 fill-amber-500 text-amber-500" />
                  <span>{intl.formatMessage(kostDetailMessages.reviewsWrite)}</span>
                </Button>
              </div>
            </Card>
          ) : null}

          {/* Create / edit dialog */}
          <KostReviewDialog
            open={isReviewDialogOpen}
            onOpenChange={setIsReviewDialogOpen}
            kostId={kostId}
            kostName={kostName}
            review={isEditing ? myReview : null}
          />

          {/* Delete dialog */}
          <DeleteKostReviewDialog
            open={isDeleteDialogOpen}
            onOpenChange={setIsDeleteDialogOpen}
            reviewId={myReview?.id}
            kostId={kostId}
            kostName={kostName}
            isStaff={permissions.isStaff}
          />

          {/* Public review cards */}
          <div className="space-y-4">
            {otherReviews.map((review) => (
              <KostReviewCard
                key={review.id ?? `${review.userName}-${review.createdAt}`}
                review={review}
              />
            ))}
          </div>

          {/* Auto load-more sentinel with a manual fallback */}
          {hasNextPage && (
            <div
              ref={loadMoreRef}
              className="flex flex-col items-center gap-2 pt-2"
            >
              {isFetchingNextPage ? (
                <span className="flex items-center gap-2 text-xs text-muted-foreground">
                  <Loader2 className="size-4 animate-spin" />
                  {intl.formatMessage(kostDetailMessages.reviewsLoadingMore)}
                </span>
              ) : (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => onLoadMore?.()}
                  className="cursor-pointer"
                >
                  {intl.formatMessage(kostDetailMessages.reviewsLoadMore)}
                </Button>
              )}
            </div>
          )}

          {!hasNextPage && totalCount > 0 && otherReviews.length > 0 && (
            <p className="pt-1 text-center text-[11px] text-muted-foreground">
              {intl.formatMessage(kostDetailMessages.reviewsAllShown)}
            </p>
          )}
        </>
      )}
    </section>
  );
}
