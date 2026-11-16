import type { KostSummaryDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Building2, Compass, MapPin } from "lucide-react";
import { formatDistance, formatPrice } from "./utils";

export interface KostExplorerItemCardProps {
  kost: KostSummaryDto;
  isSelected: boolean;
  distanceMeters: number;
  selectedOfficeName?: string | null;
  onSelect: (kost: KostSummaryDto) => void;
}

export function KostExplorerItemCard({
  kost,
  isSelected,
  distanceMeters,
  selectedOfficeName,
  onSelect,
}: KostExplorerItemCardProps) {
  return (
    <div
      onClick={() => onSelect(kost)}
      className="cursor-pointer group transition-all"
    >
      <div
        className={`p-3 rounded-2xl border transition-all ${
          isSelected
            ? "border-primary bg-primary/5 shadow-xs ring-1 ring-primary"
            : "border-border/60 bg-card hover:border-foreground/20 hover:bg-muted/20"
        }`}
      >
        <div className="flex gap-3.5">
          {/* Image Thumbnail */}
          <div className="relative size-24 sm:size-28 rounded-xl overflow-hidden shrink-0 bg-muted">
            {kost.primaryThumbnailUrl ? (
              <img
                src={kost.primaryThumbnailUrl}
                alt={kost.name ?? "Kost"}
                className="h-full w-full object-cover group-hover:scale-105 transition-transform duration-300"
                loading="lazy"
                onError={(e) => {
                  (e.currentTarget as HTMLElement).style.display = "none";
                }}
              />
            ) : null}
            <div
              className={`absolute inset-0 flex items-center justify-center bg-muted text-muted-foreground ${
                kost.primaryThumbnailUrl ? "-z-10" : ""
              }`}
            >
              <Building2 className="size-8 opacity-30" />
            </div>
            <div className="absolute top-1.5 left-1.5">
              <span className="bg-background/90 text-foreground border border-border/50 text-[10px] font-semibold px-1.5 py-0.5 rounded shadow-2xs backdrop-blur-md">
                {kost.type === "Male"
                  ? "Putra"
                  : kost.type === "Female"
                    ? "Putri"
                    : "Campur"}
              </span>
            </div>
          </div>

          {/* Content Details */}
          <div className="flex flex-col justify-between flex-1 min-w-0">
            <div className="space-y-1">
              <div className="flex items-start justify-between gap-1">
                <h3 className="font-semibold text-sm text-foreground truncate group-hover:text-primary transition-colors">
                  {kost.name}
                </h3>
              </div>

              <div className="flex items-center gap-1 text-xs text-muted-foreground">
                <Compass className="size-3 text-muted-foreground shrink-0" />
                <span className="truncate">
                  {selectedOfficeName
                    ? `${formatDistance(distanceMeters)} ke ${selectedOfficeName}`
                    : "-"}
                </span>
              </div>

              <p className="text-[11px] text-muted-foreground truncate">
                {kost.address}
              </p>
            </div>

            <div className="pt-2 flex items-end justify-between gap-2 border-t border-border/40 mt-2">
              <div>
                <span className="text-xs font-bold text-foreground">
                  {formatPrice(kost.basePriceMonthly ?? 0)}
                </span>
                <span className="text-[10px] text-muted-foreground ml-1">
                  / bln
                </span>
              </div>

              <div className="flex items-center gap-2">
                <span className="text-[11px] font-medium text-muted-foreground">
                  {(kost.availableRooms ?? 0) > 0
                    ? `${kost.availableRooms} kamar kosong`
                    : "Penuh"}
                </span>

                <Button
                  size="sm"
                  variant="outline"
                  className="h-7 text-xs px-2 gap-1 cursor-pointer"
                  onClick={(e) => {
                    e.stopPropagation();
                    onSelect(kost);
                  }}
                >
                  <MapPin className="size-3" />
                  <span>Peta</span>
                </Button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
