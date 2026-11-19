import { useState } from "react";
import { Images } from "lucide-react";
import type { KostImageDto } from "@/api/types.gen";
import { getImageUrl } from "@/lib/image";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import { cn } from "cn";
import {
  KostDetailGalleryLightbox,
  type KostDetailGalleryImage,
} from "./kost-detail-gallery-lightbox";

const PLACEHOLDER_IMAGE = "/images/placeholder.webp";
const MAX_MOSAIC_TILES = 5;

export interface KostDetailGalleryProps {
  kostName?: string | null;
  images?: Array<string | KostImageDto> | null;
  className?: string;
}

/**
 * Picks a layout that stays balanced for any number of photos:
 * 1 = hero, 2 = split, 3 = hero + 2 stacked, 4 = 2x2, 5+ = hero + 4 tiles.
 */
function getContainerClass(count: number) {
  if (count <= 1) return "grid-cols-1";
  if (count === 2) return "grid-cols-1 sm:grid-cols-2";
  if (count === 3) return "grid-cols-1 sm:grid-cols-3 sm:grid-rows-2";
  if (count === 4) return "grid-cols-1 sm:grid-cols-2 sm:grid-rows-2";
  return "grid-cols-1 sm:grid-cols-4 sm:grid-rows-2";
}

function getHeroTileClass(count: number) {
  return count === 3 || count >= MAX_MOSAIC_TILES
    ? "sm:col-span-2 sm:row-span-2"
    : "";
}

export function KostDetailGallery({
  kostName = "Kost",
  images,
  className,
}: KostDetailGalleryProps) {
  const intl = useIntl();
  const [activeIndex, setActiveIndex] = useState<number | null>(null);

  // Normalize images from either string URLs or backend KostImageDto
  const normalizedImages = (images ?? [])
    .map((img) => {
      if (typeof img === "string") {
        return { src: getImageUrl(img), caption: undefined };
      }

      return {
        src: getImageUrl(img.imagePath || img.thumbnailPath),
        caption: img.caption?.trim() || undefined,
      };
    })
    .filter((image) => Boolean(image.src));

  const hasImages = normalizedImages.length > 0;
  const displayList: KostDetailGalleryImage[] = hasImages
    ? normalizedImages
    : [{ src: PLACEHOLDER_IMAGE }];
  const totalImages = displayList.length;
  const visibleImages = displayList.slice(0, MAX_MOSAIC_TILES);
  const hiddenCount = Math.max(0, totalImages - MAX_MOSAIC_TILES);

  return (
    <>
      <div
        className={cn(
          "relative grid h-[260px] gap-2 overflow-hidden rounded-2xl border border-border/80 bg-muted shadow-sm sm:h-[400px] sm:gap-3 lg:h-[460px]",
          getContainerClass(totalImages),
          className,
        )}
      >
        {visibleImages.map((image, index) => {
          const isLastVisible = index === visibleImages.length - 1;
          const showMoreOverlay = hiddenCount > 0 && isLastVisible;

          return (
            <button
              key={`${image.src}-${index}`}
              type="button"
              disabled={!hasImages}
              onClick={() => setActiveIndex(index)}
              aria-label={
                hasImages
                  ? intl.formatMessage(
                      kostDetailValueMessages.galleryViewPhoto,
                      { index: index + 1, total: totalImages },
                    )
                  : intl.formatMessage(kostDetailMessages.galleryNoPhoto)
              }
              className={cn(
                "group relative overflow-hidden bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset",
                // On mobile the first photo is the cover; the rest live in the lightbox
                index > 0 && "hidden sm:block",
                hasImages ? "cursor-pointer" : "cursor-default",
                getHeroTileClass(totalImages),
              )}
            >
              <img
                src={image.src}
                alt={
                  image.caption ||
                  intl.formatMessage(kostDetailValueMessages.galleryAlt, {
                    name: kostName || "Kost",
                    index: index + 1,
                  })
                }
                loading={index === 0 ? "eager" : "lazy"}
                className={cn(
                  "h-full w-full object-cover transition-transform duration-300",
                  hasImages && "group-hover:scale-105",
                )}
              />

              {showMoreOverlay ? (
                <span className="absolute inset-0 flex flex-col items-center justify-center gap-0.5 bg-black/55 text-white backdrop-blur-[1px]">
                  <span className="text-xl font-semibold">+{hiddenCount}</span>
                  <span className="text-xs">
                    {intl.formatMessage(kostDetailMessages.galleryMorePhotos)}
                  </span>
                </span>
              ) : (
                hasImages && (
                  <span className="absolute inset-0 bg-black/0 transition-colors duration-300 group-hover:bg-black/10" />
                )
              )}
            </button>
          );
        })}

        {/* Mobile: all photos are reachable through the lightbox */}
        {hasImages && totalImages > 1 && (
          <button
            type="button"
            onClick={() => setActiveIndex(0)}
            className="absolute right-3 bottom-3 z-10 flex items-center gap-1.5 rounded-full bg-black/60 px-3 py-1.5 text-xs font-medium text-white backdrop-blur-sm sm:hidden"
            aria-label={intl.formatMessage(
              kostDetailValueMessages.galleryViewAll,
              { count: totalImages },
            )}
          >
            <Images className="size-3.5" />
            {intl.formatMessage(kostDetailValueMessages.galleryPhotoCount, {
              count: totalImages,
            })}
          </button>
        )}
      </div>

      {hasImages && (
        <KostDetailGalleryLightbox
          images={displayList}
          index={activeIndex ?? 0}
          open={activeIndex !== null}
          onOpenChange={(isOpen) => {
            if (!isOpen) setActiveIndex(null);
          }}
          onIndexChange={setActiveIndex}
          title={kostName}
        />
      )}
    </>
  );
}
