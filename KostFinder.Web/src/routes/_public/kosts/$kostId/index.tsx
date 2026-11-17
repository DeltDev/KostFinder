import { useEffect, useState } from "react";
import { createFileRoute } from "@tanstack/react-router";
import { Separator } from "@/components/ui/separator";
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

  // Use matching mock kost or fallback to first
  const kost =
    MOCK_KOSTS.find((k) => k.id === kostId || k.slug === kostId) ??
    MOCK_KOSTS[0];

  const rooms = getMockRoomsForKost(kost.id);
  const mockReviews = getMockReviewsForKost(kost.id);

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
  }, [isAuthenticated, user?.fullName, kost.id, mockReviews]);

  // One review per user per kost: the user's own review is shown in the
  // write-review card, so it is excluded from the public review list.
  const reviews = userReview
    ? mockReviews.filter((rev) => rev.id !== userReview.id)
    : mockReviews;
  const reviewSummary = getMockReviewSummary(kost.id);

  const handleSaveReview = (reviewData: CreateKostReviewFormValues) => {
    const isEdit = !!userReview;
    setUserReview({
      id: userReview?.id ?? `local-review-${Date.now()}`,
      kostId: kost.id,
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

  const galleryImages = [
    kost.primaryImage,
    ...(kost.images ?? []),
    "https://images.unsplash.com/photo-1598928506311-c55ded91a20c?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?auto=format&fit=crop&w=800&q=80",
    "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?auto=format&fit=crop&w=800&q=80",
  ].slice(0, 5);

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
            contactWhatsApp={kost.contactWhatsApp}
            kostName={kost.name}
          />

          <Separator />

          {/* 1 Review per User: Write Review or User Review Card with Edit & Delete */}
          <KostDetailReviews
            kostId={kost.id}
            kostName={kost.name}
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
