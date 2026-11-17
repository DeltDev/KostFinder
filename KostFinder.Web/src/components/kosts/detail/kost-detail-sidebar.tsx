import { Check, MessageCircle, Phone } from "lucide-react";
import type { KostDetailResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import type { KostItem } from "../types";
import { formatPrice } from "../utils";
import { cn } from "cn";

export interface KostDetailSidebarProps {
  kost: KostDetailResponseDto | KostItem;
  className?: string;
}

export function KostDetailSidebar({ kost, className }: KostDetailSidebarProps) {
  const availableRooms =
    "availableRooms" in kost && typeof kost.availableRooms === "number"
      ? kost.availableRooms
      : (kost.rooms?.reduce((acc, r) => acc + (r.availableRooms ?? 0), 0) ?? 0);

  const rawPhone =
    ("contactWhatsApp" in kost ? kost.contactWhatsApp : undefined) ||
    kost.contactNumber ||
    "";
  const cleanPhone = rawPhone.replace(/\D/g, "").replace(/^0/, "62");
  const contactName = kost.contactName || "Pemilik";

  return (
    <div className={cn("sticky top-20 z-10", className)}>
      <Card className="p-6 border-border/80 shadow-md space-y-5 bg-card">
        <div>
          <div className="text-xs text-muted-foreground">Harga mulai dari</div>
          <div className="text-2xl font-extrabold text-foreground tracking-tight">
            {formatPrice(kost.basePriceMonthly ?? 0)}
            <span className="text-xs font-normal text-muted-foreground">
              {" "}
              / bulan
            </span>
          </div>
          <div className="text-xs text-emerald-600 font-semibold mt-1">
            ✓ {availableRooms} Kamar Masih Tersedia
          </div>
        </div>

        <Separator />

        {/* Fast Booking / WhatsApp Actions */}
        <div className="space-y-2.5">
          {cleanPhone && (
            <>
              <a
                href={`https://wa.me/${cleanPhone}?text=${encodeURIComponent(
                  `Halo ${contactName}, saya melihat kost ${kost.name || ""} di KostFinder dan ingin menanyakan ketersediaan kamar.`,
                )}`}
                target="_blank"
                rel="noopener noreferrer"
                className="w-full block"
              >
                <Button className="w-full gap-2 font-bold cursor-pointer h-10 shadow-sm">
                  <MessageCircle className="size-4" />
                  <span>Hubungi via WhatsApp</span>
                </Button>
              </a>

              <a href={`tel:${cleanPhone}`} className="w-full block">
                <Button
                  variant="outline"
                  className="w-full gap-2 font-semibold cursor-pointer h-10"
                >
                  <Phone className="size-4" />
                  <span>Telepon {contactName}</span>
                </Button>
              </a>
            </>
          )}
        </div>

        <Separator />

        {/* Quick Policy Notes */}
        <div className="space-y-2 text-xs text-muted-foreground">
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>Akses gerbang bebas 24 jam</span>
          </div>
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>Tidak ada biaya admin tambahan</span>
          </div>
          <div className="flex items-center gap-2">
            <Check className="size-4 text-emerald-500 shrink-0" />
            <span>Dekat rute shuttle / jalan kaki ke kantor</span>
          </div>
        </div>
      </Card>
    </div>
  );
}
