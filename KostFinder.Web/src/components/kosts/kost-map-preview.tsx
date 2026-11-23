import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { kostDetailMessages } from "@/i18n/messages/kost-detail";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import { getImageUrl } from "@/lib/image";
import {
  Building2,
  Compass,
  ExternalLink,
  MapPin,
  MessageCircle,
  Sparkles,
  X,
} from "lucide-react";
import { OFFICE_COORDINATES } from "./mock-kosts";
import type { KostItem } from "./types";
import { useIntl } from "react-intl";

export interface KostMapPreviewProps {
  kosts: KostItem[];
  selectedKost: KostItem | null;
  onSelectKost: (kost: KostItem | null) => void;
  className?: string;
  mapHeightClassName?: string;
}

export function KostMapPreview({
  kosts,
  selectedKost,
  onSelectKost,
  className,
  mapHeightClassName,
}: KostMapPreviewProps) {
  const intl = useIntl();

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  return (
    <div
      className={`relative flex flex-col rounded-xl border bg-card overflow-hidden shadow-xs ${
        className ?? ""
      }`}
    >
      {/* Map Control Bar */}
      <div className="flex items-center justify-between border-b bg-muted/40 px-4 py-2.5 text-xs">
        <div className="flex items-center gap-2">
          <MapPin className="size-3.5 text-muted-foreground" />
          <span className="font-semibold text-foreground">
            {intl.formatMessage(publicKostMessages.mapPreviewTitle)}
          </span>
          <Badge variant="outline" className="text-[10px] py-0 px-1.5">
            Salatiga
          </Badge>
        </div>

        <div className="flex items-center gap-2">
          <a
            href={`https://www.google.com/maps/search/?api=1&query=${OFFICE_COORDINATES.latitude},${OFFICE_COORDINATES.longitude}`}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex items-center gap-1 text-muted-foreground hover:text-foreground font-medium transition-colors"
          >
            <span>{intl.formatMessage(publicKostMessages.mapPreviewOpenGoogleMaps)}</span>
            <ExternalLink className="size-3" />
          </a>
        </div>
      </div>

      {/* Visual Map Canvas / OpenStreetMap Mock Representation */}
      <div
        className={`relative ${
          mapHeightClassName ?? "h-[420px]"
        } w-full overflow-hidden bg-slate-900 select-none`}
      >
        {/* Subtle Map Grid lines */}
        <div
          className="absolute inset-0 opacity-20"
          style={{
            backgroundImage:
              "radial-gradient(#ffffff 1px, transparent 1px), linear-gradient(to right, #ffffff10 1px, transparent 1px), linear-gradient(to bottom, #ffffff10 1px, transparent 1px)",
            backgroundSize: "20px 20px, 60px 60px, 60px 60px",
          }}
        />

        {/* Major Road Stylized Lines */}
        <svg className="absolute inset-0 h-full w-full pointer-events-none stroke-slate-700/60 stroke-[4] fill-none">
          {/* Main Road: Jl. Soekarno-Hatta */}
          <path d="M 0 260 Q 250 240 500 200 T 1000 120" />
          <path d="M 450 0 L 490 420" />
          <path d="M 200 420 Q 300 300 480 205" />
        </svg>

        {/* Center: Office Marker (Formulatrix Indonesia) */}
        <div className="absolute top-[48%] left-[50%] -translate-x-1/2 -translate-y-1/2 z-20 flex flex-col items-center">
          <div className="relative flex items-center justify-center">
            <span className="absolute size-10 rounded-full bg-primary/30 animate-ping opacity-75" />
            <div className="flex size-11 items-center justify-center rounded-2xl bg-primary text-primary-foreground shadow-lg ring-4 ring-background">
              <Building2 className="size-6" />
            </div>
          </div>
          <div className="mt-1.5 flex flex-col items-center rounded-md bg-background/95 px-2.5 py-1 text-center shadow-md backdrop-blur-md border border-primary/20">
            <span className="text-xs font-bold text-primary leading-tight">
              PT Formulatrix Indonesia
            </span>
            <span className="text-[10px] text-muted-foreground">
              {intl.formatMessage(publicKostMessages.mapPreviewOfficeAddress)}
            </span>
          </div>
        </div>

        {/* Kost Markers Pinning */}
        {kosts.map((kost) => {
          // Calculate stylized offsets around the center office
          // Offset based on pseudo coordinate distance
          const dx = (kost.longitude - OFFICE_COORDINATES.longitude) * 22000;
          const dy = (OFFICE_COORDINATES.latitude - kost.latitude) * 22000;

          // Clamp into visible container percentages
          const leftPercent = Math.max(12, Math.min(88, 50 + dx));
          const topPercent = Math.max(15, Math.min(85, 48 + dy));

          const isSelected = selectedKost?.id === kost.id;

          return (
            <div
              key={kost.id}
              style={{
                left: `${leftPercent}%`,
                top: `${topPercent}%`,
              }}
              onClick={() => onSelectKost(kost)}
              className="absolute -translate-x-1/2 -translate-y-1/2 z-10 cursor-pointer group transition-transform duration-200 hover:scale-110"
            >
              <div
                className={`flex items-center gap-1 rounded-full px-2.5 py-1 text-xs font-bold transition-all shadow-md ${
                  isSelected
                    ? "bg-foreground text-background ring-2 ring-primary scale-110 z-30"
                    : "bg-background/95 text-foreground border border-border/80 hover:bg-foreground hover:text-background hover:scale-105"
                }`}
              >
                <MapPin className="size-3 shrink-0" />
                <span className="hidden sm:inline">
                  {formatPrice(kost.basePriceMonthly)}
                </span>
                <span className="sm:hidden">
                  {intl.formatMessage(
                    publicKostValueMessages.mapPreviewAvailableRoomsShort,
                    { count: kost.availableRooms }
                  )}
                </span>
              </div>
            </div>
          );
        })}

        {/* Floating Selected Kost Preview Card (Bottom Left) */}
        {selectedKost && (
          <div className="absolute bottom-4 left-4 right-4 sm:right-auto sm:max-w-sm z-30 animate-in fade-in-50 slide-in-from-bottom-2 duration-200">
            <div className="relative flex flex-col gap-2 rounded-xl border bg-background/95 p-3.5 shadow-xl backdrop-blur-md">
              <button
                onClick={() => onSelectKost(null)}
                className="absolute right-2.5 top-2.5 rounded-full p-1 text-muted-foreground hover:bg-muted hover:text-foreground"
                aria-label={intl.formatMessage(publicKostMessages.mapPreviewClose)}
              >
                <X className="size-4" />
              </button>

              <div className="flex gap-3 items-center">
                <img
                  src={getImageUrl(selectedKost.primaryImage)}
                  alt={selectedKost.name}
                  className="size-16 rounded-lg object-cover shrink-0"
                />
                <div className="flex flex-col min-w-0 pr-4">
                  <div className="flex items-center gap-1.5">
                    <span className="text-xs font-bold text-foreground truncate">
                      {selectedKost.name}
                    </span>
                    <Badge variant="outline" className="text-[10px] py-0 px-1">
                      {selectedKost.type}
                    </Badge>
                    {selectedKost.isRecommended && (
                      <Badge className="gap-0.5 px-1.5 py-0 text-[10px]">
                        <Sparkles className="size-2.5" />
                        <span>
                          {intl.formatMessage(kostDetailMessages.recommended)}
                        </span>
                      </Badge>
                    )}
                  </div>
                  <span className="text-[11px] text-muted-foreground flex items-center gap-1 truncate">
                    <Compass className="size-3 text-primary shrink-0" />
                    {intl.formatMessage(
                      publicKostValueMessages.mapPreviewDistanceToOffice,
                      { distance: selectedKost.distanceMeters }
                    )}
                  </span>
                  <span className="text-xs font-bold text-primary mt-0.5">
                    {formatPrice(selectedKost.basePriceMonthly)}{" "}
                    {intl.formatMessage(publicKostMessages.commonPerMonthShort)}
                  </span>
                </div>
              </div>

              <div className="flex items-center justify-between border-t pt-2 gap-2">
                <span className="text-[11px] text-muted-foreground">
                  {selectedKost.availableRooms > 0
                    ? intl.formatMessage(
                        publicKostValueMessages.commonRoomsAvailable,
                        { count: selectedKost.availableRooms }
                      )
                    : intl.formatMessage(publicKostMessages.commonFull)}
                </span>
                <Button
                  size="sm"
                  className="h-7 text-xs gap-1.5"
                  onClick={() => {
                    const msg = encodeURIComponent(
                      intl.formatMessage(
                        publicKostValueMessages.mapPreviewWhatsAppMessage,
                        { kostName: selectedKost.name }
                      )
                    );
                    window.open(
                      `https://wa.me/${selectedKost.contactWhatsApp}?text=${msg}`,
                      "_blank"
                    );
                  }}
                >
                  <MessageCircle className="size-3" />
                  {intl.formatMessage(publicKostMessages.mapPreviewChatOwner)}
                </Button>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Map Legend */}
      <div className="flex flex-wrap items-center justify-between gap-2 bg-muted/20 px-4 py-2 border-t text-[11px] text-muted-foreground">
        <div className="flex items-center gap-3">
          <span className="flex items-center gap-1.5">
            <span className="size-2 rounded-full bg-primary" />{" "}
            {intl.formatMessage(publicKostMessages.mapPreviewLegendOffice)}
          </span>
          <span className="flex items-center gap-1.5">
            <span className="size-2 rounded-full bg-foreground" />{" "}
            {intl.formatMessage(publicKostMessages.mapPreviewLegendKost)}
          </span>
        </div>
        <span>
          {intl.formatMessage(publicKostMessages.mapPreviewLegendHint)}
        </span>
      </div>
    </div>
  );
}
