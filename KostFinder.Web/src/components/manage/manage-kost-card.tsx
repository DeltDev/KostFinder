import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
} from "@/components/ui/card";
import { Link } from "@tanstack/react-router";
import {
  Compass,
  Edit,
  MapPin,
  Minus,
  Plus,
  Power,
  Sparkles,
  UserCheck,
} from "lucide-react";
import type { ManagedKost } from "./types";

export interface ManageKostCardProps {
  kost: ManagedKost;
  onUpdateRooms: (id: string, delta: number) => void;
  onToggleStatus: (id: string) => void;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  className?: string;
}

export function ManageKostCard({
  kost,
  onUpdateRooms,
  onToggleStatus,
  canAssignOwner,
  onAssignOwner,
  className,
}: ManageKostCardProps) {
  const imageUrl = kost.primaryThumbnailUrl || kost.primaryImage || "/images/placeholder.webp";
  const kostName = kost.name ?? "Properti Kost";
  const basePrice = kost.basePriceMonthly ?? 0;
  const availableRooms = kost.availableRooms ?? 0;
  const totalRooms = kost.totalRooms ?? availableRooms;
  const distance = kost.distanceToOfficeMeters ?? kost.distanceMeters ?? 0;
  const officeName = kost.officeName || "kantor terdekat";

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = () => {
    if (kost.status === "Published") {
      return (
        <Badge
          variant="outline"
          className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-xs"
        >
          Tayang di Katalog
        </Badge>
      );
    }
    if (kost.status === "Draft") {
      return (
        <Badge
          variant="outline"
          className="border-amber-500/40 bg-amber-500/10 text-amber-700 dark:text-amber-300 text-xs"
        >
          Draft (Belum Tayang)
        </Badge>
      );
    }
    return (
      <Badge variant="outline" className="text-muted-foreground text-xs">
        Diarsipkan
      </Badge>
    );
  };

  return (
    <Card className={`overflow-hidden flex flex-col justify-between ${className ?? ""}`}>
      <div>
        {/* Top Image Preview & Quick Badges */}
        <div className="relative aspect-[16/9] w-full bg-muted overflow-hidden">
          <img
            src={imageUrl}
            alt={kostName}
            className="h-full w-full object-cover"
          />
          <div className="absolute top-2.5 left-2.5 right-2.5 flex items-center justify-between gap-1.5">
            <div className="flex items-center gap-1">
              <Badge variant="secondary" className="backdrop-blur-md bg-background/80">
                {kost.type}
              </Badge>
              {kost.isOfficialPartner && (
                <Badge className="bg-primary text-primary-foreground gap-1 text-[10px]">
                  <Sparkles className="size-3" /> Rekanan FMLX
                </Badge>
              )}
            </div>
            {getStatusBadge()}
          </div>
        </div>

        <CardHeader className="p-4 pb-2">
          <div className="flex items-start justify-between gap-2">
            <h3 className="font-bold text-base text-foreground line-clamp-1">
              {kostName}
            </h3>
          </div>
          <p className="flex items-center gap-1 text-xs text-muted-foreground line-clamp-1">
            <MapPin className="size-3 text-muted-foreground shrink-0" />
            {kost.address}
          </p>
          <span className="text-xs text-primary font-medium flex items-center gap-1 mt-0.5">
            <Compass className="size-3 shrink-0" />
            {distance} m dari {officeName}
          </span>
        </CardHeader>

        <CardContent className="p-4 pt-1 pb-3 space-y-3">
          <div className="flex items-baseline justify-between border-b pb-2">
            <span className="text-xs text-muted-foreground">Harga Sewa</span>
            <span className="font-bold text-sm text-foreground">
              {formatPrice(basePrice)} / bln
            </span>
          </div>

          {/* Instant Availability Quick Controls */}
          <div className="rounded-xl border bg-muted/30 p-3 space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-xs font-semibold text-foreground">
                Ketersediaan Kamar
              </span>
              <span className="text-xs font-bold text-primary">
                {availableRooms} {totalRooms > 0 ? `dari ${totalRooms} ` : ""}kamar kosong
              </span>
            </div>

            <div className="flex items-center justify-between gap-2">
              <span className="text-[11px] text-muted-foreground">
                Ubah ketersediaan instan:
              </span>
              <div className="flex items-center gap-1">
                <Button
                  size="icon"
                  variant="outline"
                  className="size-7"
                  disabled={availableRooms <= 0}
                  onClick={() => kost.id && onUpdateRooms(kost.id, -1)}
                  title="Kurangi kamar kosong"
                >
                  <Minus className="size-3" />
                </Button>
                <span className="font-mono text-xs w-6 text-center font-bold">
                  {availableRooms}
                </span>
                <Button
                  size="icon"
                  variant="outline"
                  className="size-7"
                  disabled={availableRooms >= totalRooms}
                  onClick={() => kost.id && onUpdateRooms(kost.id, 1)}
                  title="Tambah kamar kosong"
                >
                  <Plus className="size-3" />
                </Button>
              </div>
            </div>
          </div>

          {/* Owner Delegation Info for Admins/HR */}
          {canAssignOwner && (
            <div className="flex items-center justify-between rounded-lg border bg-muted/20 px-3 py-2 text-xs">
              <div className="flex flex-col min-w-0">
                <span className="text-[11px] text-muted-foreground">Pemilik Kost:</span>
                <span className="font-medium text-foreground truncate">
                  {kost.ownerId ? (kost.ownerName || "Telah Ditautkan") : "Belum Ditautkan"}
                </span>
              </div>
              <Button
                size="sm"
                variant={kost.ownerId ? "outline" : "default"}
                className="h-7 text-[11px] px-2.5 gap-1 shrink-0"
                onClick={() => onAssignOwner?.(kost)}
              >
                <UserCheck className="size-3" />
                <span>{kost.ownerId ? "Ubah Owner" : "Assign Owner"}</span>
              </Button>
            </div>
          )}
        </CardContent>
      </div>

      {/* Card Action Buttons */}
      <CardFooter className="p-4 pt-2 border-t bg-muted/10 flex items-center justify-between gap-2">
        <Button
          size="sm"
          variant="outline"
          onClick={() => kost.id && onToggleStatus(kost.id)}
          className="text-xs gap-1 h-8"
        >
          <Power className="size-3 text-muted-foreground" />
          {kost.status === "Published" ? "Jadikan Draft" : "Publikasikan"}
        </Button>

        <div className="flex items-center gap-1.5">
          <Button
            size="sm"
            variant="default"
            render={
              kost.id ? (
                <Link to="/manage/kosts/$kostId/edit" params={{ kostId: kost.id }} />
              ) : undefined
            }
            className="text-xs gap-1 h-8"
          >
            <Edit className="size-3" />
            Edit Info
          </Button>
        </div>
      </CardFooter>
    </Card>
  );
}

