import { cn } from "cn";

export interface KostDetailGalleryProps {
  kostName: string;
  images: string[];
  className?: string;
}

export function KostDetailGallery({
  kostName,
  images,
  className,
}: KostDetailGalleryProps) {
  const galleryImages = images.slice(0, 5);
  const primaryImage = galleryImages[0] ?? "/images/placeholder.webp";
  const thumbnailImages = galleryImages.slice(1, 5);

  return (
    <div
      className={cn(
        "grid grid-cols-1 md:grid-cols-4 gap-3 h-[320px] sm:h-[420px] rounded-2xl overflow-hidden border border-border/80 shadow-sm bg-muted",
        className,
      )}
    >
      {/* Main large photo */}
      <div className="md:col-span-2 h-full relative group overflow-hidden">
        <img
          src={primaryImage}
          alt={kostName}
          className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
        />
      </div>

      {/* 4 smaller thumbnail photos */}
      <div className="hidden md:grid md:col-span-2 grid-cols-2 gap-3 h-full">
        {thumbnailImages.map((imgUrl, idx) => (
          <div key={idx} className="relative group overflow-hidden bg-muted">
            <img
              src={imgUrl}
              alt={`${kostName} - ${idx + 2}`}
              className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
            />
          </div>
        ))}
      </div>
    </div>
  );
}
