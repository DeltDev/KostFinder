import { useEffect } from "react";
import { ChevronLeft, ChevronRight, X } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Dialog, DialogContent, DialogTitle } from "@/components/ui/dialog";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import { cn } from "cn";

export interface KostDetailGalleryImage {
  src: string;
  caption?: string | null;
}

export interface KostDetailGalleryLightboxProps {
  images: Array<string | KostDetailGalleryImage>;
  index: number;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onIndexChange: (index: number) => void;
  /** Context shown in the top bar (kost name, room name, review author…). */
  title?: string | null;
  className?: string;
}

export function KostDetailGalleryLightbox({
  images,
  index,
  open,
  onOpenChange,
  onIndexChange,
  title,
  className,
}: KostDetailGalleryLightboxProps) {
  const intl = useIntl();
  const galleryImages = images.map((image) =>
    typeof image === "string" ? { src: image } : image,
  );

  const total = galleryImages.length;
  const safeIndex = Math.min(Math.max(index, 0), Math.max(total - 1, 0));
  const currentImage = galleryImages[safeIndex];
  const currentCaption = currentImage?.caption?.trim();
  const hasMultiple = total > 1;

  const goTo = (nextIndex: number) => {
    if (total === 0) return;
    onIndexChange((nextIndex + total) % total);
  };

  // Listen on the window so navigation works even before focus lands in the popup.
  useEffect(() => {
    if (!open || !hasMultiple) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "ArrowLeft") {
        event.preventDefault();
        onIndexChange((safeIndex - 1 + total) % total);
      } else if (event.key === "ArrowRight") {
        event.preventDefault();
        onIndexChange((safeIndex + 1) % total);
      }
    };

    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [open, hasMultiple, safeIndex, total, onIndexChange]);

  if (total === 0) return null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        showCloseButton={false}
        className={cn(
          "flex h-dvh w-screen max-w-none flex-col gap-0 overflow-hidden rounded-none bg-neutral-950 p-0 text-white ring-0 sm:max-w-none",
          className,
        )}
      >
        <DialogTitle className="sr-only">
          {title || intl.formatMessage(kostDetailMessages.lightboxGalleryTitle)}
        </DialogTitle>

        {/* Top bar: title, counter, close */}
        <div className="absolute inset-x-0 top-0 z-10 flex items-center justify-between gap-4 bg-gradient-to-b from-black/70 to-transparent px-4 py-3 sm:px-6">
          <p className="truncate text-sm font-medium text-white/90">
            {title || intl.formatMessage(kostDetailMessages.lightboxGalleryHeading)}
          </p>

          <div className="flex items-center gap-3">
            {hasMultiple && (
              <span className="rounded-full bg-white/10 px-2.5 py-1 text-xs font-medium tabular-nums text-white/90 backdrop-blur-sm">
                {safeIndex + 1} / {total}
              </span>
            )}
            <Button
              variant="ghost"
              size="icon"
              onClick={() => onOpenChange(false)}
              className="rounded-full text-white hover:bg-white/15 hover:text-white"
              aria-label={intl.formatMessage(kostDetailMessages.lightboxClose)}
            >
              <X />
            </Button>
          </div>
        </div>

        {/* Main image */}
        <div
          className="flex min-h-0 w-full flex-1 flex-col items-center gap-3 px-2 pt-16 pb-28 sm:px-16 sm:pb-32"
          onClick={(event) => {
            if (event.target === event.currentTarget) onOpenChange(false);
          }}
        >
          <img
            key={currentImage?.src}
            src={currentImage?.src}
            alt={
              currentCaption ||
              intl.formatMessage(kostDetailValueMessages.lightboxAlt, {
                title: title || "Kost",
                index: safeIndex + 1,
              })
            }
            className="min-h-0 w-full flex-1 select-none object-contain"
          />
          {currentCaption && (
            <p className="max-w-2xl shrink-0 px-4 text-center text-sm leading-relaxed text-balance text-white/75">
              {currentCaption}
            </p>
          )}
        </div>

        {/* Previous / next */}
        {hasMultiple && (
          <>
            <Button
              variant="ghost"
              size="icon-lg"
              onClick={() => goTo(safeIndex - 1)}
              className="absolute top-1/2 left-2 -translate-y-1/2 rounded-full bg-black/40 text-white backdrop-blur-sm hover:bg-white/20 hover:text-white sm:left-4"
              aria-label={intl.formatMessage(kostDetailMessages.lightboxPrevious)}
            >
              <ChevronLeft />
            </Button>
            <Button
              variant="ghost"
              size="icon-lg"
              onClick={() => goTo(safeIndex + 1)}
              className="absolute top-1/2 right-2 -translate-y-1/2 rounded-full bg-black/40 text-white backdrop-blur-sm hover:bg-white/20 hover:text-white sm:right-4"
              aria-label={intl.formatMessage(kostDetailMessages.lightboxNext)}
            >
              <ChevronRight />
            </Button>
          </>
        )}

        {/* Thumbnail strip */}
        {hasMultiple && (
          <div className="absolute inset-x-0 bottom-0 z-10 bg-gradient-to-t from-black/80 to-transparent px-4 pt-8 pb-3">
            <div className="mx-auto flex max-w-3xl gap-2 overflow-x-auto pb-1">
              {galleryImages.map((image, imageIndex) => {
                const caption = image.caption?.trim();

                return (
                  <button
                    key={`${image.src}-${imageIndex}`}
                    type="button"
                    onClick={() => onIndexChange(imageIndex)}
                    aria-label={
                      caption
                        ? intl.formatMessage(
                            kostDetailValueMessages.lightboxThumbnailLabel,
                            { index: imageIndex + 1, caption },
                          )
                        : intl.formatMessage(
                            kostDetailValueMessages.lightboxThumbnailView,
                            { index: imageIndex + 1 },
                          )
                    }
                    aria-current={imageIndex === safeIndex}
                    title={caption}
                    className={cn(
                      "h-16 w-24 shrink-0 overflow-hidden rounded-md bg-white/5 outline-none transition-opacity focus-visible:ring-2 focus-visible:ring-white",
                      imageIndex === safeIndex
                        ? "opacity-100 ring-2 ring-white"
                        : "opacity-50 hover:opacity-90",
                    )}
                  >
                    <img
                      src={image.src}
                      alt={caption || ""}
                      className="h-full w-full object-contain"
                    />
                  </button>
                );
              })}
            </div>
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}
