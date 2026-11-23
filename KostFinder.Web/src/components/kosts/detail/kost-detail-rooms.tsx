import { useState } from "react";
import { Images, Maximize2, MessageCircle } from "lucide-react";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { getImageUrl } from "@/lib/image";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import type { MockRoomItem } from "../mock-kosts";
import { cn } from "cn";
import {
  KostGalleryDialog,
  type KostGalleryImage,
} from "../kost-gallery-dialog";

export interface KostDetailRoomsProps {
  rooms?: Array<RoomDetailResponseDto | MockRoomItem> | null;
  contactWhatsApp?: string | null;
  contactName?: string | null;
  kostName?: string | null;
  className?: string;
}

export function KostDetailRooms({
  rooms = [],
  contactWhatsApp,
  contactName,
  kostName = "Kost",
  className,
}: KostDetailRoomsProps) {
  const intl = useIntl();
  const roomList = rooms ?? [];
  const [roomViewer, setRoomViewer] = useState<{
    images: KostGalleryImage[];
    index: number;
    title: string;
  } | null>(null);

  if (roomList.length === 0) {
    return (
      <section id="rooms-section" className={cn("space-y-4 scroll-mt-20", className)}>
        <h2 className="text-xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(kostDetailMessages.roomsTitle)}
        </h2>
        <Card className="p-6 text-center text-xs text-muted-foreground border-dashed">
          {intl.formatMessage(kostDetailMessages.roomsEmpty)}
        </Card>
      </section>
    );
  }

  // Clean WhatsApp number
  const cleanPhone = (contactWhatsApp ?? "").replace(/\D/g, "").replace(/^0/, "62");

  return (
    <section id="rooms-section" className={cn("space-y-4 scroll-mt-20", className)}>
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold tracking-tight text-foreground">
            {intl.formatMessage(kostDetailMessages.roomsTitle)}
          </h2>
          <p className="text-xs text-muted-foreground mt-0.5">
            {intl.formatMessage(kostDetailMessages.roomsSubtitle)}
          </p>
        </div>
        <Badge variant="outline" className="text-xs">
          {intl.formatMessage(kostDetailValueMessages.roomTypeCount, {
            count: roomList.length,
          })}
        </Badge>
      </div>

      <div className="space-y-4">
        {roomList.map((room) => {
          const isAvailable =
            "isAvailable" in room
              ? room.isAvailable
              : ((room.availableRooms ?? 0) > 0);

          const availableCount =
            "availableCount" in room
              ? room.availableCount
              : (room.availableRooms ?? 0);

          const size =
            "size" in room
              ? room.size
              : room.length && room.width
                ? `${room.length} x ${room.width} m`
                : null;

          const roomFacilities = (room.facilities ?? [])
            .map((fac) => (typeof fac === "string" ? fac : fac.name ?? ""))
            .filter(Boolean);

          // Full-size photos for the lightbox
          const roomGalleryImages: KostGalleryImage[] = (
            "image" in room
              ? [{ src: getImageUrl(room.image as string) }]
              : (room.images ?? []).map((image) => ({
                  src: getImageUrl(image.imagePath || image.thumbnailPath),
                  caption: image.caption?.trim() || undefined,
                }))
          ).filter((image) => Boolean(image.src));

          // Thumbnail-first cover for the card
          const roomCover =
            "image" in room
              ? getImageUrl(room.image as string)
              : getImageUrl(
                  room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath,
                );

          const roomPrice = room.priceMonthly ?? 0;
          const roomType = "type" in room ? room.type : undefined;
          const roomDescription =
            ("description" in room ? room.description : undefined)?.trim();

          const waUrl = cleanPhone
            ? `https://wa.me/${cleanPhone}?text=${encodeURIComponent(
                intl.formatMessage(kostDetailValueMessages.roomInquiry, {
                  contactName:
                    contactName ||
                    intl.formatMessage(kostDetailMessages.ownerFallback),
                  roomName:
                    room.name ||
                    intl.formatMessage(kostDetailMessages.roomFallback),
                  kostName,
                }),
              )}`
            : undefined;

          return (
            <Card
              key={room.id}
              className="flex flex-col overflow-hidden border-border/80 shadow-sm sm:h-[320px]"
            >
              <CardContent className="flex min-h-0 flex-1 flex-col gap-4 p-4 sm:flex-row sm:p-5">
                {/* Room Thumbnail */}
                <div className="relative aspect-[4/3] w-full shrink-0 overflow-hidden rounded-xl border bg-muted sm:aspect-auto sm:h-full sm:w-1/3">
                  {roomGalleryImages.length > 0 ? (
                    <button
                      type="button"
                      onClick={() =>
                        setRoomViewer({
                          images: roomGalleryImages,
                          index: 0,
                          title:
                            room.name ||
                            intl.formatMessage(kostDetailMessages.roomPhotoTitle),
                        })
                      }
                      aria-label={intl.formatMessage(
                        kostDetailValueMessages.viewRoomPhotos,
                        {
                          count: roomGalleryImages.length,
                          roomName:
                            room.name ||
                            intl.formatMessage(kostDetailMessages.roomFallback),
                        },
                      )}
                      className="group relative block size-full cursor-zoom-in overflow-hidden outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
                    >
                      <img
                        src={roomCover || roomGalleryImages[0].src}
                        alt={
                          room.name ||
                          intl.formatMessage(kostDetailMessages.roomPhotoTitle)
                        }
                        className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
                      />

                      {roomGalleryImages.length > 1 && (
                        <>
                          <span className="absolute right-2 bottom-2 z-10 flex items-center gap-1 rounded-full bg-black/60 px-2 py-1 text-[11px] font-medium text-white backdrop-blur-sm">
                            <Images className="size-3" />
                            {roomGalleryImages.length}
                          </span>
                          <span className="absolute inset-0 hidden items-center justify-center gap-1.5 bg-black/0 text-xs font-medium text-white opacity-0 transition-all duration-300 group-hover:bg-black/25 group-hover:opacity-100 sm:flex">
                            <Maximize2 className="size-4" />
                            {intl.formatMessage(
                              kostDetailMessages.viewAllPhotos,
                            )}
                          </span>
                        </>
                      )}
                    </button>
                  ) : (
                    <div className="flex size-full min-h-32 items-center justify-center px-3 text-center text-xs text-muted-foreground">
                      {intl.formatMessage(kostDetailMessages.roomPhotoUnavailable)}
                    </div>
                  )}

                  {!isAvailable && (
                    <div className="pointer-events-none absolute inset-0 bg-background/80 backdrop-blur-[2px] flex items-center justify-center">
                      <span className="font-bold text-xs text-destructive">
                        {intl.formatMessage(kostDetailMessages.roomFull)}
                      </span>
                    </div>
                  )}
                </div>

                {/* Room Information */}
                <div className="flex min-h-0 min-w-0 flex-1 flex-col gap-3">
                  <div className="flex min-h-0 flex-1 flex-col gap-1.5 overflow-hidden">
                    <div className="flex items-start justify-between gap-2">
                      <h3 className="font-bold text-base text-foreground">
                        {room.name ||
                          intl.formatMessage(kostDetailMessages.roomTypeFallback)}
                      </h3>
                      <Badge
                        variant={isAvailable ? "default" : "secondary"}
                        className="text-xs"
                      >
                        {isAvailable
                          ? intl.formatMessage(
                              kostDetailValueMessages.roomAvailableBadge,
                              { count: availableCount },
                            )
                          : intl.formatMessage(
                              kostDetailMessages.roomFullShort,
                            )}
                      </Badge>
                    </div>

                    <div className="flex items-center gap-3 text-xs text-muted-foreground">
                      {size && (
                        <span className="flex items-center gap-1">
                          <Maximize2 className="size-3.5" />
                          {size}
                        </span>
                      )}
                      {roomType && (
                        <>
                          <span>•</span>
                          <span>
                            {intl.formatMessage(
                              kostDetailValueMessages.roomTypeLabel,
                              { type: roomType },
                            )}
                          </span>
                        </>
                      )}
                    </div>

                    {roomDescription && (
                      <p className="text-xs leading-relaxed text-muted-foreground whitespace-pre-line">
                        {roomDescription}
                      </p>
                    )}

                    {/* Room Amenities Badges */}
                    {roomFacilities.length > 0 && (
                      <div className="flex flex-wrap gap-1.5 pt-1">
                        {roomFacilities.map((fac, idx) => (
                          <Badge
                            key={`${fac}-${idx}`}
                            variant="outline"
                            className="text-[11px] font-normal"
                          >
                            {fac}
                          </Badge>
                        ))}
                      </div>
                    )}
                  </div>

                  <Separator />
                  <div className="flex items-center justify-between gap-3">
                    <div>
                      <div className="text-xs text-muted-foreground">
                        {intl.formatMessage(kostDetailMessages.roomPriceLabel)}
                      </div>
                      <div className="text-lg font-extrabold text-primary">
                        {intl.formatNumber(roomPrice, {
                          style: "currency",
                          currency: "IDR",
                          maximumFractionDigits: 0,
                        })}
                        <span className="text-xs font-normal text-muted-foreground">
                          {" "}
                          {intl.formatMessage(kostDetailMessages.perMonth)}
                        </span>
                      </div>
                    </div>

                    {waUrl && (
                      <a href={waUrl} target="_blank" rel="noopener noreferrer">
                        <Button
                          size="sm"
                          disabled={!isAvailable}
                          className="font-semibold cursor-pointer"
                        >
                          <MessageCircle data-icon="inline-start" />
                          <span>{intl.formatMessage(kostDetailMessages.askRoom)}</span>
                        </Button>
                      </a>
                    )}
                  </div>
                </div>
              </CardContent>
            </Card>
          );
        })}
      </div>

      {roomViewer && (
        <KostGalleryDialog
          images={roomViewer.images}
          index={roomViewer.index}
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) setRoomViewer(null);
          }}
          onIndexChange={(index) =>
            setRoomViewer((current) =>
              current ? { ...current, index } : current,
            )
          }
          title={roomViewer.title}
        />
      )}
    </section>
  );
}
