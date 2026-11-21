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
  KostGalleryDialog,
  type KostGalleryImage,
} from "../kost-gallery-dialog";

const MOBILE_LIMIT = 2;
const TABLET_LIMIT = 3;
const DESKTOP_LIMIT = 5;

export interface KostDetailGalleryProps {
  kostName?: string | null;
  images?: Array<string | KostImageDto> | null;
  className?: string;
}

/** Grid tracks match the photo count actually visible at each breakpoint. */
function getGridClass(total: number) {
  const mobile = Math.min(total, MOBILE_LIMIT);
  const tablet = Math.min(total, TABLET_LIMIT);
  const desktop = Math.min(total, DESKTOP_LIMIT);

  return cn(
    mobile === 1 ? "grid-cols-1 grid-rows-1" : "grid-cols-2 grid-rows-1",
    tablet === 1
      ? "sm:grid-cols-1 sm:grid-rows-1"
      : tablet === 2
        ? "sm:grid-cols-2 sm:grid-rows-1"
        : "sm:grid-cols-2 sm:grid-rows-2",
    desktop === 1
      ? "lg:grid-cols-1 lg:grid-rows-1"
      : desktop === 2
        ? "lg:grid-cols-2 lg:grid-rows-1"
        : desktop < DESKTOP_LIMIT
          ? "lg:grid-cols-2 lg:grid-rows-2"
          : "lg:grid-cols-3 lg:grid-rows-2",
  );
}

function getHeroClass(total: number) {
  const tablet = Math.min(total, TABLET_LIMIT);
  const desktop = Math.min(total, DESKTOP_LIMIT);

  return cn(
    tablet >= TABLET_LIMIT && "sm:row-span-2",
    desktop === DESKTOP_LIMIT && "lg:row-span-2",
    desktop === TABLET_LIMIT && "lg:row-span-2",
    desktop === 4 && "lg:row-span-1",
  );
}

function getTileVisibilityClass(index: number) {
  if (index < MOBILE_LIMIT) return "";
  if (index < TABLET_LIMIT) return "hidden sm:block";
  return "hidden lg:block";
}

/** Overlay on the last visible tile at each breakpoint, opening the first hidden photo. */
const MORE_OVERLAYS = [
  { tile: MOBILE_LIMIT - 1, limit: MOBILE_LIMIT, className: "sm:hidden" },
  {
    tile: TABLET_LIMIT - 1,
    limit: TABLET_LIMIT,
    className: "hidden sm:flex lg:hidden",
  },
  {
    tile: DESKTOP_LIMIT - 1,
    limit: DESKTOP_LIMIT,
    className: "hidden lg:flex",
  },
];

export function KostDetailGallery({
  kostName = "Kost",
  images,
  className,
}: KostDetailGalleryProps) {
  const intl = useIntl();
  const [activeIndex, setActiveIndex] = useState<number | null>(null);

  // Normalize images from either string URLs or backend KostImageDto
  const normalizedImages: KostGalleryImage[] = (images ?? [])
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

  if (normalizedImages.length === 0) return null;

  const totalImages = normalizedImages.length;
  const visibleImages = normalizedImages.slice(0, DESKTOP_LIMIT);

  return (
    <>
      <div
        className={cn(
          "grid h-[240px] gap-1.5 overflow-hidden rounded-2xl border border-border/80 bg-muted shadow-sm sm:h-[360px] sm:gap-2 lg:h-[420px]",
          getGridClass(totalImages),
          className,
        )}
      >
        {visibleImages.map((image, index) => (
          <div
            key={`${image.src}-${index}`}
            className={cn(
              "relative min-h-0 min-w-0 overflow-hidden rounded-lg bg-muted",
              getTileVisibilityClass(index),
              index === 0 && getHeroClass(totalImages),
            )}
          >
            <button
              type="button"
              onClick={() => setActiveIndex(index)}
              aria-label={intl.formatMessage(
                kostDetailValueMessages.galleryViewPhoto,
                { index: index + 1, total: totalImages },
              )}
              className="group block size-full outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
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
                className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
              />
              <span className="absolute inset-0 bg-black/0 transition-colors duration-300 group-hover:bg-black/10" />
            </button>

            {MORE_OVERLAYS.filter(
              (overlay) =>
                overlay.tile === index && totalImages > overlay.limit,
            ).map((overlay) => (
              <button
                key={overlay.limit}
                type="button"
                onClick={() => setActiveIndex(overlay.limit)}
                aria-label={intl.formatMessage(
                  kostDetailValueMessages.galleryViewAll,
                  { count: totalImages },
                )}
                className={cn(
                  "absolute inset-0 flex flex-col items-center justify-center gap-0.5 bg-black/55 text-white backdrop-blur-[1px] outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset",
                  overlay.className,
                )}
              >
                <Images className="size-5" />
                <span className="text-xl font-semibold">
                  +{totalImages - overlay.limit}
                </span>
                <span className="text-xs">
                  {intl.formatMessage(kostDetailMessages.galleryMorePhotos)}
                </span>
              </button>
            ))}
          </div>
        ))}
      </div>

      <KostGalleryDialog
        images={normalizedImages}
        index={activeIndex ?? 0}
        open={activeIndex !== null}
        onOpenChange={(isOpen) => {
          if (!isOpen) setActiveIndex(null);
        }}
        onIndexChange={setActiveIndex}
        title={kostName}
      />
    </>
  );
}
