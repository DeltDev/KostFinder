import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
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
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import {
  Pagination,
  PaginationContent,
  PaginationItem,
  PaginationLink,
  PaginationNext,
  PaginationPrevious,
} from "@/components/ui/pagination";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  Compass,
  Filter,
  MapPin,
  MoreVertical,
  Phone,
  Search,
  Sparkles,
  X,
  XCircle,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import type { HrKostListing } from "./types";

export interface HrVerificationTableProps {
  listings: HrKostListing[];
  onToggleRecommend: (id: string) => void;
  className?: string;
}

export function HrVerificationTable({
  listings,
  onToggleRecommend,
  className,
}: HrVerificationTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState<"all" | "recommended" | "regular">("all");
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  // Confirmation Alert Dialog State
  const [kostToConfirm, setKostToConfirm] = useState<HrKostListing | null>(null);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const filteredListings = useMemo(() => {
    return listings.filter((k) => {
      const q = searchQuery.toLowerCase().trim();
      const matchSearch =
        q === "" ||
        k.name.toLowerCase().includes(q) ||
        k.address.toLowerCase().includes(q) ||
        k.area.toLowerCase().includes(q);

      const matchStatus =
        statusFilter === "all" ||
        (statusFilter === "recommended" && k.isRecommended) ||
        (statusFilter === "regular" && !k.isRecommended);

      return matchSearch && matchStatus;
    });
  }, [listings, searchQuery, statusFilter]);

  const totalPages = Math.max(1, Math.ceil(filteredListings.length / itemsPerPage));

  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery, statusFilter]);

  const paginatedListings = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredListings.slice(start, start + itemsPerPage);
  }, [filteredListings, currentPage, itemsPerPage]);

  const handleConfirmToggle = () => {
    if (!kostToConfirm) return;
    onToggleRecommend(kostToConfirm.id);
    setKostToConfirm(null);
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search & Filter Toolbar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari nama atau lokasi kost..."
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => setSearchQuery("")}
                >
                  <X />
                  <span className="sr-only">Hapus pencarian</span>
                </InputGroupButton>
              </InputGroupAddon>
            )}
          </InputGroup>

          {/* Status Filter as Icon Button */}
          <DropdownMenu>
            <DropdownMenuTrigger
              render={
                <Button
                  variant={statusFilter !== "all" ? "default" : "outline"}
                  size="icon"
                  className="shrink-0"
                />
              }
            >
              <Filter />
              <span className="sr-only">Filter</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-48">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Filter Rekomendasi</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={(v) =>
                    setStatusFilter(v as "all" | "recommended" | "regular")
                  }
                >
                  <DropdownMenuRadioItem value="all">
                    Semua Kos
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="recommended">
                    HR Recommended
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="regular">
                    Reguler
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {statusFilter !== "all" && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => setStatusFilter("all")}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>
      </div>

      {/* Table Card */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Properti Kost
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Jarak ke Kantor
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Tarif & Kamar
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Kontak Pemilik
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Status Rekomendasi
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground text-right">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {paginatedListings.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={6}
                  className="h-32 text-center text-xs text-muted-foreground"
                >
                  Tidak ada data kos yang sesuai dengan pencarian atau filter.
                </TableCell>
              </TableRow>
            ) : (
              paginatedListings.map((kost) => (
                <TableRow
                  key={kost.id}
                  className="hover:bg-muted/50 transition-colors"
                >
                  {/* Property Info */}
                  <TableCell className="px-4 py-3.5">
                    <div className="flex items-center gap-3">
                      <img
                        src={getImageUrl(kost.primaryImage)}
                        alt={kost.name}
                        className="size-10 rounded-lg object-cover shrink-0 bg-muted"
                      />
                      <div className="flex flex-col min-w-0">
                        <span className="font-semibold text-foreground text-sm truncate">
                          {kost.name}
                        </span>
                        <div className="flex items-center gap-1.5 mt-0.5">
                          <Badge variant="outline" className="text-[10px] py-0 px-1">
                            {kost.type}
                          </Badge>
                          <span className="text-muted-foreground text-[11px] truncate">
                            {kost.address}
                          </span>
                        </div>
                      </div>
                    </div>
                  </TableCell>

                  {/* Distance */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex flex-col gap-0.5">
                      <span className="font-medium text-foreground flex items-center gap-1">
                        <Compass className="size-3 text-muted-foreground" />
                        {kost.distanceMeters} m
                      </span>
                      <span className="text-muted-foreground text-[11px] flex items-center gap-1">
                        <MapPin className="size-3 text-muted-foreground" />
                        {kost.area}
                      </span>
                    </div>
                  </TableCell>

                  {/* Price & Room */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <div className="flex flex-col">
                      <span className="font-bold text-foreground">
                        {formatPrice(kost.basePriceMonthly)}
                      </span>
                      <span className="text-[11px] text-muted-foreground">
                        {kost.availableRooms} kosong / {kost.totalRooms} total
                      </span>
                    </div>
                  </TableCell>

                  {/* Contact */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    <a
                      href={`https://wa.me/62${kost.contactWhatsApp.replace(/^0/, "")}`}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="text-foreground hover:text-primary hover:underline flex items-center gap-1"
                    >
                      <Phone className="size-3 text-muted-foreground" />
                      <span>{kost.contactWhatsApp}</span>
                    </a>
                  </TableCell>

                  {/* Status Badge */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap text-xs">
                    {kost.isRecommended ? (
                      <Badge variant="default" className="gap-1 text-[11px]">
                        <Sparkles className="size-3" />
                        HR Recommended
                      </Badge>
                    ) : (
                      <Badge variant="outline" className="text-muted-foreground text-[11px]">
                        Reguler
                      </Badge>
                    )}
                  </TableCell>

                  {/* Action Dropdown Menu */}
                  <TableCell className="px-4 py-3.5 text-right whitespace-nowrap">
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
                      <DropdownMenuContent align="end" className="w-52">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi Kurasi HR</DropdownMenuLabel>
                          {kost.isRecommended ? (
                            <DropdownMenuItem
                              onClick={() => setKostToConfirm(kost)}
                              className="cursor-pointer text-destructive focus:text-destructive"
                            >
                              <XCircle />
                              <span>Cabut Rekomendasi</span>
                            </DropdownMenuItem>
                          ) : (
                            <DropdownMenuItem
                              onClick={() => setKostToConfirm(kost)}
                              className="cursor-pointer"
                            >
                              <Sparkles />
                              <span>Tandai HR Recommended</span>
                            </DropdownMenuItem>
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

      {/* Pagination */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div>
          Menampilkan{" "}
          <span className="font-medium text-foreground">
            {filteredListings.length === 0
              ? 0
              : (currentPage - 1) * itemsPerPage + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(currentPage * itemsPerPage, filteredListings.length)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {filteredListings.length}
          </span>{" "}
          properti kos
        </div>

        {totalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (currentPage > 1) setCurrentPage((p) => p - 1);
                  }}
                  className={
                    currentPage === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map((page) => (
                <PaginationItem key={page}>
                  <PaginationLink
                    isActive={currentPage === page}
                    onClick={(e) => {
                      e.preventDefault();
                      setCurrentPage(page);
                    }}
                    className="cursor-pointer"
                  >
                    {page}
                  </PaginationLink>
                </PaginationItem>
              ))}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (currentPage < totalPages) setCurrentPage((p) => p + 1);
                  }}
                  className={
                    currentPage === totalPages
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>
            </PaginationContent>
          </Pagination>
        )}
      </div>

      {/* Confirmation Alert Dialog */}
      <AlertDialog
        open={!!kostToConfirm}
        onOpenChange={(open) => !open && setKostToConfirm(null)}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>
              {kostToConfirm?.isRecommended
                ? "Cabut Rekomendasi HR?"
                : "Tandai sebagai HR Recommended?"}
            </AlertDialogTitle>
            <AlertDialogDescription>
              {kostToConfirm?.isRecommended
                ? `Apakah Anda yakin ingin mencabut lencana rekomendasi HR dari "${kostToConfirm?.name}"? Kos ini akan kembali berstatus reguler.`
                : `Apakah Anda yakin ingin merekomendasikan "${kostToConfirm?.name}"? Kos ini akan mendapat badge resmi HR Recommended di katalog.`}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Batal</AlertDialogCancel>
            <AlertDialogAction onClick={handleConfirmToggle}>
              {kostToConfirm?.isRecommended ? "Cabut Rekomendasi" : "Ya, Rekomendasikan"}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
