import { useState } from "react";
import type { PublicReviewDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getImageUrl } from "@/lib/image";
import { cn } from "cn";
import {
  Maximize2,
  Pencil,
  ShieldCheck,
  Sparkles,
  Star,
  Trash2,
  UserCheck,
} from "lucide-react";
import { useIntl } from "react-intl";
import { KostDetailGalleryLightbox } from "./detail/kost-detail-gallery-lightbox";

export interface KostUserReviewCardProps {
  review: PublicReviewDto;
  className?: string;
  variant?: "compact" | "full";
  onEdit?: () => void;
  onDelete?: () => void;
}

export function KostUserReviewCard({
  review,
  className,
  variant = "compact",
  onEdit,
  onDelete,
}: KostUserReviewCardProps) {
  const intl = useIntl();
  const images = (review.images ?? []).map((img, idx) => ({
    id: img.id || `img-${idx}`,
    url: getImageUrl(img.thumbnailPath || img.imagePath),
    fullUrl: getImageUrl(img.imagePath || img.thumbnailPath),
    caption:
      img.caption || intl.formatMessage(kostDetailMessages.reviewPhotoCaption),
  }));

  const [activeIndex, setActiveIndex] = useState<number | null>(null);

  const rating = review.rating ?? 5;
  const userName =
    review.userName || intl.formatMessage(kostDetailMessages.reviewMe);
  const formattedDate = review.createdAt
    ? intl.formatDate(review.createdAt, {
        day: "numeric",
        month: "short",
        year: "numeric",
      })
    : "";

  const lightbox = activeIndex !== null && (
    <KostDetailGalleryLightbox
      images={images.map((img) => ({ src: img.fullUrl, caption: img.caption }))}
      index={activeIndex}
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) setActiveIndex(null);
      }}
      onIndexChange={setActiveIndex}
      title={intl.formatMessage(kostDetailValueMessages.reviewPhotoGalleryTitle, {
        name: userName,
      })}
    />
  );

  // Full variant for Kost Detail Page
  if (variant === "full") {
    return (
      <Card
        className={cn(
          "p-5 border-primary/30 bg-primary/5 shadow-none space-y-4 transition-colors",
          className,
        )}
      >
        {/* Header: User avatar, Name, Badge Ulasan Anda, Rating, & Actions */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <div className="size-9 rounded-full bg-primary/10 text-primary font-bold text-sm flex items-center justify-center shrink-0">
              {userName.charAt(0)}
            </div>
            <div className="space-y-0.5">
              <div className="flex items-center gap-2">
                <span className="font-bold text-sm text-foreground">
                  {userName}
                </span>
                <Badge
                  variant="outline"
                  className="gap-1 border-primary/40 text-primary font-semibold text-[11px] bg-background/80"
                >
                  <UserCheck className="size-3 text-primary" />
                  <span>
                    {intl.formatMessage(kostDetailMessages.reviewYourReview)}
                  </span>
                </Badge>
              </div>
            </div>
          </div>

          <div className="flex items-center gap-2.5 self-end sm:self-auto">
            <div className="flex items-center gap-1 text-amber-500 mr-1">
              {[...Array(rating)].map((_, i) => (
                <Star key={i} className="size-4 fill-amber-500" />
              ))}
            </div>

            <Button
              variant="outline"
              size="sm"
              onClick={onEdit}
              disabled={!onEdit}
              className="gap-1.5 cursor-pointer text-xs"
            >
              <Pencil className="size-3.5" />
              <span>{intl.formatMessage(kostDetailMessages.reviewEdit)}</span>
            </Button>

            <Button
              variant="outline"
              size="sm"
              onClick={onDelete}
              disabled={!onDelete}
              className="gap-1.5 text-destructive hover:text-destructive hover:bg-destructive/10 border-destructive/30 cursor-pointer text-xs"
            >
              <Trash2 className="size-3.5" />
              <span>{intl.formatMessage(kostDetailMessages.reviewDelete)}</span>
            </Button>
          </div>
        </div>

        {/* Review Comment */}
        {review.comment && (
          <p className="text-xs sm:text-sm text-foreground/90 leading-relaxed italic">
            "{review.comment}"
          </p>
        )}

        {/* Sub-ratings: Keseluruhan, Kebersihan & Keamanan */}
        <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-[11px] text-muted-foreground bg-background/80 rounded-md px-3 py-2 border border-primary/20">
          <span className="flex items-center gap-1">
            <Star className="size-3 text-amber-500 fill-amber-500" />
            <span>{intl.formatMessage(kostDetailMessages.reviewOverall)}</span>
            <span className="font-semibold text-foreground">{rating}/5</span>
          </span>
          {review.cleanlinessRating != null && (
            <span className="flex items-center gap-1">
              <Sparkles className="size-3 text-primary" />
              <span>{intl.formatMessage(kostDetailMessages.reviewCleanliness)}</span>
              <span className="font-semibold text-foreground">
                {review.cleanlinessRating}/5
              </span>
            </span>
          )}
          {review.safetyRating != null && (
            <span className="flex items-center gap-1">
              <ShieldCheck className="size-3 text-emerald-500" />
              <span>{intl.formatMessage(kostDetailMessages.reviewSafety)}</span>
              <span className="font-semibold text-foreground">
                {review.safetyRating}/5
              </span>
            </span>
          )}
        </div>

        {/* Photos */}
        {images.length > 0 && (
          <div className="flex gap-2 pt-1 overflow-x-auto">
            {images.map((img, idx) => (
              <button
                key={img.id}
                type="button"
                onClick={() => setActiveIndex(idx)}
                aria-label={intl.formatMessage(
                  kostDetailValueMessages.enlargeReviewPhoto,
                  { index: idx + 1 },
                )}
                className="group relative size-16 shrink-0 cursor-zoom-in overflow-hidden rounded-lg border bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring"
              >
                <img
                  src={img.url}
                  alt={img.caption}
                  className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                />
                <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                  <Maximize2 className="size-4" />
                </span>
              </button>
            ))}
          </div>
        )}

        {/* Timestamp */}
        <div className="text-[11px] text-muted-foreground/80">
          {intl.formatMessage(kostDetailValueMessages.reviewedOn, {
            date:
              formattedDate ||
              intl.formatMessage(kostDetailMessages.reviewJustNow),
          })}
        </div>

        {lightbox}
      </Card>
    );
  }

  // Compact variant (default for sidebars)
  return (
    <Card
      size="sm"
      className={cn(
        "border-primary/40 bg-primary/5 shadow-xs transition-colors",
        className,
      )}
    >
      <CardContent className="flex flex-col gap-2.5 p-3">
        {/* Header: Label Ulasan Anda & Rating */}
        <div className="flex items-center justify-between gap-2">
          <div className="flex items-center gap-2 min-w-0">
            <Badge
              variant="outline"
              className="gap-1 border-primary/40 text-primary font-semibold text-[11px] bg-background/80 shrink-0"
            >
              <UserCheck className="size-3 text-primary" />
              <span>
                {intl.formatMessage(kostDetailMessages.reviewYourReview)}
              </span>
            </Badge>
            <span className="text-xs font-semibold text-foreground truncate">
              {userName}
            </span>
          </div>

          <div className="flex items-center gap-0.5 text-amber-500 shrink-0">
            <Star className="size-3.5 fill-amber-500 text-amber-500" />
            <span className="text-xs font-bold text-foreground">{rating}</span>
          </div>
        </div>

        {/* Sub-ratings: Kebersihan & Keamanan */}
        {(review.cleanlinessRating != null || review.safetyRating != null) && (
          <div className="flex items-center gap-3 text-[11px] text-muted-foreground bg-background/60 rounded px-2 py-1 border border-primary/10">
            {review.cleanlinessRating != null && (
              <span className="flex items-center gap-1">
                <Sparkles className="size-3 text-primary" />
                <span>{intl.formatMessage(kostDetailMessages.reviewCleanliness)}</span>
                <span className="font-semibold text-foreground">
                  {review.cleanlinessRating}/5
                </span>
              </span>
            )}
            {review.safetyRating != null && (
              <span className="flex items-center gap-1">
                <ShieldCheck className="size-3 text-primary" />
                <span>{intl.formatMessage(kostDetailMessages.reviewSafety)}</span>
                <span className="font-semibold text-foreground">
                  {review.safetyRating}/5
                </span>
              </span>
            )}
          </div>
        )}

        {/* Review Comment */}
        {review.comment && (
          <p className="text-xs text-foreground/90 leading-relaxed italic">
            "{review.comment}"
          </p>
        )}

        {/* Photo Gallery Attachments */}
        {images.length > 0 && (
          <div className="flex gap-1.5 pt-0.5 overflow-x-auto no-scrollbar">
            {images.map((img, idx) => (
              <button
                key={img.id}
                type="button"
                onClick={() => setActiveIndex(idx)}
                aria-label={intl.formatMessage(
                  kostDetailValueMessages.enlargeReviewPhoto,
                  { index: idx + 1 },
                )}
                className="group relative size-14 shrink-0 cursor-zoom-in overflow-hidden rounded-md border bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring"
              >
                <img
                  src={img.url}
                  alt={img.caption}
                  className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                />
                <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                  <Maximize2 className="size-3.5" />
                </span>
              </button>
            ))}
          </div>
        )}

        {/* Timestamp */}
        <div className="text-[11px] text-muted-foreground">
          {formattedDate ||
            intl.formatMessage(kostDetailMessages.reviewJustNow)}
        </div>

        {/* Actions: Edit & Delete Review Buttons */}
        <div className="grid grid-cols-2 gap-2 pt-1 border-t border-primary/10">
          <Button
            variant="outline"
            className="w-full gap-2 cursor-pointer"
            onClick={onEdit}
            disabled={!onEdit}
          >
            <Pencil className="size-4" />
            <span>{intl.formatMessage(kostDetailMessages.reviewEdit)}</span>
          </Button>

          <Button
            variant="outline"
            className="w-full gap-2 text-destructive hover:text-destructive hover:bg-destructive/10 border-destructive/30 cursor-pointer"
            onClick={onDelete}
            disabled={!onDelete}
          >
            <Trash2 className="size-4" />
            <span>{intl.formatMessage(kostDetailMessages.reviewDelete)}</span>
          </Button>
        </div>

        {lightbox}
      </CardContent>
    </Card>
  );
}
