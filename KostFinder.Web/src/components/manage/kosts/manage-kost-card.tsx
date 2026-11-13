import type { KostType } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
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
import { Link } from "@tanstack/react-router";
import {
  Compass,
  Edit2,
  ExternalLink,
  MapPin,
  MoreVertical,
  Power,
  Sparkles,
  UserCheck,
} from "lucide-react";
import type { ManagedKost, ManageListingStatus } from "./types";

export interface ManageKostCardProps {
  kost: ManagedKost;
  onToggleStatus: (id: string, currentStatus: ManageListingStatus) => void;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  className?: string;
}

export function ManageKostCard({
  kost,
  onToggleStatus,
  canAssignOwner,
  onAssignOwner,
  className,
}: ManageKostCardProps) {
  const imageUrl =
    kost.primaryThumbnailUrl ||
    kost.primaryImage ||
    "/images/placeholder.webp";
  const kostName = kost.name ?? "Properti Kost";
  const basePrice = kost.basePriceMonthly ?? 0;
  const distance = kost.distanceToOfficeMeters ?? kost.distanceMeters ?? 0;
  const officeName = kost.officeName || "kantor";

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status?: string) => {
    if (status === "Published") {
      return <Badge variant="default">Tayang</Badge>;
    }
    if (status === "Draft") {
      return <Badge variant="secondary">Draft</Badge>;
    }
    return <Badge variant="outline">Diarsipkan</Badge>;
  };

  const formatKostType = (type?: KostType) => {
    if (type === "Male") return "Putra";
    if (type === "Female") return "Putri";
    if (type === "Mixed") return "Campur";
    return type ?? "-";
  };

  return (
    <Card
      className={`overflow-hidden flex flex-col justify-between ${className ?? ""}`}
    >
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
              <Badge
                variant="secondary"
                className="backdrop-blur-md bg-background/80"
              >
                {formatKostType(kost.type)}
              </Badge>
              {kost.isOfficialPartner && (
                <Badge variant="default" className="gap-1 text-[10px]">
                  <Sparkles className="size-3" /> Mitra FMLX
                </Badge>
              )}
            </div>
            {getStatusBadge(kost.status)}
          </div>
        </div>

        <CardHeader className="p-4 pb-2">
          {kost.id ? (
            <Link
              to="/manage/kosts/$kostId/edit"
              params={{ kostId: kost.id }}
              className="font-bold text-base text-foreground hover:underline line-clamp-1"
            >
              {kostName}
            </Link>
          ) : (
            <h3 className="font-bold text-base text-foreground line-clamp-1">
              {kostName}
            </h3>
          )}
          <p className="flex items-center gap-1 text-xs text-muted-foreground line-clamp-1">
            <MapPin className="size-3 text-muted-foreground shrink-0" />
            {kost.address}
          </p>
          <span className="text-xs text-primary font-medium flex items-center gap-1 mt-0.5">
            <Compass className="size-3 shrink-0" />
            {distance} m dari {officeName}
          </span>
        </CardHeader>

        <CardContent className="p-4 pt-1 pb-3 space-y-2">
          {/* Key Value Details matching Table columns */}
          <div className="flex items-baseline justify-between border-b pb-2 text-xs">
            <span className="text-muted-foreground">Harga Sewa</span>
            <span className="font-semibold text-sm text-foreground">
              {formatPrice(basePrice)}{" "}
              <span className="text-xs text-muted-foreground font-normal">
                / bln
              </span>
            </span>
          </div>

          <div className="flex items-center justify-between border-b pb-2 text-xs">
            <span className="text-muted-foreground">Pemilik</span>
            <span className="font-medium text-foreground truncate max-w-[180px]">
              {kost.ownerId ? kost.ownerName : "Belum Ditautkan"}
            </span>
          </div>

          {/* Owner Delegation Action for Admins/HR */}
          {canAssignOwner && (
            <div className="flex items-center justify-between rounded-lg border bg-muted/20 px-3 py-2 text-xs mt-2">
              <div className="flex flex-col min-w-0">
                <span className="text-[11px] text-muted-foreground">
                  Delegasi:
                </span>
                <span className="font-medium text-foreground truncate">
                  {kost.ownerId
                    ? kost.ownerName || "Telah Ditautkan"
                    : "Belum Ditautkan"}
                </span>
              </div>
              <Button
                size="sm"
                variant={kost.ownerId ? "outline" : "default"}
                className="h-7 text-[11px] px-2.5 gap-1 shrink-0"
                onClick={() => onAssignOwner?.(kost)}
              >
                <UserCheck className="size-3" />
                <span>
                  {kost.ownerId ? "Ganti Pemilik" : "Tautkan Pemilik"}
                </span>
              </Button>
            </div>
          )}
        </CardContent>
      </div>

      {/* Card Action Buttons & More Menu */}
      <CardFooter className="p-4 pt-2 border-t bg-muted/10 flex items-center justify-between gap-2">
        <Button
          size="sm"
          variant="outline"
          onClick={() =>
            kost.id &&
            onToggleStatus(
              kost.id,
              (kost.status as ManageListingStatus) ?? "Draft",
            )
          }
          className="text-xs gap-1 h-8"
        >
          <Power className="size-3 text-muted-foreground" />
          <span>
            {kost.status === "Published" ? "Jadikan Draft" : "Publikasikan"}
          </span>
        </Button>

        <div className="flex items-center gap-1.5">
          <Button
            size="sm"
            variant="default"
            render={
              kost.id ? (
                <Link
                  to="/manage/kosts/$kostId/edit"
                  params={{ kostId: kost.id }}
                />
              ) : undefined
            }
            className="text-xs gap-1 h-8"
          >
            <Edit2 className="size-3" />
            <span>Ubah</span>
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
              <span className="sr-only">Menu Aksi</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Aksi Properti</DropdownMenuLabel>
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
                  <span>Ubah Informasi</span>
                </DropdownMenuItem>
                <DropdownMenuItem
                  render={<Link to="/" />}
                  className="cursor-pointer"
                >
                  <ExternalLink />
                  <span>Lihat di Katalog</span>
                </DropdownMenuItem>
                <DropdownMenuSeparator />
                <DropdownMenuItem
                  onClick={() =>
                    kost.id &&
                    onToggleStatus(
                      kost.id,
                      (kost.status as ManageListingStatus) ?? "Draft",
                    )
                  }
                  className="cursor-pointer"
                >
                  <Power />
                  <span>
                    {kost.status === "Published"
                      ? "Jadikan Draft"
                      : "Publikasikan"}
                  </span>
                </DropdownMenuItem>
                {canAssignOwner && (
                  <DropdownMenuItem
                    onClick={() => onAssignOwner?.(kost)}
                    className="cursor-pointer"
                  >
                    <UserCheck />
                    <span>
                      {kost.ownerId ? "Ganti Pemilik" : "Tautkan Pemilik"}
                    </span>
                  </DropdownMenuItem>
                )}
              </DropdownMenuGroup>
            </DropdownMenuContent>
          </DropdownMenu>
        </div>
      </CardFooter>
    </Card>
  );
}
