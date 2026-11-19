import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Archive,
  Bath,
  Bed,
  CheckCircle2,
  Flame,
  Image as ImageIcon,
  Laptop,
  Layers,
  Maximize2,
  MessageCircle,
  Refrigerator,
  Wind,
} from "lucide-react";
import { useState } from "react";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { getImageUrl } from "@/lib/image";
import { useIntl } from "react-intl";
import type { PublicRoomTier } from "./types";

export interface RoomDetailModalProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  room: PublicRoomTier | null;
  contactWhatsApp?: string;
}

export function RoomDetailModal({
  open,
  onOpenChange,
  room,
  contactWhatsApp = "081234567890",
}: RoomDetailModalProps) {
  const intl = useIntl();
  if (!room) return null;

  const [activeImageIdx, setActiveImageIdx] = useState(0);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const images = room.images ?? [];
  const currentImage = images[activeImageIdx] || images[0];

  const getFacilityIcon = (name: string) => {
    const lower = name.toLowerCase();
    if (lower.includes("mandi") || lower.includes("bath")) return <Bath className="size-4" />;
    if (lower.includes("ac") || lower.includes("wind")) return <Wind className="size-4" />;
    if (lower.includes("kasur") || lower.includes("bed")) return <Bed className="size-4" />;
    if (lower.includes("lemari")) return <Archive className="size-4" />;
    if (lower.includes("meja") || lower.includes("kerja")) return <Laptop className="size-4" />;
    if (lower.includes("heater") || lower.includes("panas")) return <Flame className="size-4" />;
    if (lower.includes("jendela")) return <Maximize2 className="size-4" />;
    if (lower.includes("kulkas")) return <Refrigerator className="size-4" />;
    return <CheckCircle2 className="size-4" />;
  };

  const cleanPhone = contactWhatsApp.replace(/\D/g, "");
  const waUrl = `https://wa.me/${cleanPhone.startsWith("0") ? "62" + cleanPhone.slice(1) : cleanPhone}?text=${encodeURIComponent(
    intl.formatMessage(kostDetailValueMessages.roomDetailInquiry, {
      roomName: room.name,
    })
  )}`;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto p-4 sm:p-6">
        <DialogHeader>
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
            <div>
              <DialogTitle className="text-lg font-bold text-foreground">
                {room.name}
              </DialogTitle>
              <DialogDescription className="text-xs text-muted-foreground mt-0.5">
                {intl.formatMessage(kostDetailMessages.roomDetailDescription)}
              </DialogDescription>
            </div>

            <div className="flex items-center gap-2 self-start sm:self-auto">
              {room.availableRooms > 0 ? (
                <Badge
                  variant="outline"
                  className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-xs font-semibold"
                >
                  {intl.formatMessage(
                    kostDetailValueMessages.roomDetailRoomsAvailable,
                    { count: room.availableRooms },
                  )}
                </Badge>
              ) : (
                <Badge variant="secondary" className="text-muted-foreground text-xs font-semibold">
                  {intl.formatMessage(kostDetailMessages.roomDetailFull)}
                </Badge>
              )}
            </div>
          </div>
        </DialogHeader>

        {/* Photo Gallery Viewer */}
        <div className="flex flex-col gap-2 pt-2">
          <div className="relative aspect-video w-full rounded-lg overflow-hidden bg-muted flex items-center justify-center border">
            {currentImage ? (
              <img
                src={getImageUrl(currentImage.imagePath)}
                alt={currentImage.caption || room.name}
                className="size-full object-cover"
              />
            ) : (
              <div className="flex flex-col items-center gap-1 text-muted-foreground">
                <ImageIcon className="size-10 stroke-1" />
                <span className="text-xs">
                  {intl.formatMessage(kostDetailMessages.roomDetailNoPhoto)}
                </span>
              </div>
            )}

            {currentImage?.caption && (
              <div className="absolute bottom-2 left-2 rounded-md bg-black/70 backdrop-blur-xs px-2.5 py-1 text-white text-xs">
                {currentImage.caption}
              </div>
            )}
          </div>

          {/* Thumbnails row */}
          {images.length > 1 && (
            <div className="flex items-center gap-2 overflow-x-auto pb-1">
              {images.map((img, idx) => (
                <button
                  key={idx}
                  type="button"
                  onClick={() => setActiveImageIdx(idx)}
                  className={`relative size-16 shrink-0 rounded-md overflow-hidden border-2 transition-all ${
                    activeImageIdx === idx
                      ? "border-primary ring-2 ring-primary/20"
                      : "border-transparent opacity-70 hover:opacity-100"
                  }`}
                >
                  <img
                    src={getImageUrl(img.thumbnailPath || img.imagePath)}
                    alt={
                      img.caption ||
                      intl.formatMessage(
                        kostDetailValueMessages.roomDetailPhotoAlt,
                        { index: idx + 1 },
                      )
                    }
                    className="size-full object-cover"
                  />
                </button>
              ))}
            </div>
          )}
        </div>

        {/* Specifications */}
        <div className="flex flex-col gap-4 text-xs pt-2">
          {/* Price & Dimensions Highlight */}
          <div className="grid grid-cols-2 gap-3 p-3 rounded-lg border bg-muted/20">
            <div>
              <span className="text-[11px] text-muted-foreground block">
                {intl.formatMessage(kostDetailMessages.roomDetailPrice)}
              </span>
              <span className="text-base font-bold text-foreground">
                {formatPrice(room.priceMonthly)}
              </span>
              <span className="text-[11px] text-muted-foreground">
                {" "}
                {intl.formatMessage(kostDetailMessages.perMonth)}
              </span>
            </div>

            <div>
              <span className="text-[11px] text-muted-foreground block">
                {intl.formatMessage(kostDetailMessages.roomDetailDimensions)}
              </span>
              <div className="flex items-center gap-1.5 text-xs font-semibold text-foreground mt-0.5">
                <Layers className="size-3.5 text-muted-foreground" />
                <span>
                  {room.length && room.width
                    ? intl.formatMessage(
                        kostDetailValueMessages.roomDetailDimensions,
                        { length: room.length, width: room.width },
                      )
                    : intl.formatMessage(
                        kostDetailMessages.roomDetailStandardSize,
                      )}
                </span>
              </div>
            </div>
          </div>

          {/* Description */}
          {room.description && (
            <div className="flex flex-col gap-1">
              <span className="font-semibold text-foreground">
                {intl.formatMessage(kostDetailMessages.roomDetailRoomDescription)}
              </span>
              <p className="text-muted-foreground leading-relaxed">
                {room.description}
              </p>
            </div>
          )}

          {/* Room Facilities */}
          <div className="flex flex-col gap-2">
            <span className="font-semibold text-foreground">
              {intl.formatMessage(kostDetailMessages.roomDetailFacilities)}
            </span>
            <div className="grid grid-cols-2 sm:grid-cols-3 gap-2">
              {room.facilities.map((facility) => (
                <div
                  key={facility.id}
                  className="flex items-center gap-2 p-2 rounded-md border bg-card text-foreground"
                >
                  <span className="text-primary">{getFacilityIcon(facility.name)}</span>
                  <span className="text-xs font-medium">{facility.name}</span>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Contact Action */}
        <div className="flex items-center justify-between pt-4 border-t gap-3">
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={() => onOpenChange(false)}
          >
            {intl.formatMessage(kostDetailMessages.roomDetailClose)}
          </Button>

          <Button
            size="sm"
            className="gap-2 bg-emerald-600 hover:bg-emerald-700 text-white"
            onClick={() => window.open(waUrl, "_blank")}
          >
            <MessageCircle className="size-4" />
            <span>
              {intl.formatMessage(kostDetailMessages.roomDetailAskWhatsApp)}
            </span>
          </Button>
        </div>
      </DialogContent>
    </Dialog>
  );
}

