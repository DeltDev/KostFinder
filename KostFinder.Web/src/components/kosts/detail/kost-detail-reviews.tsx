import { useMemo, useState } from "react";
import { useNavigate } from "@tanstack/react-router";
import {
  PencilLine,
  ShieldCheck,
  Sparkles,
  Star,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { useAuth } from "@/hooks";
import { DeleteKostReviewDialog } from "../delete-kost-review-dialog";
import { KostReviewCard } from "../kost-review-card";
import { KostReviewDialog } from "../kost-review-dialog";
import type { CreateKostReviewFormValues } from "../kost-review-form";
import { KostUserReviewCard } from "../kost-user-review-card";
import type { MockReviewItem } from "../mock-kosts";
import { cn } from "cn";

export interface KostReviewSummary {
  averageRating: number;
  totalReviews: number;
  cleanlinessRating: number;
  safetyRating: number;
}

export interface KostDetailReviewsProps {
  kostId: string;
  kostName: string;
  reviewSummary: KostReviewSummary;
  reviews: MockReviewItem[];
  userReview: MockReviewItem | null;
  onSaveReview: (reviewData: CreateKostReviewFormValues) => void;
  onDeleteReview: () => void;
  className?: string;
}

export function KostDetailReviews({
  kostId,
  kostName,
  reviewSummary,
  reviews,
  userReview,
  onSaveReview,
  onDeleteReview,
  className,
}: KostDetailReviewsProps) {
  const { isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [isReviewDialogOpen, setIsReviewDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);

  const handleOpenReviewDialog = () => {
    if (!isAuthenticated) {
      navigate({ to: "/auth/login" });
      return;
    }
    setIsReviewDialogOpen(true);
  };

  const reviewForDialog = useMemo(() => {
    if (!userReview) return null;
    return {
      id: userReview.id,
      userName: userReview.userName,
      rating: userReview.rating,
      cleanlinessRating: userReview.cleanlinessRating,
      safetyRating: userReview.safetyRating,
      comment: userReview.comment,
      createdAt: userReview.createdAt,
      images: userReview.images?.map((img, idx) => ({
        id: `img-${idx}`,
        imagePath: img,
        thumbnailPath: img,
      })),
    };
  }, [userReview]);

  return (
    <section
      id="reviews-section"
      className={cn("space-y-6 scroll-mt-20", className)}
    >
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold tracking-tight text-foreground">
            Ulasan Penghuni ({reviewSummary.totalReviews})
          </h2>
          <p className="text-xs text-muted-foreground mt-0.5">
            Testimoni asli dari rekan karyawan Formulatrix yang pernah atau
            sedang tinggal
          </p>
        </div>
      </div>

      {/* Score Overview Box */}
      <Card className="p-6 bg-muted/30 border-border/80 shadow-none">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 items-center">
          <div className="text-center md:border-r border-border/70 pr-4">
            <div className="text-4xl font-extrabold text-foreground">
              {reviewSummary.averageRating}
            </div>
            <div className="flex items-center justify-center text-amber-500 mt-1">
              {[...Array(5)].map((_, i) => (
                <Star key={i} className="size-4 fill-amber-500" />
              ))}
            </div>
            <div className="text-xs text-muted-foreground mt-1">
              Berdasarkan {reviewSummary.totalReviews} ulasan terverifikasi
            </div>
          </div>

          <div className="md:col-span-2 space-y-3">
            <div className="flex items-center justify-between text-xs">
              <span className="flex items-center gap-1.5 text-muted-foreground">
                <Star className="size-3.5 text-amber-500" /> Penilaian
                Keseluruhan
              </span>
              <span className="font-bold text-foreground">
                {reviewSummary.averageRating} / 5.0
              </span>
            </div>

            <div className="flex items-center justify-between text-xs">
              <span className="flex items-center gap-1.5 text-muted-foreground">
                <Sparkles className="size-3.5 text-primary" /> Kebersihan
              </span>
              <span className="font-bold text-foreground">
                {reviewSummary.cleanlinessRating} / 5.0
              </span>
            </div>

            <div className="flex items-center justify-between text-xs">
              <span className="flex items-center gap-1.5 text-muted-foreground">
                <ShieldCheck className="size-3.5 text-emerald-500" /> Keamanan
              </span>
              <span className="font-bold text-foreground">
                {reviewSummary.safetyRating} / 5.0
              </span>
            </div>
          </div>
        </div>
      </Card>

      {/* 1 User per Kost: Write Review Card OR Current Login User Review Card */}
      {userReview ? (
        <KostUserReviewCard
          review={userReview}
          variant="full"
          onEdit={() => setIsReviewDialogOpen(true)}
          onDelete={() => setIsDeleteDialogOpen(true)}
        />
      ) : (
        <Card className="p-5 border-primary/30 bg-primary/5 shadow-none space-y-3">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <div className="flex items-start gap-3">
              <div className="size-9 rounded-full bg-primary/10 text-primary flex items-center justify-center shrink-0">
                <PencilLine className="size-4" />
              </div>
              <div className="space-y-0.5">
                <div className="font-bold text-sm text-foreground">
                  Pernah Tinggal di Kost Ini?
                </div>
                <p className="text-xs text-muted-foreground leading-relaxed">
                  Bagikan pengalaman Anda dengan memberi Penilaian Keseluruhan,
                  Kebersihan, dan Keamanan untuk membantu rekan Formulatrix
                  memilih hunian.
                </p>
                {!isAuthenticated && (
                  <p className="text-[11px] text-amber-600 font-medium pt-0.5">
                    Anda harus masuk terlebih dahulu untuk menulis ulasan.
                  </p>
                )}
              </div>
            </div>

            <Button
              variant="default"
              size="sm"
              onClick={handleOpenReviewDialog}
              className="gap-1.5 shrink-0 font-semibold cursor-pointer"
            >
              <Star className="size-4 fill-amber-500 text-amber-500" />
              <span>Tulis Ulasan</span>
            </Button>
          </div>
        </Card>
      )}

      {/* Dialog for Creating or Editing Review */}
      <KostReviewDialog
        open={isReviewDialogOpen}
        onOpenChange={setIsReviewDialogOpen}
        kostId={kostId}
        kostName={kostName}
        review={reviewForDialog}
        onSuccess={(reviewData) => {
          onSaveReview(reviewData);
          setIsReviewDialogOpen(false);
        }}
      />

      {/* Dialog for Deleting User's Review */}
      <DeleteKostReviewDialog
        open={isDeleteDialogOpen}
        onOpenChange={setIsDeleteDialogOpen}
        reviewId={userReview?.id}
        kostName={kostName}
        onConfirm={async () => {
          onDeleteReview();
          setIsDeleteDialogOpen(false);
        }}
      />

      {/* Public Review Cards List */}
      <div className="space-y-4">
        {reviews.map((rev) => (
          <KostReviewCard key={rev.id} review={rev} />
        ))}
      </div>
    </section>
  );
}
