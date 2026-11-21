import type { KostType } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { getImageUrl } from "@/lib/image";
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
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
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

export interface ManageKostTableViewProps {
  kosts: ManagedKost[];
  isLoading?: boolean;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onToggleStatus?: (id: string, currentStatus?: ManageListingStatus) => void;
  onDeleteKost?: (kost: ManagedKost) => void;
  canDeleteKost?: (kost: ManagedKost) => boolean;
}

export function ManageKostTableView({
  kosts,
  isLoading = false,
  canAssignOwner = false,
  onAssignOwner,
  onToggleStatus,
  onDeleteKost,
  canDeleteKost,
}: ManageKostTableViewProps) {
  const intl = useIntl();

  const getStatusBadge = (status: ManageListingStatus) => {
    if (status === "Public") {
      return (
        <Badge variant="default">
          {intl.formatMessage(manageKostMessages.statusPublic)}
        </Badge>
      );
    }
    return (
      <Badge variant="secondary">
        {intl.formatMessage(manageKostMessages.statusPrivate)}
      </Badge>
    );
  };

  const formatKostType = (type?: KostType) => {
    if (type === "Male")
      return intl.formatMessage(manageKostMessages.kostTypeMale);
    if (type === "Female")
      return intl.formatMessage(manageKostMessages.kostTypeFemale);
    if (type === "Mixed")
      return intl.formatMessage(manageKostMessages.kostTypeMixed);
    return type ?? "-";
  };

  return (
    <Card className="p-0 gap-0 overflow-hidden">
      <Table>
        <TableHeader>
          <TableRow className="bg-muted/40 hover:bg-muted/40">
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableProperty)}
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableTypeAndPartner)}
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableOwner)}
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableRentPrice)}
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableStatus)}
            </TableHead>
            <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              {intl.formatMessage(manageKostMessages.tableActions)}
            </TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {isLoading ? (
            Array.from({ length: 4 }).map((_, i) => (
              <TableRow key={i}>
                <TableCell colSpan={6} className="px-4 py-4">
                  <div className="flex items-center gap-3">
                    <div className="h-10 w-14 rounded-md bg-muted animate-pulse" />
                    <div className="space-y-1.5 flex-1">
                      <div className="h-4 w-40 bg-muted animate-pulse rounded" />
                      <div className="h-3 w-60 bg-muted animate-pulse rounded" />
                    </div>
                  </div>
                </TableCell>
              </TableRow>
            ))
          ) : kosts.length === 0 ? (
            <TableRow>
              <TableCell
                colSpan={6}
                className="p-8 text-center text-xs text-muted-foreground"
              >
                {intl.formatMessage(manageKostMessages.listTableEmpty)}
              </TableCell>
            </TableRow>
          ) : (
            kosts.map((kost) => (
              <TableRow
                key={kost.id}
                className="hover:bg-muted/30 transition-colors"
              >
                {/* Kost Info with Thumbnail */}
                <TableCell className="px-4 py-3">
                  <div className="flex items-center gap-3">
                    {(() => {
                      const rawImage =
                        kost.primaryThumbnailUrl ||
                        kost.primaryImage ||
                        kost.images?.[0];
                      const thumbUrl = rawImage ? getImageUrl(rawImage) : null;

                      return thumbUrl ? (
                        <img
                          src={thumbUrl}
                          alt={
                            kost.name ||
                            intl.formatMessage(manageKostMessages.cardFallbackName)
                          }
                          className="h-10 w-14 rounded-md object-cover border shrink-0 bg-muted"
                        />
                      ) : (
                        <div className="flex h-10 w-14 items-center justify-center rounded-md border shrink-0 bg-muted text-muted-foreground">
                          <Building2 className="size-5 opacity-40" />
                        </div>
                      );
                    })()}
                    <div className="flex flex-col min-w-0 max-w-xs">
                      <span className="font-semibold text-sm text-foreground truncate">
                        {kost.name}
                      </span>
                      <span className="flex items-center gap-1 text-xs text-muted-foreground min-w-0">
                        <MapPin className="size-3 shrink-0" />
                        <span className="truncate">{kost.address}</span>
                      </span>
                      <span className="flex items-center gap-1 text-[11px] text-primary font-medium">
                        <Compass className="size-3 shrink-0" />
                        {intl.formatMessage(
                          manageKostValueMessages.distanceFromOffice,
                          {
                            distance: formatDistance(
                              kost.distanceToOfficeMeters ??
                                kost.distanceMeters ??
                                0,
                            ),
                            officeName:
                              kost.officeName ||
                              intl.formatMessage(
                                manageKostMessages.officeFallback,
                              ),
                          },
                        )}
                      </span>
                    </div>
                  </div>
                </TableCell>

                {/* Type & Mitra */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  <div className="flex flex-col gap-1 items-start">
                    <Badge variant="secondary">
                      {formatKostType(kost.type)}
                    </Badge>
                    {kost.isOfficialPartner && (
                      <Badge variant="default">
                        <Sparkles />{" "}
                        {intl.formatMessage(manageKostMessages.partnerBadge)}
                      </Badge>
                    )}
                  </div>
                </TableCell>

                {/* Owner Delegation */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  <span className="text-xs font-medium text-foreground">
                    {kost.ownerId
                      ? kost.ownerName
                      : intl.formatMessage(manageKostMessages.notLinked)}
                  </span>
                </TableCell>

                {/* Base Price */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  <span className="text-sm font-semibold text-foreground">
                    {formatPrice(kost.basePriceMonthly ?? 0)}
                  </span>
                  <span className="text-xs text-muted-foreground">
                    {" "}
                    {intl.formatMessage(manageKostMessages.perMonth)}
                  </span>
                </TableCell>

                {/* Status Badge */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  {getStatusBadge(kost.status ?? "Private")}
                </TableCell>

                {/* Actions Menu */}
                <TableCell className="px-4 py-3 text-right whitespace-nowrap">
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
                          {intl.formatMessage(
                            manageKostMessages.propertyActions,
                          )}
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
                          <span>
                            {intl.formatMessage(manageKostMessages.manageRooms)}
                          </span>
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
                          <span>
                            {intl.formatMessage(manageKostMessages.editInfo)}
                          </span>
                        </DropdownMenuItem>
                        <DropdownMenuItem
                          render={
                            kost.id ? (
                              <Link
                                to="/kosts/$kostId"
                                params={{ kostId: kost.id }}
                              />
                            ) : undefined
                          }
                          className="cursor-pointer"
                        >
                          <ExternalLink />
                          <span>
                            {intl.formatMessage(
                              manageKostMessages.viewInCatalog,
                            )}
                          </span>
                        </DropdownMenuItem>
                        <DropdownMenuSeparator />
                        <DropdownMenuItem
                          onClick={() =>
                            kost.id &&
                            onToggleStatus?.(
                              kost.id,
                              kost.status ?? "Private",
                            )
                          }
                          className="cursor-pointer"
                        >
                          <Power />
                          <span>
                            {intl.formatMessage(
                              manageKostMessages.changeStatus,
                            )}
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
                            (canDeleteKost
                              ? canDeleteKost(kost)
                              : canAssignOwner),
                        ) && (
                          <>
                            <DropdownMenuSeparator />
                            <DropdownMenuItem
                              onClick={() => onDeleteKost?.(kost)}
                              className="cursor-pointer text-destructive focus:bg-destructive/10 focus:text-destructive"
                            >
                              <Trash2 />
                              <span>
                                {intl.formatMessage(
                                  manageKostMessages.deleteKost,
                                )}
                              </span>
                            </DropdownMenuItem>
                          </>
                        )}
                      </DropdownMenuGroup>
                    </DropdownMenuContent>
                  </DropdownMenu>
                </TableCell>
              </TableRow>
            ))
          )}
        </TableBody>
      </Table>
    </Card>
  );
}
