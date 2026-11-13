import { MOCK_MANAGED_KOSTS } from "@/components/manage/kosts";
import {
  MOCK_KOST_REVIEWS,
  ManageReviewTable,
  type KostReview,
} from "@/components/manage/reviews";
import { Card, CardContent } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { createFileRoute } from "@tanstack/react-router";
import { useMemo, useState } from "react";

export const Route = createFileRoute("/_authenticated/_manage/manage/reviews/")(
  {
    component: ManageReviewsPage,
  },
);

function ManageReviewsPage() {
  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin") || roles.length === 0;
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const canModerate = isAdmin || isHr;

  const [reviews, setReviews] = useState<KostReview[]>(MOCK_KOST_REVIEWS);

  // Scoped reviews based on role:
  // Admin & HR see all reviews. Kost Owner sees reviews for their properties.
  const scopedReviews = useMemo(() => {
    if (canModerate) {
      return reviews;
    }
    return reviews.filter(
      (r) =>
        r.kostOwnerId === user?.id ||
        (user?.fullName &&
          MOCK_MANAGED_KOSTS.some(
            (k) => k.id === r.kostId && k.ownerName === user.fullName,
          )),
    );
  }, [reviews, canModerate, user]);

  // Available unique kosts for filter dropdown
  const availableKosts = useMemo(() => {
    const map = new Map<string, string>();
    scopedReviews.forEach((r) => {
      map.set(r.kostId, r.kostName);
    });
    return Array.from(map.entries()).map(([id, name]) => ({ id, name }));
  }, [scopedReviews]);

  // Metrics calculation
  const totalReviews = scopedReviews.length;
  const averageRating =
    totalReviews > 0
      ? (
          scopedReviews.reduce((sum, r) => sum + r.rating, 0) / totalReviews
        ).toFixed(1)
      : "0.0";
  const averageCleanliness =
    totalReviews > 0
      ? (
          scopedReviews.reduce((sum, r) => sum + r.cleanlinessRating, 0) /
          totalReviews
        ).toFixed(1)
      : "0.0";
  const averageSafety =
    totalReviews > 0
      ? (
          scopedReviews.reduce((sum, r) => sum + r.safetyRating, 0) /
          totalReviews
        ).toFixed(1)
      : "0.0";
  const lowRatingCount = scopedReviews.filter((r) => r.rating <= 2).length;

  const handleDeleteReview = (id: string) => {
    const target = reviews.find((r) => r.id === id);
    setReviews((prev) => prev.filter((r) => r.id !== id));
    toast.add({
      title: "Ulasan Dihapus",
      description: target
        ? `Ulasan dari ${target.userName} berhasil dihapus dari ${target.kostName}.`
        : "Ulasan telah berhasil dihapus dari sistem.",
      type: "success",
    });
  };

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
      {/* Page Header */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {canModerate ? "Moderasi Ulasan" : "Ulasan Penghuni"}
        </h1>
        <p className="text-xs text-muted-foreground">
          {canModerate
            ? "Pantau dan moderasi ulasan, keluhan, serta rating kepuasan penghuni di seluruh properti kost."
            : "Pantau ulasan dan rating kepuasan penghuni pada properti kost Anda."}
        </p>
      </div>

      {/* Quick Metrics */}
      <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Total Ulasan
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalReviews}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Rating Rata-rata
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {averageRating}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Kebersihan
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {averageCleanliness}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Keamanan
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {averageSafety}
            </div>
          </CardContent>
        </Card>

        <Card className="p-4 col-span-2 sm:col-span-1">
          <CardContent className="p-0 flex flex-col gap-1">
            <span className="text-xs text-muted-foreground font-medium">
              Perlu Moderasi (≤2★)
            </span>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {lowRatingCount}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Reviews Table */}
      <ManageReviewTable
        reviews={scopedReviews}
        onDeleteReview={canModerate ? handleDeleteReview : undefined}
        canModerate={canModerate}
        availableKosts={availableKosts}
      />
    </div>
  );
}
