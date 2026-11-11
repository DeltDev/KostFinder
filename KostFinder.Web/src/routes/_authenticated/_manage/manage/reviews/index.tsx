import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { toast } from "@/components/ui/toast";
import {
  MOCK_KOST_REVIEWS,
  MOCK_MANAGED_KOSTS,
  ManageReviewTable,
  type KostReview,
} from "@/components/manage";
import { useAuth } from "@/hooks";
import { createFileRoute } from "@tanstack/react-router";
import {
  MessageSquareQuote,
  Shield,
  Sparkles,
  Star,
  Users,
} from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute(
  "/_authenticated/_manage/manage/reviews/"
)({
  component: ManageReviewsPage,
});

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
    // Filter by Kost Owner
    return reviews.filter(
      (r) =>
        r.kostOwnerId === user?.id ||
        (user?.fullName &&
          MOCK_MANAGED_KOSTS.some(
            (k) => k.id === r.kostId && k.ownerName === user.fullName
          ))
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

  // KPI Metrics Calculation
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
    <div className="container mx-auto flex flex-col gap-8 p-4 py-8 md:p-8">
      {/* Header Bar */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-6">
        <div>
          <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
            {canModerate ? "Ulasan & Moderasi Penghuni" : "Ulasan Penghuni"}
          </h1>
          <p className="text-xs sm:text-sm text-muted-foreground mt-1">
            {canModerate
              ? "Pantau kepuasan penghuni Formulatrix di semua properti, periksa keluhan, dan moderasi/hapus ulasan yang bermasalah atau melanggar kebijakan."
              : "Pantau ulasan dan tingkat kepuasan penghuni pada properti kost Anda untuk terus meningkatkan kualitas hunian."}
          </p>
        </div>
      </div>

      {/* KPI Highlight Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {/* Total Reviews */}
        <Card className="gap-2">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-xs font-medium text-muted-foreground uppercase tracking-wider">
              Total Ulasan Masuk
            </CardTitle>
            <Users className="size-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalReviews}
            </div>
            <p className="text-[11px] text-muted-foreground mt-1">
              Dari seluruh penghuni terverifikasi
            </p>
          </CardContent>
        </Card>

        {/* Average Rating */}
        <Card className="gap-2">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-xs font-medium text-muted-foreground uppercase tracking-wider">
              Rating Rata-rata
            </CardTitle>
            <Star className="size-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold tracking-tight text-foreground flex items-center gap-1.5">
              <span>{averageRating}</span>
              <span className="text-xs font-normal text-muted-foreground">
                / 5.0
              </span>
            </div>
            <p className="text-[11px] text-muted-foreground mt-1">
              Skor kepuasan keseluruhan
            </p>
          </CardContent>
        </Card>

        {/* Cleanliness Rating */}
        <Card className="gap-2">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-xs font-medium text-muted-foreground uppercase tracking-wider">
              Skor Kebersihan
            </CardTitle>
            <Sparkles className="size-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold tracking-tight text-foreground flex items-center gap-1.5">
              <span>{averageCleanliness}</span>
              <span className="text-xs font-normal text-muted-foreground">
                / 5.0
              </span>
            </div>
            <p className="text-[11px] text-muted-foreground mt-1">
              Rata-rata aspek kebersihan unit & fasilitas
            </p>
          </CardContent>
        </Card>

        {/* Safety Rating */}
        <Card className="gap-2">
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-xs font-medium text-muted-foreground uppercase tracking-wider">
              Skor Keamanan
            </CardTitle>
            <Shield className="size-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold tracking-tight text-foreground flex items-center gap-1.5">
              <span>{averageSafety}</span>
              <span className="text-xs font-normal text-muted-foreground">
                / 5.0
              </span>
            </div>
            <p className="text-[11px] text-muted-foreground mt-1">
              Rata-rata aspek keamanan & lingkungan
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Main Reviews Table */}
      <div className="flex flex-col gap-4">
        <div className="flex items-center gap-2">
          <MessageSquareQuote className="size-5 text-muted-foreground" />
          <h2 className="text-base sm:text-lg font-bold text-foreground">
            Daftar Ulasan & Masukan Penghuni
          </h2>
        </div>

        <ManageReviewTable
          reviews={scopedReviews}
          onDeleteReview={canModerate ? handleDeleteReview : undefined}
          canModerate={canModerate}
          availableKosts={availableKosts}
        />
      </div>
    </div>
  );
}

