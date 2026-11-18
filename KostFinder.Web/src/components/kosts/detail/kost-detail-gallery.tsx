import type { KostImageDto } from "@/api/types.gen";
import { getImageUrl } from "@/lib/image";
import { cn } from "cn";

export interface KostDetailGalleryProps {
  kostName?: string | null;
  images?: Array<string | KostImageDto> | null;
  className?: string;
}

export function KostDetailGallery({
  kostName = "Kost",
  images,
  className,
}: KostDetailGalleryProps) {
  // Normalize images from either string URLs or backend KostImageDto
  const normalizedImages = (images ?? [])
    .map((img) => {
      if (typeof img === "string") return getImageUrl(img);
      return getImageUrl(img.imagePath || img.thumbnailPath);
    })
    .filter(Boolean);

  const displayList =
    normalizedImages.length > 0
      ? normalizedImages
      : ["/images/placeholder.webp"];

  const primaryImage = displayList[0];
  const thumbnailImages = displayList.slice(1, 5);

  return (
    <div
      className={cn(
        "grid grid-cols-1 md:grid-cols-4 gap-3 h-[320px] sm:h-[420px] rounded-2xl overflow-hidden border border-border/80 shadow-sm bg-muted",
        className,
      )}
    >
      {/* Main large photo */}
      <div className="md:col-span-2 h-full relative group overflow-hidden bg-muted">
        <img
          src={primaryImage}
          alt={kostName || "Foto Utama"}
          className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
        />
      </div>

      {/* 4 smaller thumbnail photos */}
      <div className="hidden md:grid md:col-span-2 grid-cols-2 gap-3 h-full">
        {thumbnailImages.map((imgUrl, idx) => (
          <div key={idx} className="relative group overflow-hidden bg-muted">
            <img
              src={imgUrl}
              alt={`${kostName || "Kost"} - ${idx + 2}`}
              className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
            />
          </div>
        ))}
        {/* If fewer than 4 thumbnails, fill empty spots with placeholder */}
        {[...Array(Math.max(0, 4 - thumbnailImages.length))].map((_, idx) => (
          <div
            key={`placeholder-${idx}`}
            className="relative bg-muted/40 border border-border/40 flex items-center justify-center text-xs text-muted-foreground/60"
          >
            Foto Kost
          </div>
        ))}
      </div>
    </div>
  );
}
