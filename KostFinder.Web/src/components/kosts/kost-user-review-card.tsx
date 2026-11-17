import type { PublicReviewDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { getImageUrl } from "@/lib/image";
import { cn } from "cn";
import {
  Pencil,
  ShieldCheck,
  Sparkles,
  Star,
  Trash2,
  UserCheck,
} from "lucide-react";
import { formatReviewDate } from "./utils";

export interface KostUserReviewCardProps {
  review: PublicReviewDto;
  className?: string;
  onEdit?: () => void;
  onDelete?: () => void;
}

export function KostUserReviewCard({
  review,
  className,
  onEdit,
  onDelete,
}: KostUserReviewCardProps) {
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
              <span>Ulasan Anda</span>
            </Badge>
            <span className="text-xs font-semibold text-foreground truncate">
              {review.userName || "Saya"}
            </span>
          </div>

          <div className="flex items-center gap-0.5 text-amber-500 shrink-0">
            <Star className="size-3.5 fill-amber-500 text-amber-500" />
            <span className="text-xs font-bold text-foreground">
              {review.rating ?? 5}
            </span>
          </div>
        </div>

        {/* Sub-ratings: Kebersihan & Keamanan */}
        {(review.cleanlinessRating != null || review.safetyRating != null) && (
          <div className="flex items-center gap-3 text-[11px] text-muted-foreground bg-background/60 rounded px-2 py-1 border border-primary/10">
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
                <ShieldCheck className="size-3 text-primary" />
                <span>Keamanan:</span>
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
        {review.images && review.images.length > 0 && (
          <div className="flex gap-1.5 pt-0.5 overflow-x-auto no-scrollbar">
            {review.images.map((img, idx) => (
              <img
                key={img.id || idx}
                src={getImageUrl(img.thumbnailPath || img.imagePath)}
                alt={img.caption || "Foto ulasan"}
                className="size-14 rounded-md object-cover border bg-muted"
              />
            ))}
          </div>
        )}

        {/* Timestamp */}
        <div className="text-[11px] text-muted-foreground">
          {formatReviewDate(review.createdAt)}
        </div>

        {/* Actions: Edit & Delete Review Buttons (Full Width, same size as Tulis Ulasan button) */}
        <div className="grid grid-cols-2 gap-2 pt-1 border-t border-primary/10">
          <Button
            variant="outline"
            className="w-full gap-2 cursor-pointer"
            onClick={onEdit}
            disabled={!onEdit}
          >
            <Pencil className="size-4" />
            <span>Edit Ulasan</span>
          </Button>

          <Button
            variant="outline"
            className="w-full gap-2 text-destructive hover:text-destructive hover:bg-destructive/10 border-destructive/30 cursor-pointer"
            onClick={onDelete}
            disabled={!onDelete}
          >
            <Trash2 className="size-4" />
            <span>Hapus Ulasan</span>
          </Button>
        </div>
      </CardContent>
    </Card>
  );
}
