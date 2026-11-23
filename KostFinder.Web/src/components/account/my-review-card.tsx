import { useState } from "react";
import type { ReviewDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { KostDetailGalleryLightbox } from "@/components/kosts/detail/kost-detail-gallery-lightbox";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getImageUrl } from "@/lib/image";
import { cn } from "@/lib/utils";
import { Link } from "@tanstack/react-router";
import {
  Building2,
  ExternalLink,
  Maximize2,
  Pencil,
  ShieldCheck,
  Sparkles,
  Star,
  Trash2,
} from "lucide-react";
import { useIntl } from "react-intl";

export interface MyReviewCardProps {
  review: ReviewDto;
  className?: string;
  onEdit?: (review: ReviewDto) => void;
  onDelete?: (review: ReviewDto) => void;
}

export function MyReviewCard({
  review,
  className,
  onEdit,
  onDelete,
}: MyReviewCardProps) {
  const intl = useIntl();
  const [activeImageIndex, setActiveImageIndex] = useState<number | null>(null);

  const images = (review.images ?? [])
    .map((img, idx) => ({
      id: img.id || `img-${idx}`,
      url: getImageUrl(img.thumbnailPath || img.imagePath),
      fullUrl: getImageUrl(img.imagePath || img.thumbnailPath),
      caption:
        img.caption || intl.formatMessage(kostDetailMessages.reviewPhotoCaption),
    }))
    .filter((img) => Boolean(img.fullUrl));

  const rating = review.rating ?? 5;
  const kostName = review.kostName || "Kost";
  const formattedDate = review.createdAt
    ? intl.formatDate(review.createdAt, {
        day: "numeric",
        month: "short",
        year: "numeric",
      })
    : "";

  return (
    <Card
      className={cn(
        "p-5 border-border/80 bg-card shadow-xs space-y-4 transition-colors",
        className,
      )}
    >
      {/* Header: Kost Name & Actions */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex items-center gap-3 min-w-0">
          <div className="size-10 rounded-lg bg-primary/10 text-primary flex items-center justify-center shrink-0">
            <Building2 className="size-5" />
          </div>
          <div className="space-y-0.5 min-w-0">
            {review.kostId ? (
              <Link
                to="/kosts/$kostId"
                params={{ kostId: review.kostId }}
                className="group flex items-center gap-1.5 font-bold text-base text-foreground hover:text-primary transition-colors truncate"
              >
                <span className="truncate">{kostName}</span>
                <ExternalLink className="size-3.5 text-muted-foreground group-hover:text-primary transition-colors shrink-0" />
              </Link>
            ) : (
              <span className="font-bold text-base text-foreground truncate block">
                {kostName}
              </span>
            )}
            <div className="text-xs text-muted-foreground">
              {formattedDate}
            </div>
          </div>
        </div>

        {/* Rating and Actions */}
        <div className="flex items-center gap-2 self-start sm:self-auto shrink-0">
          <div className="flex items-center gap-1 text-amber-500 mr-2">
            {[...Array(rating)].map((_, i) => (
              <Star key={i} className="size-4 fill-amber-500" />
            ))}
          </div>

          {onEdit && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => onEdit(review)}
              className="gap-1.5 cursor-pointer text-xs h-8"
            >
              <Pencil className="size-3.5" />
              <span>{intl.formatMessage(kostDetailMessages.reviewEdit)}</span>
            </Button>
          )}

          {onDelete && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => onDelete(review)}
              className="gap-1.5 text-destructive hover:text-destructive hover:bg-destructive/10 border-destructive/30 cursor-pointer text-xs h-8"
            >
              <Trash2 className="size-3.5" />
              <span>{intl.formatMessage(kostDetailMessages.reviewDelete)}</span>
            </Button>
          )}
        </div>
      </div>

      {/* Review Comment */}
      {review.comment && (
        <p className="text-sm text-foreground/90 leading-relaxed italic">
          "{review.comment}"
        </p>
      )}

      {/* Sub-ratings: Keseluruhan, Kebersihan & Keamanan */}
      <div className="flex flex-wrap items-center gap-x-3 gap-y-1.5 text-xs text-muted-foreground bg-muted/40 rounded-md px-3 py-2 border border-border/60">
        <span className="flex items-center gap-1">
          <Star className="size-3.5 text-amber-500 fill-amber-500" />
          <span>{intl.formatMessage(kostDetailMessages.reviewOverall)}</span>
          <span className="font-semibold text-foreground">{rating}/5</span>
        </span>
        {review.cleanlinessRating != null && (
          <span className="flex items-center gap-1">
            <Sparkles className="size-3.5 text-primary" />
            <span>{intl.formatMessage(kostDetailMessages.reviewCleanliness)}</span>
            <span className="font-semibold text-foreground">
              {review.cleanlinessRating}/5
            </span>
          </span>
        )}
        {review.safetyRating != null && (
          <span className="flex items-center gap-1">
            <ShieldCheck className="size-3.5 text-emerald-500" />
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
              onClick={() => setActiveImageIndex(idx)}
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

      {/* Lightbox dialog */}
      {activeImageIndex !== null && (
        <KostDetailGalleryLightbox
          images={images.map((img) => ({ src: img.fullUrl, caption: img.caption }))}
          index={activeImageIndex}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setActiveImageIndex(null);
          }}
          onIndexChange={setActiveImageIndex}
          title={kostName}
        />
      )}
    </Card>
  );
}
