import { useMemo } from "react";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { ArrowLeft } from "lucide-react";
import { getApiKostsByIdOptions } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Separator } from "@/components/ui/separator";
import { Skeleton } from "@/components/ui/skeleton";
import { useAuth } from "@/hooks";
import {
  getMockRoomsForKost,
  KostDetailGallery,
  KostDetailHeader,
  KostDetailOverview,
  KostDetailReviews,
  KostDetailRooms,
  KostDetailSidebar,
  MOCK_KOSTS,
  resolveMyReview,
  useKostReviews,
} from "@/components/kosts";
import { kostDetailMessages } from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";

export const Route = createFileRoute("/_public/kosts/$kostId/")({
  component: KostDetailPage,
});

function KostDetailPage() {
  const intl = useIntl();
  const { kostId } = Route.useParams();
  const { user } = useAuth();

  // 1. Fetch live Kost detail from backend API: GET /api/kosts/{id}
  const {
    data: liveKost,
    isLoading,
    isError,
    refetch,
  } = useQuery({
    ...getApiKostsByIdOptions({ path: { id: kostId } }),
    enabled: !!kostId,
  });

  // Fallback to matching mock kost for testing / local seed fallback
  const mockFallback = useMemo(() => {
    return (
      MOCK_KOSTS.find((k) => k.id === kostId || k.slug === kostId) ?? null
    );
  }, [kostId]);

  const kost = liveKost ?? mockFallback;

  const rooms = useMemo(() => {
    const kostRooms = kost && "rooms" in kost ? kost.rooms : undefined;
    if (kostRooms && kostRooms.length > 0) {
      return kostRooms;
    }
    return getMockRoomsForKost(kost?.id);
  }, [kost]);

  // 2. Fetch the public reviews of this kost: GET /api/reviews/kost/{kostId}
  const reviewQuery = useKostReviews(kost?.id);

  // One review per user in the UI: the author's review is shown in its own card, so it is excluded
  // from the public list.
  const myReview = useMemo(
    () =>
      resolveMyReview(reviewQuery.items, {
        kostId: kost?.id ?? kostId,
        fullName: user?.fullName,
      }),
    [reviewQuery.items, kost?.id, kostId, user?.fullName],
  );

  // Loading skeleton while waiting for backend API
  if (isLoading && !mockFallback) {
    return (
      <div className="container max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6 space-y-8 animate-pulse">
        <div className="space-y-3">
          <Skeleton className="h-6 w-36" />
          <Skeleton className="h-9 w-72" />
          <Skeleton className="h-4 w-96" />
        </div>
        <Skeleton className="h-[360px] sm:h-[420px] w-full rounded-2xl" />
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          <div className="lg:col-span-2 space-y-6">
            <Skeleton className="h-40 w-full rounded-xl" />
            <Skeleton className="h-60 w-full rounded-xl" />
          </div>
          <div className="lg:col-span-1">
            <Skeleton className="h-72 w-full rounded-xl" />
          </div>
        </div>
      </div>
    );
  }

  // Error state
  if (isError && !mockFallback) {
    return (
      <div className="container max-w-lg mx-auto px-4 py-20 text-center space-y-4">
        <h2 className="text-2xl font-bold text-foreground">
          {intl.formatMessage(kostDetailMessages.notFoundTitle)}
        </h2>
        <p className="text-sm text-muted-foreground">
          {intl.formatMessage(kostDetailMessages.notFoundDescription)}
        </p>
        <div className="flex items-center justify-center gap-2 pt-2">
          <Button
            variant="outline"
            render={<Link to="/kosts" />}
            className="gap-2 cursor-pointer"
          >
            <ArrowLeft className="size-4" />
            <span>{intl.formatMessage(kostDetailMessages.backToSearchMap)}</span>
          </Button>
          <Button
            variant="default"
            onClick={() => refetch()}
            className="cursor-pointer"
          >
            {intl.formatMessage(kostDetailMessages.retry)}
          </Button>
        </div>
      </div>
    );
  }

  // Not found state
  if (!kost) {
    return (
      <div className="container max-w-lg mx-auto px-4 py-20 text-center space-y-4">
        <h2 className="text-2xl font-bold text-foreground">
          {intl.formatMessage(kostDetailMessages.notFoundTitle)}
        </h2>
        <p className="text-sm text-muted-foreground">
          {intl.formatMessage(kostDetailMessages.notFoundDescription)}
        </p>
        <Button
          variant="outline"
          render={<Link to="/kosts" />}
          className="gap-2 cursor-pointer mt-2"
        >
          <ArrowLeft className="size-4" />
          <span>{intl.formatMessage(kostDetailMessages.backToSearchMap)}</span>
        </Button>
      </div>
    );
  }

  const galleryImages =
    kost.images && kost.images.length > 0
      ? kost.images
      : "primaryImage" in kost
        ? [kost.primaryImage, ...(kost.images ?? [])]
        : [];

  return (
    <div className="container max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6 space-y-8">
      {/* Top Header, Breadcrumbs & Kost Title Info */}
      <KostDetailHeader
        kost={kost}
        averageRating={Number(
          (reviewQuery.summary?.averageRating ?? 0).toFixed(1),
        )}
        totalReviews={reviewQuery.totalCount}
      />

      {/* Hero Photo Gallery */}
      <KostDetailGallery kostName={kost.name} images={galleryImages} />

      {/* Two Columns: Content Details & Sticky Reservation Card */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        {/* LEFT COLUMN: Main Information */}
        <div className="lg:col-span-2 space-y-10">
          <KostDetailOverview kost={kost} />

          <Separator />

          <KostDetailRooms
            rooms={rooms}
            contactWhatsApp={
              ("contactWhatsApp" in kost ? kost.contactWhatsApp : undefined) ||
              ("contactNumber" in kost ? kost.contactNumber : undefined)
            }
            contactName={"contactName" in kost ? kost.contactName : undefined}
            kostName={kost.name}
          />

          <Separator />

          {/* 1 Review per User: Write Review or User Review Card with Edit & Delete */}
          <KostDetailReviews
            kostId={kost.id ?? kostId}
            kostName={kost.name || "Kost"}
            summary={reviewQuery.summary}
            totalCount={reviewQuery.totalCount}
            reviews={reviewQuery.items}
            myReview={myReview}
            isLoading={reviewQuery.isLoading}
            isError={reviewQuery.isError}
            onRetry={() => reviewQuery.refetch()}
            hasNextPage={reviewQuery.hasNextPage}
            isFetchingNextPage={reviewQuery.isFetchingNextPage}
            onLoadMore={() => reviewQuery.fetchNextPage()}
          />
        </div>

        {/* RIGHT COLUMN: Sticky Reservation Card */}
        <div className="lg:col-span-1">
          <KostDetailSidebar kost={kost} />
        </div>
      </div>
    </div>
  );
}
