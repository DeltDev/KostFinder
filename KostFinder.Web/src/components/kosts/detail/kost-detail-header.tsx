import { useState } from "react";
import { Link } from "@tanstack/react-router";
import {
  ArrowLeft,
  Check,
  MapPin,
  Navigation,
  Share2,
  Sparkles,
  Star,
} from "lucide-react";
import type { KostDetailResponseDto } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  kostDetailMessages,
  kostDetailValueMessages,
} from "@/i18n/messages/kost-detail";
import { useIntl } from "react-intl";
import type { KostItem } from "../types";
import { formatDistance } from "../utils";

export interface KostDetailHeaderProps {
  kost: KostDetailResponseDto | KostItem;
  averageRating?: number;
  totalReviews?: number;
  distanceMeters?: number;
  officeName?: string;
  className?: string;
}

export function KostDetailHeader({
  kost,
  averageRating = 5,
  totalReviews = 0,
  distanceMeters,
  officeName,
  className,
}: KostDetailHeaderProps) {
  const intl = useIntl();
  const [isCopied, setIsCopied] = useState(false);

  const handleShare = () => {
    navigator.clipboard.writeText(window.location.href);
    setIsCopied(true);
    setTimeout(() => setIsCopied(false), 2000);
  };

  const typeLabel =
    kost.type === "Male"
      ? intl.formatMessage(kostDetailMessages.kostTypeMale)
      : kost.type === "Female"
        ? intl.formatMessage(kostDetailMessages.kostTypeFemale)
        : intl.formatMessage(kostDetailMessages.kostTypeMixed);

  const isRecommended = "isRecommended" in kost ? kost.isRecommended : false;

  const rooms = "rooms" in kost ? kost.rooms : undefined;

  const totalRooms =
    "totalRooms" in kost && typeof kost.totalRooms === "number"
      ? kost.totalRooms
      : (rooms?.length ?? 0);

  const availableRooms =
    "availableRooms" in kost && typeof kost.availableRooms === "number"
      ? kost.availableRooms
      : (rooms?.reduce((acc, r) => acc + (r.availableRooms ?? 0), 0) ?? 0);

  const nearestOffice =
    "officeDistances" in kost ? kost.officeDistances?.[0] : undefined;
  const distance =
    distanceMeters ??
    nearestOffice?.distanceMeters ??
    ("distanceMeters" in kost ? kost.distanceMeters : undefined);
  const officeDestination =
    officeName ?? nearestOffice?.officeName ?? "PT. Formulatrix Indonesia Salatiga";

  return (
    <div className={className ?? "space-y-4"}>
      {/* Top Breadcrumb & Action Bar */}
      <div className="flex items-center justify-between gap-4">
        <Button
          variant="ghost"
          size="sm"
          render={<Link to="/kosts" />}
          className="gap-2 text-muted-foreground hover:text-foreground cursor-pointer -ml-2"
        >
          <ArrowLeft className="size-4" />
          <span>{intl.formatMessage(kostDetailMessages.backToSearchMap)}</span>
        </Button>

        <div className="flex items-center gap-2">
          <Button
            variant="outline"
            size="sm"
            onClick={handleShare}
            className="gap-1.5 cursor-pointer text-xs"
          >
            {isCopied ? (
              <>
                <Check className="size-3.5 text-emerald-500" />
                <span>{intl.formatMessage(kostDetailMessages.linkCopied)}</span>
              </>
            ) : (
              <>
                <Share2 className="size-3.5" />
                <span>{intl.formatMessage(kostDetailMessages.share)}</span>
              </>
            )}
          </Button>
        </div>
      </div>

      {/* Kost Header Title & Badges */}
      <div className="space-y-2">
        <div className="flex flex-wrap items-center gap-2">
          <Badge variant="secondary" className="font-semibold text-xs">
            {intl.formatMessage(kostDetailValueMessages.typeBadge, {
              type: typeLabel,
            })}
          </Badge>
          {isRecommended && (
            <Badge className="bg-primary text-primary-foreground font-semibold text-xs gap-1">
              <Sparkles className="size-3" />{" "}
              {intl.formatMessage(kostDetailMessages.recommended)}
            </Badge>
          )}
          <Badge variant="outline" className="text-xs">
            {intl.formatMessage(kostDetailValueMessages.roomsAvailable, {
              available: availableRooms,
              total: totalRooms,
            })}
          </Badge>
        </div>

        <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
          {kost.name || intl.formatMessage(kostDetailMessages.unnamedKost)}
        </h1>

        <div className="flex flex-wrap items-center gap-x-4 gap-y-1.5 text-sm text-muted-foreground">
          <div className="flex items-center gap-1.5">
            <MapPin className="size-4 text-primary shrink-0" />
            <span>
              {kost.address ||
                intl.formatMessage(kostDetailMessages.defaultLocation)}
            </span>
          </div>

          <span>•</span>

          <div className="flex items-center gap-1 text-amber-500 font-bold">
            <Star className="size-4 fill-amber-500" />
            <span>{averageRating}</span>
            <span className="text-muted-foreground font-normal">
              (
              {intl.formatMessage(kostDetailValueMessages.reviewCount, {
                count: totalReviews,
              })}
              )
            </span>
          </div>

          {distance != null && (
            <>
              <span>•</span>
              <div className="flex items-center gap-1 text-primary font-medium">
                <Navigation className="size-4 shrink-0" />
                <span>
                  {intl.formatMessage(
                    kostDetailValueMessages.distanceToOffice,
                    {
                      distance: formatDistance(distance),
                      office: officeDestination,
                    },
                  )}
                </span>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
