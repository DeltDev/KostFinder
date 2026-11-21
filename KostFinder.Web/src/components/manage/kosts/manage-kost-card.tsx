import type { KostType } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { getImageUrl } from "@/lib/image";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { formatDistance, formatPrice } from "@/lib/format";
import { Link } from "@tanstack/react-router";
import {
  Building2,
  Compass,
  DoorOpen,
  Edit2,
  ExternalLink,
  MapPin,
  MoreVertical,
  Power,
  Sparkles,
  Trash2,
  UserCheck,
} from "lucide-react";
import { useIntl } from "react-intl";
import type { ManagedKost, ManageListingStatus } from "./types";

export interface ManageKostCardProps {
  kost: ManagedKost;
  onToggleStatus: (id: string, currentStatus?: ManageListingStatus) => void;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onDeleteKost?: (kost: ManagedKost) => void;
  canDeleteKost?: (kost: ManagedKost) => boolean;
  className?: string;
}

export function ManageKostCard({
  kost,
  onToggleStatus,
  canAssignOwner,
  onAssignOwner,
  onDeleteKost,
  canDeleteKost,
  className,
}: ManageKostCardProps) {
  const intl = useIntl();
  const rawImage =
    kost.primaryThumbnailUrl ||
    kost.primaryImage ||
    kost.images?.[0];
  const imageUrl = rawImage ? getImageUrl(rawImage) : null;
  const kostName =
    kost.name || intl.formatMessage(manageKostMessages.cardFallbackName);
  const address = kost.address || "-";
  const basePrice = kost.basePriceMonthly ?? 0;
  const distance = kost.distanceToOfficeMeters ?? kost.distanceMeters ?? 0;
  const officeName =
    kost.officeName || intl.formatMessage(manageKostMessages.officeFallback);
  const status = kost.status ?? "Draft";

  const formatKostType = (type?: KostType) => {
    if (type === "Male") return intl.formatMessage(manageKostMessages.kostTypeMale);
    if (type === "Female")
      return intl.formatMessage(manageKostMessages.kostTypeFemale);
    if (type === "Mixed")
      return intl.formatMessage(manageKostMessages.kostTypeMixed);
    return type ?? "-";
  };

  const hasCoordinates =
    typeof kost.latitude === "number" &&
    typeof kost.longitude === "number" &&
    !(kost.latitude === 0 && kost.longitude === 0);
  const mapsQuery = hasCoordinates
    ? `${kost.latitude},${kost.longitude}`
    : encodeURIComponent(`${kost.name || ""} ${kost.address || ""}`.trim());
  const mapsHref =
    hasCoordinates || !kost.gmapsUrl
      ? `https://www.google.com/maps/search/?api=1&query=${mapsQuery}`
      : kost.gmapsUrl;

  return (
    <Card
      className={`pt-0 overflow-hidden justify-between flex flex-col ${className ?? ""}`}
    >
      <div className="flex flex-col flex-1">
        {/* Top Image Preview with Badges */}
        <div className="relative aspect-[16/9] w-full bg-muted overflow-hidden shrink-0">
          {imageUrl ? (
            <img
              src={imageUrl}
              alt={kostName}
              className="h-full w-full object-cover"
            />
          ) : (
            <div className="flex h-full w-full items-center justify-center text-muted-foreground">
              <Building2 className="size-8 opacity-40" />
            </div>
          )}
          <div className="absolute top-2.5 left-2.5 right-2.5 flex items-center justify-between gap-1.5">
            <div>
              {kost.isOfficialPartner && (
                <Badge variant="default" className="gap-1 text-[10px]">
                  <Sparkles className="size-3" />{" "}
                  {intl.formatMessage(manageKostMessages.partnerBadge)}
                </Badge>
              )}
            </div>
            <Badge
              variant="secondary"
              className="backdrop-blur-md bg-background/80"
            >
              {formatKostType(kost.type)}
            </Badge>
          </div>
        </div>

        <CardHeader className="pt-4 px-4 pb-2">
          <CardTitle className="pt-0.5">
            <span className="line-clamp-1">{kostName}</span>
          </CardTitle>

          <CardDescription className="flex items-center gap-1.5 pt-1">
            <MapPin className="size-3.5 shrink-0 text-foreground/70" />
            <span className="line-clamp-2">{address}</span>
          </CardDescription>

          <div className="flex items-center gap-1.5 pt-1 text-xs text-primary font-medium">
            <Compass className="size-3.5 shrink-0" />
            <span className="line-clamp-2">
              {intl.formatMessage(manageKostValueMessages.distanceFromOffice, {
                distance: formatDistance(distance),
                officeName,
              })}
            </span>
          </div>
        </CardHeader>

        <CardContent className="px-4 py-3 text-xs flex-1 flex flex-col justify-end">
          <div className="flex flex-col gap-1.5 border-t pt-3 text-muted-foreground">
            <div className="flex items-center justify-between gap-2">
              <span>{intl.formatMessage(manageKostMessages.cardRentPrice)}</span>
              <span className="font-semibold text-foreground">
                {formatPrice(basePrice)}{" "}
                <span className="font-normal text-muted-foreground text-[11px]">
                  {intl.formatMessage(manageKostMessages.perMonth)}
                </span>
              </span>
            </div>

            <div className="flex items-center justify-between gap-2">
              <span>{intl.formatMessage(manageKostMessages.cardOwner)}</span>
              <span className="font-medium text-foreground truncate max-w-[180px]">
                {kost.ownerId
                  ? kost.ownerName
                  : intl.formatMessage(manageKostMessages.notLinked)}
              </span>
            </div>

            <div className="flex items-center justify-between gap-2">
              <span>{intl.formatMessage(manageKostMessages.cardStatus)}</span>
              <span className="font-medium text-foreground">
                {status === "Public"
                  ? intl.formatMessage(manageKostMessages.statusPublic)
                  : intl.formatMessage(manageKostMessages.statusPrivate)}
              </span>
            </div>
          </div>
        </CardContent>
      </div>

      <CardFooter className="justify-between border-t p-4 pt-3 bg-muted/10">
        <Button
          variant="outline"
          size="sm"
          render={
            <a
              href={mapsHref}
              target="_blank"
              rel="noreferrer"
            />
          }
        >
          <ExternalLink data-icon="inline-start" />
          <span>Maps</span>
        </Button>

        <DropdownMenu>
          <DropdownMenuTrigger
            render={
              <Button
                variant="ghost"
                size="icon"
                className="size-8"
              />
            }
          >
            <MoreVertical />
            <span className="sr-only">
              {intl.formatMessage(manageKostMessages.actionMenu)}
            </span>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end" className="w-48">
            <DropdownMenuGroup>
              <DropdownMenuLabel>
                {intl.formatMessage(manageKostMessages.propertyActions)}
              </DropdownMenuLabel>
              <DropdownMenuItem
                render={
                  kost.id ? (
                    <Link
                      to="/manage/kosts/$kostId/rooms"
                      params={{ kostId: kost.id }}
                    />
                  ) : undefined
                }
                className="cursor-pointer"
              >
                <DoorOpen />
                <span>{intl.formatMessage(manageKostMessages.manageRooms)}</span>
              </DropdownMenuItem>
              <DropdownMenuItem
                render={
                  kost.id ? (
                    <Link
                      to="/manage/kosts/$kostId/edit"
                      params={{ kostId: kost.id }}
                    />
                  ) : undefined
                }
                className="cursor-pointer"
              >
                <Edit2 />
                <span>{intl.formatMessage(manageKostMessages.editInfo)}</span>
              </DropdownMenuItem>
              <DropdownMenuItem
                render={<Link to="/" />}
                className="cursor-pointer"
              >
                <ExternalLink />
                <span>
                  {intl.formatMessage(manageKostMessages.viewInCatalog)}
                </span>
              </DropdownMenuItem>
              <DropdownMenuSeparator />
              <DropdownMenuItem
                onClick={() =>
                  kost.id &&
                  onToggleStatus(kost.id, kost.status ?? "Private")
                }
                className="cursor-pointer"
              >
                <Power />
                <span>
                  {intl.formatMessage(manageKostMessages.changeStatus)}
                </span>
              </DropdownMenuItem>
              {canAssignOwner && (
                <DropdownMenuItem
                  onClick={() => onAssignOwner?.(kost)}
                  className="cursor-pointer"
                >
                  <UserCheck />
                  <span>
                    {intl.formatMessage(
                      kost.ownerId
                        ? manageKostMessages.changeOwner
                        : manageKostMessages.linkOwner,
                    )}
                  </span>
                </DropdownMenuItem>
              )}
              {Boolean(
                onDeleteKost &&
                  (canDeleteKost ? canDeleteKost(kost) : canAssignOwner),
              ) && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => onDeleteKost?.(kost)}
                    className="cursor-pointer text-destructive focus:bg-destructive/10 focus:text-destructive"
                  >
                    <Trash2 />
                    <span>
                      {intl.formatMessage(manageKostMessages.deleteKost)}
                    </span>
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuGroup>
          </DropdownMenuContent>
        </DropdownMenu>
      </CardFooter>
    </Card>
  );
}
