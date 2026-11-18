import { useState } from "react";
import { Maximize2, ShieldCheck, Sparkles, Star } from "lucide-react";
import { Card } from "@/components/ui/card";
import { getImageUrl } from "@/lib/image";
import { cn } from "cn";
import type { KostReviewItem } from "./types";
import { formatReviewDate } from "./utils";
import { KostDetailGalleryLightbox } from "./detail/kost-detail-gallery-lightbox";

export interface KostReviewCardProps {
  review: KostReviewItem;
  className?: string;
}

export function KostReviewCard({ review, className }: KostReviewCardProps) {
  const [activeIndex, setActiveIndex] = useState<number | null>(null);

  const images = (review.images ?? [])
    .map((img, idx) => ({
      id: img.id || `review-image-${idx}`,
      src: getImageUrl(img.imagePath || img.thumbnailPath),
      thumbnail: getImageUrl(img.thumbnailPath || img.imagePath),
      caption: img.caption || "Foto ulasan",
    }))
    .filter((image) => Boolean(image.src));

  return (
    <Card
      className={cn("p-5 border-border/70 shadow-none space-y-3", className)}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="flex items-center gap-3">
          <div className="size-9 rounded-full bg-primary/10 text-primary font-bold text-sm flex items-center justify-center shrink-0">
            {(review.userName || "P").charAt(0).toUpperCase()}
          </div>
          <div>
            <div className="font-bold text-sm text-foreground">
              {review.userName || "Penghuni Kost"}
            </div>
          </div>
        </div>

        <div className="flex items-center gap-1 text-amber-500 shrink-0">
          {[...Array(review.rating ?? 5)].map((_, i) => (
            <Star key={i} className="size-3.5 fill-amber-500" />
          ))}
        </div>
      </div>

      {review.comment && (
        <p className="text-xs sm:text-sm text-muted-foreground leading-relaxed">
          "{review.comment}"
        </p>
      )}

      {/* Sub-ratings: Keseluruhan, Kebersihan & Keamanan */}
      <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-[11px] text-muted-foreground bg-muted/40 rounded-md px-2.5 py-1.5 border border-border/60">
        <span className="flex items-center gap-1">
          <Star className="size-3 text-amber-500 fill-amber-500" />
          <span>Penilaian Keseluruhan:</span>
          <span className="font-semibold text-foreground">
            {review.rating ?? 0}/5
          </span>
        </span>
        {review.cleanlinessRating != null && (
          <span className="flex items-center gap-1">
            <Sparkles className="size-3 text-primary" />
            <span>Kebersihan:</span>
            <span className="font-semibold text-foreground">
              {review.cleanlinessRating}/5
            </span>
          </span>
        )}
        {review.safetyRating != null && (
          <span className="flex items-center gap-1">
            <ShieldCheck className="size-3 text-emerald-500" />
            <span>Keamanan:</span>
            <span className="font-semibold text-foreground">
              {review.safetyRating}/5
            </span>
          </span>
        )}
      </div>

      {images.length > 0 && (
        <div className="flex gap-2 pt-1 overflow-x-auto">
          {images.map((image, idx) => (
            <button
              key={image.id}
              type="button"
              onClick={() => setActiveIndex(idx)}
              aria-label={`Perbesar foto ulasan ${idx + 1}`}
              className="group relative size-16 shrink-0 cursor-zoom-in overflow-hidden rounded-lg border bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring"
            >
              <img
                src={image.thumbnail}
                alt={image.caption}
                className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
              />
              <span className="pointer-events-none absolute inset-0 flex items-center justify-center bg-black/30 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100">
                <Maximize2 className="size-4" />
              </span>
            </button>
          ))}
        </div>
      )}

      <div className="text-[11px] text-muted-foreground/80 pt-1">
        Diulas pada {formatReviewDate(review.createdAt) || "Baru saja"}
      </div>

      {activeIndex !== null && (
        <KostDetailGalleryLightbox
          images={images.map((image) => ({
            src: image.src,
            caption: image.caption,
          }))}
          index={activeIndex}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setActiveIndex(null);
          }}
          onIndexChange={setActiveIndex}
          title={`Foto ulasan ${review.userName || "penghuni"}`}
        />
      )}
    </Card>
  );
}
