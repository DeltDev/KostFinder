import { useEffect, useMemo, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute, Link } from "@tanstack/react-router";
import { ArrowLeft } from "lucide-react";
import { getApiKostsByIdOptions } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Separator } from "@/components/ui/separator";
import { Skeleton } from "@/components/ui/skeleton";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import {
  getMockReviewsForKost,
  getMockReviewSummary,
  getMockRoomsForKost,
  KostDetailGallery,
  KostDetailHeader,
  KostDetailOverview,
  KostDetailReviews,
  KostDetailRooms,
  KostDetailSidebar,
  MOCK_KOSTS,
  type CreateKostReviewFormValues,
  type MockReviewItem,
} from "@/components/kosts";

export const Route = createFileRoute("/_public/kosts/$kostId/")({
  component: KostDetailPage,
});

function KostDetailPage() {
  const { kostId } = Route.useParams();
  const { user, isAuthenticated } = useAuth();
  const [userReview, setUserReview] = useState<MockReviewItem | null>(null);

  // 1. Fetch live Kost detail from backend API: GET /api/kosts/{id}
  const {
    data: liveKost,
    isLoading,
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
    if (kost?.rooms && kost.rooms.length > 0) {
      return kost.rooms;
    }
    return getMockRoomsForKost(kost?.id);
  }, [kost]);

  const mockReviews = useMemo(() => {
    return getMockReviewsForKost(kost?.id);
  }, [kost?.id]);

  // Auto-detect if current logged-in user already wrote a review in mock data
  useEffect(() => {
    const fullName = user?.fullName;
    if (isAuthenticated && fullName) {
      const existing = mockReviews.find(
        (r) => r.userName.toLowerCase() === fullName.toLowerCase(),
      );
      if (existing) {
        setUserReview(existing);
      }
    }
  }, [isAuthenticated, user?.fullName, kost?.id, mockReviews]);

  // One review per user per kost: the user's own review is shown in the
  // write-review card, so it is excluded from the public review list.
  const reviews = userReview
    ? mockReviews.filter((rev) => rev.id !== userReview.id)
    : mockReviews;
  const reviewSummary = getMockReviewSummary(kost?.id);

  const handleSaveReview = (reviewData: CreateKostReviewFormValues) => {
    const isEdit = !!userReview;
    setUserReview({
      id: userReview?.id ?? `local-review-${Date.now()}`,
      kostId: kost?.id,
      userName: user?.fullName || "Saya",
      userRole: user?.roles?.[0] ? `${user.roles[0]} @ Formulatrix` : undefined,
      rating: reviewData.rating,
      cleanlinessRating: reviewData.cleanlinessRating ?? 5,
      safetyRating: reviewData.safetyRating ?? 5,
      comment: reviewData.comment,
      createdAt: userReview?.createdAt ?? "Baru saja",
      images: reviewData.images.map((img) => img.thumbnailPath || img.imagePath),
    });

    toast.add({
      title: isEdit ? "Ulasan Diperbarui" : "Ulasan Terkirim",
      description: isEdit
        ? "Ulasan Anda berhasil diperbarui."
        : "Terima kasih telah membagikan ulasan Anda.",
      type: "success",
    });
  };

  const handleDeleteReview = () => {
    setUserReview(null);
    toast.add({
      title: "Ulasan Dihapus",
      description: "Ulasan Anda berhasil dihapus.",
      type: "success",
    });
  };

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

  // Not found state
  if (!kost) {
    return (
      <div className="container max-w-lg mx-auto px-4 py-20 text-center space-y-4">
        <h2 className="text-2xl font-bold text-foreground">
          Kost Tidak Ditemukan
        </h2>
        <p className="text-sm text-muted-foreground">
          Kost yang Anda cari tidak ditemukan atau telah dinonaktifkan.
        </p>
        <Button
          variant="outline"
          render={<Link to="/kosts" />}
          className="gap-2 cursor-pointer mt-2"
        >
          <ArrowLeft className="size-4" />
          <span>Kembali ke Peta Pencarian</span>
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
        averageRating={reviewSummary.averageRating}
        totalReviews={reviewSummary.totalReviews}
      />

      {/* Hero Photo Gallery */}
      <KostDetailGallery kostName={kost.name} images={galleryImages} />

      {/* Two Columns: Content Details & Sticky Reservation Card */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 items-start">
        {/* LEFT COLUMN: Main Information */}
        <div className="lg:col-span-2 space-y-10">
          <KostDetailOverview kost={kost} />

          <Separator />

          <KostDetailRooms
            rooms={rooms}
            contactWhatsApp={
              ("contactWhatsApp" in kost ? kost.contactWhatsApp : undefined) ||
              kost.contactNumber
            }
            contactName={kost.contactName}
            kostName={kost.name}
          />

          <Separator />

          {/* 1 Review per User: Write Review or User Review Card with Edit & Delete */}
          <KostDetailReviews
            kostId={kost.id ?? kostId}
            kostName={kost.name || "Kost"}
            reviewSummary={reviewSummary}
            reviews={reviews}
            userReview={userReview}
            onSaveReview={handleSaveReview}
            onDeleteReview={handleDeleteReview}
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
