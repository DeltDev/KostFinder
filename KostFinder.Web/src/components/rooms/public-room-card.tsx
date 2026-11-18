import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Image as ImageIcon, Info, Layers, MessageCircle } from "lucide-react";
import { getImageUrl } from "@/lib/image";
import type { PublicRoomTier } from "./types";

export interface PublicRoomCardProps {
  room: PublicRoomTier;
  onViewDetail: (room: PublicRoomTier) => void;
  contactWhatsApp?: string;
  className?: string;
}

export function PublicRoomCard({
  room,
  onViewDetail,
  contactWhatsApp = "081234567890",
  className = "",
}: PublicRoomCardProps) {
  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const primaryImage =
    room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath;

  const isAvailable = room.availableRooms > 0;

  const cleanPhone = contactWhatsApp.replace(/\D/g, "");
  const waUrl = `https://wa.me/${cleanPhone.startsWith("0") ? "62" + cleanPhone.slice(1) : cleanPhone}?text=${encodeURIComponent(
    `Halo, saya ingin menanyakan ketersediaan kamar tipe "${room.name}" di KostFinder.`
  )}`;

  return (
    <Card
      className={`overflow-hidden border border-border/70 hover:border-primary/50 transition-all flex flex-col justify-between group ${className}`}
    >
      <div>
        {/* Photo with badges */}
        <div className="relative aspect-video w-full bg-muted overflow-hidden flex items-center justify-center">
          {primaryImage ? (
            <img
              src={getImageUrl(primaryImage)}
              alt={room.name}
              className="size-full object-cover group-hover:scale-105 transition-transform duration-300"
            />
          ) : (
            <div className="flex flex-col items-center gap-1 text-muted-foreground">
              <ImageIcon className="size-8 stroke-1" />
              <span className="text-[11px]">Foto Belum Tersedia</span>
            </div>
          )}

          {/* Availability Status Badge */}
          <div className="absolute top-2.5 left-2.5">
            {isAvailable ? (
              <Badge
                variant="outline"
                className="border-emerald-500/40 bg-emerald-500/90 text-white backdrop-blur-xs text-[11px] font-semibold shadow-xs"
              >
                {room.availableRooms} Kamar Kosong
              </Badge>
            ) : (
              <Badge
                variant="secondary"
                className="bg-background/90 text-muted-foreground backdrop-blur-xs text-[11px] font-medium shadow-xs"
              >
                Kamar Penuh
              </Badge>
            )}
          </div>

          {/* Total photos badge */}
          {room.images?.length > 1 && (
            <div className="absolute top-2.5 right-2.5 rounded-full bg-black/60 backdrop-blur-xs px-2 py-0.5 text-[10px] text-white font-medium">
              {room.images.length} Foto
            </div>
          )}

          {/* Price overlay */}
          <div className="absolute bottom-2.5 left-2.5">
            <div className="rounded-lg bg-background/90 backdrop-blur-xs px-2.5 py-1 shadow-sm">
              <span className="text-sm font-bold text-foreground">
                {formatPrice(room.priceMonthly)}
              </span>
              <span className="text-[10px] text-muted-foreground"> /bln</span>
            </div>
          </div>
        </div>

        {/* Info */}
        <CardContent className="p-3.5 flex flex-col gap-2.5">
          <div>
            <h3 className="font-bold text-sm text-foreground line-clamp-1">
              {room.name}
            </h3>
            {(room.length || room.width) && (
              <div className="flex items-center gap-1 text-[11px] text-muted-foreground mt-0.5">
                <Layers className="size-3" />
                <span>
                  {room.length ?? "-"} x {room.width ?? "-"} meter
                </span>
              </div>
            )}
          </div>

          {room.description && (
            <p className="text-xs text-muted-foreground line-clamp-2">
              {room.description}
            </p>
          )}

          {/* Facility Badges */}
          {room.facilities?.length > 0 && (
            <div className="flex flex-wrap gap-1 pt-0.5">
              {room.facilities.slice(0, 4).map((f) => (
                <Badge
                  key={f.id}
                  variant="secondary"
                  className="text-[10px] font-normal px-1.5 py-0.5"
                >
                  {f.name}
                </Badge>
              ))}
              {room.facilities.length > 4 && (
                <Badge
                  variant="outline"
                  className="text-[10px] font-normal px-1.5 py-0.5 text-muted-foreground"
                >
                  +{room.facilities.length - 4} lainnya
                </Badge>
              )}
            </div>
          )}
        </CardContent>
      </div>

      {/* Action Buttons */}
      <div className="p-3.5 pt-0 border-t border-border/40 mt-1 flex items-center gap-2">
        <Button
          type="button"
          variant="outline"
          size="sm"
          className="flex-1 text-xs h-8 gap-1.5"
          onClick={() => onViewDetail(room)}
        >
          <Info className="size-3.5" />
          <span>Lihat Detail</span>
        </Button>

        {isAvailable && (
          <Button
            type="button"
            size="sm"
            className="text-xs h-8 gap-1.5 bg-emerald-600 hover:bg-emerald-700 text-white px-3"
            onClick={() => window.open(waUrl, "_blank")}
            title="Hubungi Pemilik Kost via WhatsApp"
          >
            <MessageCircle className="size-3.5" />
            <span className="hidden sm:inline">Tanya</span>
          </Button>
        )}
      </div>
    </Card>
  );
}

