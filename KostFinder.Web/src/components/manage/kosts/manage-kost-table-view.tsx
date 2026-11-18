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
import { Link } from "@tanstack/react-router";
import {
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
  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status: ManageListingStatus) => {
    if (status === "Public") {
      return <Badge variant="default">Publik</Badge>;
    }
    return <Badge variant="secondary">Privat</Badge>;
  };

  const formatKostType = (type?: KostType) => {
    if (type === "Male") return "Putra";
    if (type === "Female") return "Putri";
    if (type === "Mixed") return "Campur";
    return type ?? "-";
  };

  return (
    <Card className="p-0 gap-0 overflow-hidden">
      <Table>
        <TableHeader>
          <TableRow className="bg-muted/40 hover:bg-muted/40">
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Properti Kost
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Tipe &amp; Mitra
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Pemilik (Owner)
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Harga Sewa
            </TableHead>
            <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Status
            </TableHead>
            <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Aksi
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
                Tidak ada properti kost yang cocok dengan kriteria pencarian.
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
                    <img
                      src={getImageUrl(
                        kost.primaryThumbnailUrl ||
                          kost.primaryImage ||
                          kost.images?.[0]?.thumbnailPath ||
                          kost.images?.[0]?.imagePath
                      )}
                      alt={kost.name ?? "Kost"}
                      className="h-10 w-14 rounded-md object-cover border shrink-0 bg-muted"
                    />
                    <div className="flex flex-col min-w-0 max-w-xs">
                      <span className="font-semibold text-sm text-foreground truncate">
                        {kost.name}
                      </span>
                      <span className="flex items-center gap-1 text-xs text-muted-foreground truncate">
                        <MapPin className="size-3 shrink-0" />
                        {kost.address}
                      </span>
                      <span className="flex items-center gap-1 text-[11px] text-primary font-medium">
                        <Compass className="size-3 shrink-0" />
                        {kost.distanceToOfficeMeters ??
                          kost.distanceMeters ??
                          0}{" "}
                        m dari {kost.officeName || "kantor"}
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
                        <Sparkles /> Mitra FMLX
                      </Badge>
                    )}
                  </div>
                </TableCell>

                {/* Owner Delegation */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  <span className="text-xs font-medium text-foreground">
                    {kost.ownerId ? kost.ownerName : "Belum Ditautkan"}
                  </span>
                </TableCell>

                {/* Base Price */}
                <TableCell className="px-4 py-3 whitespace-nowrap">
                  <span className="text-sm font-semibold text-foreground">
                    {formatPrice(kost.basePriceMonthly ?? 0)}
                  </span>
                  <span className="text-xs text-muted-foreground"> / bln</span>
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
                      <span className="sr-only">Menu Aksi</span>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-48">
                      <DropdownMenuGroup>
                        <DropdownMenuLabel>Aksi Properti</DropdownMenuLabel>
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
                          <span>Kelola Ruangan</span>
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
                            onToggleStatus?.(
                              kost.id,
                              kost.status ?? "Private",
                            )
                          }
                          className="cursor-pointer"
                        >
                          <Power />
                          <span>Ubah Status</span>
                        </DropdownMenuItem>
                        {canAssignOwner && (
                          <DropdownMenuItem
                            onClick={() => onAssignOwner?.(kost)}
                            className="cursor-pointer"
                          >
                            <UserCheck />
                            <span>
                              {kost.ownerId
                                ? "Ganti Pemilik"
                                : "Tautkan Pemilik"}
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
                              <span>Hapus Kost</span>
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
