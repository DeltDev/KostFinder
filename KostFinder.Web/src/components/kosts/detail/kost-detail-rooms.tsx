import { Maximize2, MessageCircle } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { MockRoomItem } from "../mock-kosts";
import { formatPrice } from "../utils";
import { cn } from "cn";

export interface KostDetailRoomsProps {
  rooms: MockRoomItem[];
  contactWhatsApp: string;
  kostName: string;
  className?: string;
}

export function KostDetailRooms({
  rooms,
  contactWhatsApp,
  kostName,
  className,
}: KostDetailRoomsProps) {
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
          {rooms.length} Tipe Kamar
        </Badge>
      </div>

      <div className="space-y-4">
        {rooms.map((room) => (
          <Card
            key={room.id}
            className="overflow-hidden border-border/80 shadow-sm"
          >
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 p-4 sm:p-5">
              {/* Room Thumbnail */}
              <div className="relative aspect-[4/3] sm:aspect-auto rounded-xl overflow-hidden border bg-muted">
                <img
                  src={room.image}
                  alt={room.name}
                  className="w-full h-full object-cover"
                />
                {!room.isAvailable && (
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
                      {room.name}
                    </h3>
                    <Badge
                      variant={room.isAvailable ? "default" : "secondary"}
                      className="text-xs"
                    >
                      {room.isAvailable
                        ? `${room.availableCount} Kamar Tersedia`
                        : "Penuh"}
                    </Badge>
                  </div>

                  <div className="flex items-center gap-3 text-xs text-muted-foreground">
                    <span className="flex items-center gap-1">
                      <Maximize2 className="size-3.5" />
                      {room.size}
                    </span>
                    <span>•</span>
                    <span>Tipe {room.type}</span>
                  </div>

                  {/* Room Amenities Badges */}
                  <div className="flex flex-wrap gap-1.5 pt-1">
                    {room.facilities.map((fac) => (
                      <Badge
                        key={fac}
                        variant="outline"
                        className="text-[11px] font-normal"
                      >
                        {fac}
                      </Badge>
                    ))}
                  </div>
                </div>

                <div className="flex items-center justify-between pt-2 border-t border-border/60">
                  <div>
                    <div className="text-xs text-muted-foreground">Harga sewa</div>
                    <div className="text-lg font-extrabold text-primary">
                      {formatPrice(room.priceMonthly)}
                      <span className="text-xs font-normal text-muted-foreground">
                        {" "}
                        / bulan
                      </span>
                    </div>
                  </div>

                  <a
                    href={`https://wa.me/${contactWhatsApp}?text=${encodeURIComponent(
                      `Halo, saya tertarik dengan ${room.name} di ${kostName}. Apakah masih tersedia?`,
                    )}`}
                    target="_blank"
                    rel="noopener noreferrer"
                  >
                    <Button
                      size="sm"
                      disabled={!room.isAvailable}
                      className="gap-1.5 font-semibold cursor-pointer"
                    >
                      <MessageCircle className="size-4" />
                      <span>Tanya Kamar</span>
                    </Button>
                  </a>
                </div>
              </div>
            </div>
          </Card>
        ))}
      </div>
    </section>
  );
}
