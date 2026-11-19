import { CheckCircle2, Maximize2, Navigation, Zap } from "lucide-react";
import type { KostDetailResponseDto } from "@/api/types.gen";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import type { KostItem } from "../types";
import { formatDistance } from "../utils";
import { cn } from "cn";

export interface KostDetailOverviewProps {
  kost: KostDetailResponseDto | KostItem;
  className?: string;
}

export function KostDetailOverview({ kost, className }: KostDetailOverviewProps) {
  const intl = useIntl();
  const rooms = "rooms" in kost ? kost.rooms : undefined;

  const totalRooms =
    "totalRooms" in kost && typeof kost.totalRooms === "number"
      ? kost.totalRooms
      : (rooms?.length ?? 0);

  const nearestOffice =
    "officeDistances" in kost ? kost.officeDistances?.[0] : undefined;
  const distance =
    nearestOffice?.distanceMeters ??
    ("distanceMeters" in kost ? kost.distanceMeters : undefined);
  const officeName = nearestOffice?.officeName ?? "Formulatrix";

  // Normalize facilities array from backend KostFacilityItemDto or string[]
  const facilities = (kost.facilities ?? [])
    .map((fac) => (typeof fac === "string" ? fac : fac.name ?? ""))
    .filter(Boolean);

  const electricityIncluded =
    "electricityIncluded" in kost
      ? kost.electricityIncluded
      : facilities.some((f) => f.toLowerCase().includes("listrik"));

  return (
    <div className={cn("space-y-10", className)}>
      {/* Overview Highlights */}
      <section className="space-y-4">
        <h2 className="text-xl font-bold tracking-tight text-foreground">
          {intl.formatMessage(kostDetailMessages.aboutTitle)}
        </h2>
        <p className="text-muted-foreground leading-relaxed whitespace-pre-line">
          {kost.description ||
            intl.formatMessage(kostDetailMessages.noDescription)}
        </p>

        <div className="grid grid-cols-2 sm:grid-cols-3 gap-4 pt-2">
          <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
            <div className="text-muted-foreground text-xs flex items-center gap-1.5">
              <Maximize2 className="size-3.5 text-primary" />
              <span>{intl.formatMessage(kostDetailMessages.capacity)}</span>
            </div>
            <div className="font-bold text-sm text-foreground">
              {intl.formatMessage(kostDetailValueMessages.totalRooms, {
                count: totalRooms,
              })}
            </div>
          </Card>

          {distance != null && (
            <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
              <div className="text-muted-foreground text-xs flex items-center gap-1.5">
                <Navigation className="size-3.5 text-primary" />
                <span>
                  {intl.formatMessage(kostDetailMessages.officeDistance)}
                </span>
              </div>
              <div className="font-bold text-sm text-foreground truncate" title={intl.formatMessage(kostDetailValueMessages.distanceToOffice, {
                distance: formatDistance(distance),
                office: officeName,
              })}>
                {formatDistance(distance)}
              </div>
            </Card>
          )}

          <Card className="p-4 shadow-none bg-muted/20 border-border/70 space-y-1">
            <div className="text-muted-foreground text-xs flex items-center gap-1.5">
              <Zap className="size-3.5 text-amber-500" />
              <span>{intl.formatMessage(kostDetailMessages.electricity)}</span>
            </div>
            <div className="font-bold text-sm text-foreground">
              {electricityIncluded
                ? intl.formatMessage(kostDetailMessages.electricityIncluded)
                : intl.formatMessage(kostDetailMessages.electricityToken)}
            </div>
          </Card>
        </div>
      </section>

      {facilities.length > 0 && (
        <>
          <Separator />

          {/* Fasilitas Kost Section */}
          <section className="space-y-4">
            <h2 className="text-xl font-bold tracking-tight text-foreground">
              {intl.formatMessage(kostDetailMessages.facilitiesTitle)}
            </h2>
            <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
              {facilities.map((fac, idx) => (
                <div
                  key={`${fac}-${idx}`}
                  className="flex items-center gap-2.5 p-3 rounded-xl border border-border/70 bg-card text-xs font-medium text-foreground"
                >
                  <CheckCircle2 className="size-4 text-emerald-500 shrink-0" />
                  <span>{fac}</span>
                </div>
              ))}
            </div>
          </section>
        </>
      )}
    </div>
  );
}
