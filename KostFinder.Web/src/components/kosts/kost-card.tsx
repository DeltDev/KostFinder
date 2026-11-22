import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { kostDetailMessages } from "@/i18n/messages/kost-detail";
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import { getImageUrl } from "@/lib/image";
import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
} from "@/components/ui/card";
import {
  Bath,
  Car,
  Clock,
  Compass,
  MapPin,
  MessageCircle,
  Sparkles,
  Wifi,
  Wind,
} from "lucide-react";
import type { KostItem } from "./types";
import { useIntl } from "react-intl";

export interface KostCardProps {
  kost: KostItem;
  onSelect?: (kost: KostItem) => void;
  onOpenGallery?: (kost: KostItem) => void;
  className?: string;
}

export function KostCard({
  kost,
  onSelect,
  onOpenGallery,
  className,
}: KostCardProps) {
  const intl = useIntl();

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const formatDistance = (meters: number) => {
    if (meters < 1000) {
      return intl.formatMessage(publicKostValueMessages.cardDistanceMeters, {
        distance: meters,
      });
    }
    return intl.formatMessage(
      publicKostValueMessages.cardDistanceKilometers,
      {
        distance: intl.formatNumber(meters / 1000, {
          minimumFractionDigits: 1,
          maximumFractionDigits: 1,
        }),
      }
    );
  };

  const getKostTypeBadge = (type: KostItem["type"]) => {
    switch (type) {
      case "Male":
        return (
          <Badge
            variant="outline"
            className="border-sky-500/30 bg-sky-500/10 text-sky-700 dark:text-sky-300 font-medium"
          >
            {intl.formatMessage(publicKostMessages.typeMale)}
          </Badge>
        );
      case "Female":
        return (
          <Badge
            variant="outline"
            className="border-rose-500/30 bg-rose-500/10 text-rose-700 dark:text-rose-300 font-medium"
          >
            {intl.formatMessage(publicKostMessages.typeFemale)}
          </Badge>
        );
      case "Mixed":
      default:
        return (
          <Badge
            variant="outline"
            className="border-purple-500/30 bg-purple-500/10 text-purple-700 dark:text-purple-300 font-medium"
          >
            {intl.formatMessage(publicKostMessages.typeMixed)}
          </Badge>
        );
    }
  };

  const handleWhatsAppClick = (e: React.MouseEvent) => {
    e.stopPropagation();
    const message = encodeURIComponent(
      intl.formatMessage(publicKostValueMessages.cardWhatsAppMessage, {
        kostName: kost.name,
      })
    );
    window.open(
      `https://wa.me/${kost.contactWhatsApp}?text=${message}`,
      "_blank",
      "noopener,noreferrer"
    );
  };

  const getFacilityIcon = (facility: string) => {
    if (facility.includes("Kamar Mandi")) return <Bath className="size-3.5" />;
    if (facility.includes("AC")) return <Wind className="size-3.5" />;
    if (facility.includes("Wi-Fi")) return <Wifi className="size-3.5" />;
    if (facility.includes("Parkir Mobil")) return <Car className="size-3.5" />;
    if (facility.includes("24 Jam")) return <Clock className="size-3.5" />;
    return <Sparkles className="size-3.5" />;
  };

  return (
    <Card
      onClick={() => onSelect?.(kost)}
      className={`group flex flex-col overflow-hidden transition-all duration-200 hover:shadow-md hover:border-primary/40 ${className ?? ""}`}
    >
      {/* Image & Badges Container */}
      <button
        type="button"
        onClick={(event) => {
          event.stopPropagation();
          if (onOpenGallery) onOpenGallery(kost);
          else onSelect?.(kost);
        }}
        aria-label={intl.formatMessage(
          publicKostValueMessages.listOpenGallery,
          { name: kost.name },
        )}
        className="relative block aspect-[16/10] w-full cursor-zoom-in overflow-hidden bg-muted outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
      >
        <img
          src={getImageUrl(kost.primaryImage)}
          alt={kost.name}
          className="h-full w-full object-cover transition-transform duration-300 group-hover:scale-105"
          loading="lazy"
        />

        {/* Top Floating Badges */}
        <span className="absolute top-2.5 left-2.5 right-2.5 flex items-center justify-between gap-1.5">
          <span className="flex items-center gap-1.5 backdrop-blur-md rounded-md bg-background/80 p-0.5">
            {getKostTypeBadge(kost.type)}
            {kost.isRecommended && (
              <Badge className="shrink-0 gap-0.5 px-1.5 text-[10px]">
                <Sparkles className="size-2.5" />
                <span>{intl.formatMessage(kostDetailMessages.recommended)}</span>
              </Badge>
            )}
          </span>

          <Badge
            variant={kost.availableRooms > 0 ? "default" : "destructive"}
            className="shadow-sm backdrop-blur-md"
          >
            {kost.availableRooms > 0
              ? intl.formatMessage(
                  publicKostValueMessages.cardRoomsAvailable,
                  {
                    count: kost.availableRooms,
                  }
                )
              : intl.formatMessage(publicKostMessages.commonRoomsFull)}
          </Badge>
        </span>

        {/* Distance Badge on Image Bottom */}
        <span className="absolute bottom-2.5 left-2.5 flex items-center gap-1 rounded-full bg-background/90 px-2.5 py-1 text-xs font-semibold text-foreground shadow-sm backdrop-blur-md">
          <Compass className="size-3.5 text-primary" />
          <span>{formatDistance(kost.distanceMeters)}</span>
        </span>
      </button>

      {/* Header Info */}
      <CardHeader className="p-4 pb-2">
        <div className="flex items-start justify-between gap-2">
          <h3 className="line-clamp-1 font-semibold text-base group-hover:text-primary transition-colors">
            {kost.name}
          </h3>
        </div>
        <p className="flex items-center gap-1 text-xs text-muted-foreground line-clamp-1">
          <MapPin className="size-3.5 shrink-0 text-muted-foreground/80" />
          <span>
            {kost.address} • {kost.area}
          </span>
        </p>
      </CardHeader>

      {/* Content: Facilities & Inclusions */}
      <CardContent className="flex-1 p-4 pt-1 pb-3 flex flex-col justify-between gap-3">
        {/* Facilities Preview */}
        <div className="flex flex-wrap gap-1.5">
          {kost.facilities.slice(0, 4).map((f) => (
            <span
              key={f}
              className="inline-flex items-center gap-1 rounded-md bg-muted px-2 py-0.5 text-xs text-muted-foreground font-medium"
            >
              {getFacilityIcon(f)}
              {f}
            </span>
          ))}
          {kost.facilities.length > 4 && (
            <span className="inline-flex items-center rounded-md bg-muted px-1.5 py-0.5 text-xs text-muted-foreground">
              {intl.formatMessage(publicKostValueMessages.commonMoreItems, {
                count: kost.facilities.length - 4,
              })}
            </span>
          )}
        </div>

        {/* Inclusions (Listrik & Air) */}
        <div className="flex items-center gap-3 text-xs text-muted-foreground border-t pt-2.5">
          <span className="flex items-center gap-1">
            <span
              className={`size-1.5 rounded-full ${
                kost.electricityIncluded ? "bg-emerald-500" : "bg-amber-500"
              }`}
            />
            {kost.electricityIncluded
              ? intl.formatMessage(publicKostMessages.cardElectricityIncluded)
              : intl.formatMessage(publicKostMessages.cardElectricityToken)}
          </span>
          <span className="flex items-center gap-1">
            <span
              className={`size-1.5 rounded-full ${
                kost.waterIncluded ? "bg-emerald-500" : "bg-muted-foreground"
              }`}
            />
            {kost.waterIncluded
              ? intl.formatMessage(publicKostMessages.cardWaterIncluded)
              : intl.formatMessage(publicKostMessages.cardWaterPaid)}
          </span>
        </div>
      </CardContent>

      {/* Footer: Price & CTA */}
      <CardFooter className="p-4 pt-0 flex items-center justify-between border-t border-border/50 mt-1 bg-muted/10">
        <div className="flex flex-col">
          <span className="text-xs text-muted-foreground">
            {intl.formatMessage(publicKostMessages.commonStartingFrom)}
          </span>
          <div className="flex items-baseline gap-1">
            <span className="text-base font-bold text-foreground">
              {formatPrice(kost.basePriceMonthly)}
            </span>
            <span className="text-xs text-muted-foreground">
              {intl.formatMessage(publicKostMessages.commonPerMonthShort)}
            </span>
          </div>
        </div>

        <Button
          size="sm"
          variant="outline"
          onClick={handleWhatsAppClick}
          className="border-emerald-600/30 text-emerald-700 hover:bg-emerald-50 hover:text-emerald-800 dark:border-emerald-500/40 dark:text-emerald-400 dark:hover:bg-emerald-950/40"
        >
          <MessageCircle className="size-3.5" data-icon="inline-start" />
          WhatsApp
        </Button>
      </CardFooter>
    </Card>
  );
}
