import { Maximize2, MessageCircle } from "lucide-react";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { getImageUrl } from "@/lib/image";
import type { MockRoomItem } from "../mock-kosts";
import { formatPrice } from "../utils";
import { cn } from "cn";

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
  const roomList = rooms ?? [];

  if (roomList.length === 0) {
    return (
      <section id="rooms-section" className={cn("space-y-4 scroll-mt-20", className)}>
        <h2 className="text-xl font-bold tracking-tight text-foreground">
          Pilihan Kamar
        </h2>
        <Card className="p-6 text-center text-xs text-muted-foreground border-dashed">
          Belum ada data tipe kamar yang terdaftar untuk kost ini.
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
            Pilihan Kamar
          </h2>
          <p className="text-xs text-muted-foreground mt-0.5">
            Pilih tipe kamar yang sesuai dengan kebutuhan Anda
          </p>
        </div>
        <Badge variant="outline" className="text-xs">
          {roomList.length} Tipe Kamar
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

          const roomImage =
            "image" in room
              ? getImageUrl(room.image as string)
              : getImageUrl(
                  room.images?.[0]?.thumbnailPath || room.images?.[0]?.imagePath,
                );

          const roomPrice = room.priceMonthly ?? 0;
          const roomType = "type" in room ? room.type : undefined;

          const waUrl = cleanPhone
            ? `https://wa.me/${cleanPhone}?text=${encodeURIComponent(
                `Halo ${contactName || "Pemilik"}, saya tertarik dengan ${room.name || "kamar"} di ${kostName}. Apakah masih tersedia?`,
              )}`
            : undefined;

          return (
            <Card
              key={room.id}
              className="overflow-hidden border-border/80 shadow-sm"
            >
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 p-4 sm:p-5">
                {/* Room Thumbnail */}
                <div className="relative aspect-[4/3] sm:aspect-auto rounded-xl overflow-hidden border bg-muted">
                  <img
                    src={roomImage}
                    alt={room.name || "Foto Kamar"}
                    className="w-full h-full object-cover"
                  />
                  {!isAvailable && (
                    <div className="absolute inset-0 bg-background/80 backdrop-blur-[2px] flex items-center justify-center">
                      <span className="font-bold text-xs text-destructive">
                        Kamar Penuh
                      </span>
                    </div>
                  )}
                </div>

                {/* Room Information */}
                <div className="sm:col-span-2 flex flex-col justify-between space-y-3">
                  <div className="space-y-1.5">
                    <div className="flex items-start justify-between gap-2">
                      <h3 className="font-bold text-base text-foreground">
                        {room.name || "Tipe Kamar"}
                      </h3>
                      <Badge
                        variant={isAvailable ? "default" : "secondary"}
                        className="text-xs"
                      >
                        {isAvailable
                          ? `${availableCount} Kamar Tersedia`
                          : "Penuh"}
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
                          <span>Tipe {roomType}</span>
                        </>
                      )}
                    </div>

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

                  <div className="flex items-center justify-between pt-2 border-t border-border/60">
                    <div>
                      <div className="text-xs text-muted-foreground">Harga sewa</div>
                      <div className="text-lg font-extrabold text-primary">
                        {formatPrice(roomPrice)}
                        <span className="text-xs font-normal text-muted-foreground">
                          {" "}
                          / bulan
                        </span>
                      </div>
                    </div>

                    {waUrl && (
                      <a href={waUrl} target="_blank" rel="noopener noreferrer">
                        <Button
                          size="sm"
                          disabled={!isAvailable}
                          className="gap-1.5 font-semibold cursor-pointer"
                        >
                          <MessageCircle className="size-4" />
                          <span>Tanya Kamar</span>
                        </Button>
                      </a>
                    )}
                  </div>
                </div>
              </div>
            </Card>
          );
        })}
      </div>
    </section>
  );
}
