import type { KostSummaryDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import { getImageUrl } from "@/lib/image";
import { cn } from "cn";
import { Building2, Compass, Sparkles } from "lucide-react";
import { formatDistance } from "./utils";
import { useIntl } from "react-intl";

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
  const intl = useIntl();
  const isAvailable = (kost.availableRooms ?? 0) > 0;
  const typeLabel =
    kost.type === "Male"
      ? intl.formatMessage(publicKostMessages.typeMale)
      : kost.type === "Female"
        ? intl.formatMessage(publicKostMessages.typeFemale)
        : intl.formatMessage(publicKostMessages.typeMixed);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  return (
    <Card
      size="sm"
      onClick={() => onSelect(kost)}
      className={cn(
        "cursor-pointer transition-all group hover:border-foreground/25 hover:bg-muted/15 select-none",
        isSelected
          ? "border-primary bg-primary/[0.04] ring-1 ring-primary shadow-xs"
          : "border-border/70 bg-card",
      )}
    >
      <CardContent className="flex gap-3">
        {/* Image Thumbnail */}
        <div className="relative size-24 rounded-xl overflow-hidden shrink-0 bg-muted border border-border/60">
          {kost.primaryThumbnailUrl ? (
            <img
              src={getImageUrl(kost.primaryThumbnailUrl)}
              alt={
                kost.name ??
                intl.formatMessage(publicKostMessages.commonKostImageAlt)
              }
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
            <Badge variant="secondary">{typeLabel}</Badge>
          </div>
        </div>

        {/* Content Details */}
        <div className="flex flex-col justify-between flex-1 min-w-0">
          <div className="flex flex-col gap-1">
            <div className="flex items-center gap-1.5 min-w-0">
              <h3 className="font-heading font-semibold text-sm text-foreground truncate group-hover:text-primary transition-colors">
                {kost.name}
              </h3>
              {kost.isRecommended && (
                <Badge className="shrink-0 gap-0.5 px-1.5 text-[10px]">
                  <Sparkles className="size-2.5" />
                  <span>HR</span>
                </Badge>
              )}
            </div>

            <div className="flex items-center gap-1.5 text-xs text-muted-foreground">
              <Compass className="size-3.5 text-primary shrink-0" />
              <span className="truncate">
                {selectedOfficeName
                  ? intl.formatMessage(
                      publicKostValueMessages.mapDistanceToOffice,
                      {
                        distance: formatDistance(distanceMeters),
                        officeName: selectedOfficeName,
                      }
                    )
                  : "-"}
              </span>
            </div>

            <p className="text-[11px] text-muted-foreground truncate">
              {kost.address}
            </p>
          </div>

          <div className="pt-2 flex items-center justify-between gap-2 border-t border-border/50 mt-1.5">
            <div>
              <span className="text-xs font-bold text-foreground">
                {formatPrice(kost.basePriceMonthly ?? 0)}
              </span>
              <span className="text-[10px] text-muted-foreground ml-1">
                {intl.formatMessage(publicKostMessages.commonPerMonthShort)}
              </span>
            </div>

            {isAvailable ? (
              <Badge variant="outline">
                {intl.formatMessage(
                  publicKostValueMessages.commonRoomsAvailable,
                  { count: kost.availableRooms }
                )}
              </Badge>
            ) : (
              <Badge variant="destructive">
                {intl.formatMessage(publicKostMessages.commonFull)}
              </Badge>
            )}
          </div>
        </div>
      </CardContent>
    </Card>
  );
}
