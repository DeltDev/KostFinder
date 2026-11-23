import { Button } from "@/components/ui/button";
import {
  Carousel,
  CarouselContent,
  CarouselItem,
  CarouselNext,
  CarouselPrevious,
  type CarouselApi,
} from "@/components/ui/carousel";
import { Dialog, DialogContent, DialogTitle } from "@/components/ui/dialog";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { cn } from "cn";
import { X, ZoomIn, ZoomOut } from "lucide-react";
import {
  useCallback,
  useEffect,
  useRef,
  useState,
  type KeyboardEvent as ReactKeyboardEvent,
  type PointerEvent,
} from "react";
import { useIntl } from "react-intl";

export interface KostGalleryImage {
  src: string;
  thumbnail?: string;
  caption?: string | null;
}

export interface KostGalleryDialogProps {
  images: Array<string | KostGalleryImage>;
  index: number;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onIndexChange: (index: number) => void;
  title?: string | null;
}

const MIN_SCALE = 1;
const MAX_SCALE = 3;
const SCALE_STEP = 0.5;
const PAN_LIMIT = 180;

/** Stored photos have a `{name}_thumb.webp` sibling; external URLs are used as-is. */
function toThumbnailUrl(src: string): string {
  if (/_thumb\.webp(?=$|[?#])/i.test(src)) return src;
  return src.replace(/\.webp(?=$|[?#])/i, "_thumb.webp");
}

/**
 * Full-screen photo viewer built from Dialog + Carousel. Embla provides swipe and keyboard
 * arrows; zoom is layered on top by disabling drag while a photo is magnified.
 */
export function KostGalleryDialog({
  images,
  index,
  open,
  onOpenChange,
  onIndexChange,
  title,
}: KostGalleryDialogProps) {
  const intl = useIntl();
  const [api, setApi] = useState<CarouselApi>();
  const [scale, setScale] = useState(MIN_SCALE);
  const [offset, setOffset] = useState({ x: 0, y: 0 });
  const panStart = useRef<{
    x: number;
    y: number;
    ox: number;
    oy: number;
  } | null>(null);
  const stageRef = useRef<HTMLDivElement | null>(null);
  const scaleRef = useRef(scale);
  scaleRef.current = scale;

  const galleryImages: KostGalleryImage[] = images
    .map((image) =>
      typeof image === "string"
        ? { src: image, thumbnail: toThumbnailUrl(image) }
        : { ...image, thumbnail: image.thumbnail || toThumbnailUrl(image.src) },
    )
    .filter((image) => Boolean(image.src));

  const total = galleryImages.length;
  const safeIndex = Math.min(Math.max(index, 0), Math.max(total - 1, 0));
  const currentImage = galleryImages[safeIndex];
  const hasMultiple = total > 1;

  const zoomIn = useCallback(
    () => setScale((value) => Math.min(MAX_SCALE, value + SCALE_STEP)),
    [],
  );
  const zoomOut = useCallback(
    () => setScale((value) => Math.max(MIN_SCALE, value - SCALE_STEP)),
    [],
  );
  const resetZoom = useCallback(() => setScale(MIN_SCALE), []);

  // Keep the carousel and the controlled index in sync (thumbnail clicks vs. swipes).
  useEffect(() => {
    if (!api || !hasMultiple) return;
    const onSelect = () => onIndexChange(api.selectedScrollSnap());
    api.on("select", onSelect);
    return () => {
      api.off("select", onSelect);
    };
  }, [api, hasMultiple, onIndexChange]);

  useEffect(() => {
    if (!api || !hasMultiple || api.selectedScrollSnap() === safeIndex) return;
    api.scrollTo(safeIndex);
  }, [api, hasMultiple, safeIndex]);

  useEffect(() => {
    setScale(MIN_SCALE);
    setOffset({ x: 0, y: 0 });
    panStart.current = null;
  }, [open, safeIndex]);

  useEffect(() => {
    if (scale === MIN_SCALE) setOffset({ x: 0, y: 0 });
  }, [scale]);

  // Base UI's dialog popup stops arrow keys from bubbling, so handle them in the capture phase.
  const handleKeyDownCapture = (event: ReactKeyboardEvent<HTMLDivElement>) => {
    const target = event.target as HTMLElement | null;

    // The carousel handles arrows itself when focus is inside it.
    if (target?.closest('[data-slot="carousel"]')) return;

    if (event.key === "ArrowLeft") {
      event.preventDefault();
      event.stopPropagation();
      api?.scrollPrev();
    } else if (event.key === "ArrowRight") {
      event.preventDefault();
      event.stopPropagation();
      api?.scrollNext();
    } else if (event.key === "+" || event.key === "=") {
      event.preventDefault();
      zoomIn();
    } else if (event.key === "-" || event.key === "_") {
      event.preventDefault();
      zoomOut();
    }
  };

  // Native wheel listener so the page never scrolls while zooming the photo.
  useEffect(() => {
    const stage = stageRef.current;
    if (!open || !stage) return;
    const onWheel = (event: WheelEvent) => {
      event.preventDefault();
      if (event.deltaY < 0) zoomIn();
      else zoomOut();
    };
    stage.addEventListener("wheel", onWheel, { passive: false });
    return () => stage.removeEventListener("wheel", onWheel);
  }, [open, zoomIn, zoomOut]);

  const handlePointerDown = (event: PointerEvent<HTMLDivElement>) => {
    if (scale === MIN_SCALE) return;
    event.preventDefault();
    panStart.current = {
      x: event.clientX,
      y: event.clientY,
      ox: offset.x,
      oy: offset.y,
    };
    event.currentTarget.setPointerCapture(event.pointerId);
  };

  const handlePointerMove = (event: PointerEvent<HTMLDivElement>) => {
    const start = panStart.current;
    if (!start) return;
    const limit = PAN_LIMIT * (scale - 1);
    setOffset({
      x: Math.max(-limit, Math.min(limit, start.ox + event.clientX - start.x)),
      y: Math.max(-limit, Math.min(limit, start.oy + event.clientY - start.y)),
    });
  };

  const handlePointerUp = (event: PointerEvent<HTMLDivElement>) => {
    if (!panStart.current) return;
    panStart.current = null;
    if (event.currentTarget.hasPointerCapture(event.pointerId)) {
      event.currentTarget.releasePointerCapture(event.pointerId);
    }
  };

  // Embla reads this callback on drag start; a stable function avoids re-init churn.
  const watchDrag = useCallback(() => scaleRef.current === MIN_SCALE, []);

  if (total === 0) return null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        showCloseButton={false}
        onKeyDownCapture={handleKeyDownCapture}
        className={cn(
          "flex flex-col gap-0 overflow-hidden border-0 bg-background p-0 text-foreground shadow-none",
          "h-dvh w-screen max-w-none rounded-none sm:max-w-none",
          "xl:aspect-[16/10] xl:h-[90vh] xl:w-auto xl:max-w-[calc(100vw-3rem)] xl:rounded-xl",
        )}
      >
        <DialogTitle className="sr-only">
          {title || intl.formatMessage(kostDetailMessages.lightboxGalleryTitle)}
        </DialogTitle>

        <header className="flex shrink-0 items-center justify-between gap-3 px-4 py-3 sm:px-6">
          <div className="flex min-w-0 items-center gap-2">
            <p className="truncate text-sm font-medium">{title}</p>
            {hasMultiple && (
              <span className="shrink-0 rounded-full bg-muted px-2.5 py-1 text-xs font-medium tabular-nums text-muted-foreground">
                {safeIndex + 1} / {total}
              </span>
            )}
          </div>

          <div className="flex shrink-0 items-center gap-1">
            <Button
              variant="ghost"
              size="icon-sm"
              onClick={zoomOut}
              disabled={scale === MIN_SCALE}
              title={intl.formatMessage(kostDetailMessages.galleryZoomOut)}
              aria-label={intl.formatMessage(kostDetailMessages.galleryZoomOut)}
            >
              <ZoomOut />
            </Button>
            <span className="w-10 text-center text-xs tabular-nums text-muted-foreground">
              {Math.round(scale * 100)}%
            </span>
            <Button
              variant="ghost"
              size="icon-sm"
              onClick={zoomIn}
              disabled={scale === MAX_SCALE}
              title={intl.formatMessage(kostDetailMessages.galleryZoomIn)}
              aria-label={intl.formatMessage(kostDetailMessages.galleryZoomIn)}
            >
              <ZoomIn />
            </Button>
            <Button
              variant="ghost"
              size="icon-sm"
              onClick={() => onOpenChange(false)}
              title={intl.formatMessage(kostDetailMessages.lightboxClose)}
              aria-label={intl.formatMessage(kostDetailMessages.lightboxClose)}
            >
              <X />
            </Button>
          </div>
        </header>

        <div ref={stageRef} className="relative min-h-0 flex-1">
          <Carousel
            setApi={setApi}
            opts={{ align: "start", loop: hasMultiple, watchDrag }}
            className="size-full [&>div]:h-full"
          >
            <CarouselContent className="-ml-0 size-full">
              {galleryImages.map((image, imageIndex) => (
                <CarouselItem
                  key={`${image.src}-${imageIndex}`}
                  className="size-full pl-0"
                >
                  <div
                    onPointerDown={handlePointerDown}
                    onPointerMove={handlePointerMove}
                    onPointerUp={handlePointerUp}
                    onPointerCancel={handlePointerUp}
                    onDoubleClick={scale === MIN_SCALE ? zoomIn : resetZoom}
                    className={cn(
                      "flex size-full items-center justify-center overflow-hidden",
                      scale > MIN_SCALE && "touch-none",
                    )}
                  >
                    <img
                      src={image.src}
                      alt={
                        image.caption ||
                        intl.formatMessage(kostDetailValueMessages.lightboxAlt, {
                          title: title || "",
                          index: imageIndex + 1,
                        })
                      }
                      draggable={false}
                      className={cn(
                        "max-h-full max-w-full select-none object-contain",
                        scale > MIN_SCALE
                          ? "cursor-grab active:cursor-grabbing"
                          : "cursor-zoom-in",
                      )}
                      style={{
                        transform: `translate(${offset.x}px, ${offset.y}px) scale(${scale})`,
                      }}
                    />
                  </div>
                </CarouselItem>
              ))}
            </CarouselContent>

            {hasMultiple && (
              <>
                <CarouselPrevious
                  variant="ghost"
                  className="left-2 size-9 rounded-full bg-muted/70"
                />
                <CarouselNext
                  variant="ghost"
                  className="right-2 size-9 rounded-full bg-muted/70"
                />
              </>
            )}
          </Carousel>
        </div>

        <footer className="flex shrink-0 flex-col gap-2 px-4 pt-2 pb-4 sm:px-6">
          <p className="min-h-5 text-center text-sm text-muted-foreground">
            {currentImage?.caption}
          </p>
          {hasMultiple && (
            <div className="flex items-center justify-center gap-2 overflow-x-auto overflow-y-visible py-2">
              {galleryImages.map((image, imageIndex) => (
                <button
                  key={`${image.src}-${imageIndex}`}
                  type="button"
                  onClick={() => onIndexChange(imageIndex)}
                  aria-label={intl.formatMessage(
                    image.caption
                      ? kostDetailValueMessages.lightboxThumbnailLabel
                      : kostDetailValueMessages.lightboxThumbnailView,
                    image.caption
                      ? { index: imageIndex + 1, caption: image.caption }
                      : { index: imageIndex + 1 },
                  )}
                  aria-current={imageIndex === safeIndex}
                  className={cn(
                    "size-14 shrink-0 overflow-hidden rounded-md outline-none ring-1 ring-foreground/10 transition-opacity focus-visible:ring-2 focus-visible:ring-ring sm:size-16",
                    imageIndex === safeIndex
                      ? "opacity-100 ring-2 ring-primary"
                      : "opacity-60 hover:opacity-100",
                  )}
                >
                  <img
                    src={image.thumbnail}
                    alt=""
                    className="size-full object-cover"
                  />
                </button>
              ))}
            </div>
          )}
        </footer>
      </DialogContent>
    </Dialog>
  );
}
