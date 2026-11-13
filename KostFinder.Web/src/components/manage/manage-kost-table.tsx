import { MOCK_ADMIN_USERS } from "@/components/admin";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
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
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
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
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { toast } from "@/components/ui/toast";
import { Link } from "@tanstack/react-router";
import {
  Building2,
  CheckCircle2,
  Compass,
  Edit2,
  ExternalLink,
  Filter,
  LayoutGrid,
  LayoutList,
  MapPin,
  Minus,
  MoreVertical,
  Plus,
  Power,
  Search,
  Sparkles,
  UserCheck,
  X,
} from "lucide-react";
import { useEffect, useMemo, useState } from "react";
import { ManageKostCard } from "./manage-kost-card";
import type { ManagedKost, ManageListingStatus } from "./types";
import type { KostType } from "@/components/kosts";

export interface ManageKostTableProps {
  kosts: ManagedKost[];
  onUpdateKosts: (updated: ManagedKost[]) => void;
  canAssignOwner?: boolean;
  isLoading?: boolean;
  className?: string;
}

export function ManageKostTable({
  kosts,
  onUpdateKosts,
  canAssignOwner = false,
  isLoading = false,
  className,
}: ManageKostTableProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState<ManageListingStatus | "All">("All");
  const [typeFilter, setTypeFilter] = useState<KostType | "All">("All");
  const [assignmentFilter, setAssignmentFilter] = useState<
    "All" | "Assigned" | "Unassigned"
  >("All");
  const [viewMode, setViewMode] = useState<"table" | "grid">("table");

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = viewMode === "table" ? 6 : 6;

  // Owner delegation dialog state
  const [assignDialogState, setAssignDialogState] = useState<{
    isOpen: boolean;
    kost: ManagedKost | null;
    selectedOwnerId: string;
  }>({
    isOpen: false,
    kost: null,
    selectedOwnerId: "",
  });

  const availableOwners = useMemo(() => {
    return MOCK_ADMIN_USERS.filter((u) => u.role === "KostOwner");
  }, []);

  const isFilterActive =
    statusFilter !== "All" ||
    typeFilter !== "All" ||
    (canAssignOwner && assignmentFilter !== "All");

  const handleResetFilter = () => {
    setStatusFilter("All");
    setTypeFilter("All");
    setAssignmentFilter("All");
    setSearchQuery("");
  };

  const handleUpdateRooms = (id: string, delta: number) => {
    const updated = kosts.map((k) => {
      if (k.id === id) {
        const nextAvailable = Math.max(
          0,
          Math.min(k.totalRooms, k.availableRooms + delta)
        );
        toast.add({
          title: "Ketersediaan Diperbarui",
          description: `${k.name}: sekarang ${nextAvailable} dari ${k.totalRooms} kamar tersedia.`,
          type: "success",
        });
        return { ...k, availableRooms: nextAvailable };
      }
      return k;
    });
    onUpdateKosts(updated);
  };

  const handleToggleStatus = (id: string) => {
    const updated = kosts.map((k) => {
      if (k.id === id) {
        const nextStatus: ManageListingStatus =
          k.status === "Published" ? "Draft" : "Published";
        toast.add({
          title: "Status Listing Diubah",
          description: `${k.name} sekarang berstatus ${nextStatus}.`,
          type: "success",
        });
        return { ...k, status: nextStatus };
      }
      return k;
    });
    onUpdateKosts(updated);
  };

  const handleOpenAssign = (kost: ManagedKost) => {
    setAssignDialogState({
      isOpen: true,
      kost,
      selectedOwnerId: kost.ownerId ?? "",
    });
  };

  const handleSaveAssign = () => {
    if (!assignDialogState.kost) return;
    const targetOwner = availableOwners.find(
      (o) => o.id === assignDialogState.selectedOwnerId
    );

    const updated = kosts.map((k) => {
      if (k.id === assignDialogState.kost?.id) {
        return {
          ...k,
          ownerId: targetOwner?.id,
          ownerName: targetOwner ? targetOwner.fullName : "Belum Ditautkan",
        };
      }
      return k;
    });

    onUpdateKosts(updated);

    toast.add({
      title: "Kepemilikan Ditautkan",
      description: targetOwner
        ? `${assignDialogState.kost.name} berhasil ditautkan ke ${targetOwner.fullName}.`
        : `Tautan kepemilikan ${assignDialogState.kost.name} dicabut.`,
      type: "success",
    });

    setAssignDialogState({
      isOpen: false,
      kost: null,
      selectedOwnerId: "",
    });
  };

  const filteredKosts = useMemo(() => {
    return kosts.filter((k) => {
      const q = searchQuery.toLowerCase().trim();
      const matchSearch =
        q === "" ||
        k.name.toLowerCase().includes(q) ||
        k.address.toLowerCase().includes(q) ||
        (k.ownerName && k.ownerName.toLowerCase().includes(q));

      const matchStatus = statusFilter === "All" || k.status === statusFilter;
      const matchType = typeFilter === "All" || k.type === typeFilter;
      const matchAssignment =
        assignmentFilter === "All" ||
        (assignmentFilter === "Assigned" && Boolean(k.ownerId)) ||
        (assignmentFilter === "Unassigned" && !k.ownerId);

      return matchSearch && matchStatus && matchType && matchAssignment;
    });
  }, [kosts, searchQuery, statusFilter, typeFilter, assignmentFilter]);

  const totalPages = Math.max(1, Math.ceil(filteredKosts.length / itemsPerPage));

  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery, statusFilter, typeFilter, assignmentFilter, viewMode]);

  const paginatedKosts = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredKosts.slice(start, start + itemsPerPage);
  }, [filteredKosts, currentPage, itemsPerPage]);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status: ManageListingStatus) => {
    if (status === "Published") {
      return (
        <Badge
          variant="outline"
          className="border-emerald-500/40 bg-emerald-500/10 text-emerald-700 dark:text-emerald-300 text-xs"
        >
          <CheckCircle2 className="size-3 mr-1" />
          Tayang
        </Badge>
      );
    }
    if (status === "Draft") {
      return (
        <Badge
          variant="outline"
          className="border-amber-500/40 bg-amber-500/10 text-amber-700 dark:text-amber-300 text-xs"
        >
          Draft
        </Badge>
      );
    }
    return (
      <Badge variant="outline" className="text-muted-foreground text-xs">
        Diarsipkan
      </Badge>
    );
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search, Filter & View Mode Toolbar (Outside Card) */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2 flex-wrap">
          {/* Search Input */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari properti berdasarkan nama, alamat, atau pemilik..."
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

          {/* Grouped Filter Dropdown */}
          <DropdownMenu>
            <DropdownMenuTrigger
              render={
                <Button
                  variant={isFilterActive ? "default" : "outline"}
                  size="icon"
                  className="shrink-0 relative"
                  title="Filter Properti"
                />
              }
            >
              <Filter />
              {isFilterActive && (
                <span className="absolute -top-1 -right-1 size-2 rounded-full bg-primary ring-2 ring-background" />
              )}
              <span className="sr-only">Filter</span>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="start" className="w-52">
              <DropdownMenuGroup>
                <DropdownMenuLabel>Status Listing</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={statusFilter}
                  onValueChange={(val) =>
                    setStatusFilter(val as ManageListingStatus | "All")
                  }
                >
                  <DropdownMenuRadioItem value="All">Semua Status</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Published">Tayang</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Draft">Draft</DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              <DropdownMenuSeparator />

              <DropdownMenuGroup>
                <DropdownMenuLabel>Tipe Kost</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={typeFilter}
                  onValueChange={(val) => setTypeFilter(val as KostType | "All")}
                >
                  <DropdownMenuRadioItem value="All">Semua Tipe</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Putra">Putra</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Putri">Putri</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Campur">Campur</DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              {canAssignOwner && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuGroup>
                    <DropdownMenuLabel>Delegasi Pemilik</DropdownMenuLabel>
                    <DropdownMenuRadioGroup
                      value={assignmentFilter}
                      onValueChange={(val) =>
                        setAssignmentFilter(val as "All" | "Assigned" | "Unassigned")
                      }
                    >
                      <DropdownMenuRadioItem value="All">Semua Properti</DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Assigned">Sudah Ditautkan</DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Unassigned">Belum Di-assign</DropdownMenuRadioItem>
                    </DropdownMenuRadioGroup>
                  </DropdownMenuGroup>
                </>
              )}

              {isFilterActive && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={handleResetFilter}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>

          {/* Reset Filter Button */}
          {isFilterActive && (
            <Button
              variant="ghost"
              size="sm"
              onClick={handleResetFilter}
              className="text-xs text-muted-foreground h-9 px-2.5 gap-1 hover:text-foreground"
            >
              <X className="size-3.5" />
              <span>Reset</span>
            </Button>
          )}
        </div>

        {/* View Mode Switcher (Table vs Grid) */}
        <div className="flex items-center gap-1.5 self-end sm:self-auto">
          <div className="flex items-center rounded-lg border bg-muted/40 p-0.5">
            <Button
              variant={viewMode === "table" ? "secondary" : "ghost"}
              size="icon"
              className="size-7 rounded-md"
              onClick={() => setViewMode("table")}
              title="Tampilan Tabel"
            >
              <LayoutList className="size-3.5" />
              <span className="sr-only">Tampilan Tabel</span>
            </Button>
            <Button
              variant={viewMode === "grid" ? "secondary" : "ghost"}
              size="icon"
              className="size-7 rounded-md"
              onClick={() => setViewMode("grid")}
              title="Tampilan Grid Kartu"
            >
              <LayoutGrid className="size-3.5" />
              <span className="sr-only">Tampilan Grid Kartu</span>
            </Button>
          </div>
        </div>
      </div>

      {/* Main Content: Table or Grid */}
      {viewMode === "table" ? (
        <Card className="p-0 gap-0 overflow-hidden">
          <Table>
            <TableHeader>
              <TableRow className="bg-muted/40 hover:bg-muted/40">
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  Properti Kost
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  Tipe & Mitra
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  Pemilik (Owner)
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  Harga Sewa
                </TableHead>
                <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                  Kamar Kosong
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
                    <TableCell colSpan={7} className="px-4 py-4">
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
              ) : filteredKosts.length === 0 ? (
                <TableRow>
                  <TableCell
                    colSpan={7}
                    className="p-8 text-center text-xs text-muted-foreground"
                  >
                    Tidak ada properti kost yang cocok dengan kriteria pencarian.
                  </TableCell>
                </TableRow>
              ) : (
                paginatedKosts.map((kost) => (
                  <TableRow
                    key={kost.id}
                    className="hover:bg-muted/30 transition-colors"
                  >
                    {/* Kost Info with Thumbnail */}
                    <TableCell className="px-4 py-3">
                      <div className="flex items-center gap-3">
                        <img
                          src={kost.primaryThumbnailUrl || kost.primaryImage || "/images/placeholder.webp"}
                          alt={kost.name ?? "Kost"}
                          className="h-10 w-14 rounded-md object-cover border shrink-0 bg-muted"
                        />
                        <div className="flex flex-col min-w-0 max-w-xs">
                          {kost.id ? (
                            <Link
                              to="/manage/kosts/$kostId/edit"
                              params={{ kostId: kost.id }}
                              className="font-semibold text-sm text-foreground hover:underline truncate"
                            >
                              {kost.name}
                            </Link>
                          ) : (
                            <span className="font-semibold text-sm text-foreground truncate">{kost.name}</span>
                          )}
                          <span className="flex items-center gap-1 text-xs text-muted-foreground truncate">
                            <MapPin className="size-3 shrink-0" />
                            {kost.address}
                          </span>
                          <span className="flex items-center gap-1 text-[11px] text-primary font-medium">
                            <Compass className="size-3 shrink-0" />
                            {kost.distanceToOfficeMeters ?? kost.distanceMeters ?? 0} m dari {kost.officeName || "kantor"}
                          </span>
                        </div>
                      </div>
                    </TableCell>

                    {/* Type & Mitra */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <div className="flex flex-col gap-1 items-start">
                        <Badge variant="secondary" className="text-xs">
                          {kost.type}
                        </Badge>
                        {kost.isOfficialPartner && (
                          <Badge className="bg-primary/90 text-primary-foreground text-[10px] gap-1 px-1.5 py-0">
                            <Sparkles className="size-2.5" /> Mitra FMLX
                          </Badge>
                        )}
                      </div>
                    </TableCell>

                    {/* Owner Delegation */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <div className="flex flex-col items-start gap-1">
                        <span className="text-xs font-medium text-foreground">
                          {kost.ownerId ? kost.ownerName : "Belum Ditautkan"}
                        </span>
                        {canAssignOwner && (
                          <Button
                            variant="ghost"
                            size="sm"
                            className="h-6 px-1.5 text-[11px] text-primary gap-1 -ml-1.5 hover:bg-primary/10"
                            onClick={() => handleOpenAssign(kost)}
                          >
                            <UserCheck className="size-3" />
                            <span>{kost.ownerId ? "Ganti Owner" : "Tautkan"}</span>
                          </Button>
                        )}
                      </div>
                    </TableCell>

                    {/* Base Price */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <span className="text-sm font-semibold text-foreground">
                        {formatPrice(kost.basePriceMonthly ?? 0)}
                      </span>
                      <span className="text-xs text-muted-foreground"> / bln</span>
                    </TableCell>

                    {/* Vacancy Stepper Controls */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      <div className="flex items-center gap-1.5">
                        <Button
                          size="icon"
                          variant="outline"
                          className="size-6"
                          disabled={(kost.availableRooms ?? 0) <= 0}
                          onClick={() => kost.id && handleUpdateRooms(kost.id, -1)}
                          title="Kurangi kamar kosong"
                        >
                          <Minus className="size-3" />
                        </Button>
                        <span className="font-mono text-xs font-bold w-12 text-center text-foreground">
                          {kost.availableRooms ?? 0} / {kost.totalRooms ?? kost.availableRooms ?? 0}
                        </span>
                        <Button
                          size="icon"
                          variant="outline"
                          className="size-6"
                          disabled={(kost.availableRooms ?? 0) >= (kost.totalRooms ?? kost.availableRooms ?? 0)}
                          onClick={() => kost.id && handleUpdateRooms(kost.id, 1)}
                          title="Tambah kamar kosong"
                        >
                          <Plus className="size-3" />
                        </Button>
                      </div>
                      <span className="text-[10px] text-muted-foreground block mt-0.5">
                        kamar siap huni
                      </span>
                    </TableCell>

                    {/* Status Badge */}
                    <TableCell className="px-4 py-3 whitespace-nowrap">
                      {getStatusBadge(kost.status ?? "Draft")}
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
                              onClick={() => kost.id && handleToggleStatus(kost.id)}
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
                                onClick={() => handleOpenAssign(kost)}
                                className="cursor-pointer"
                              >
                                <UserCheck />
                                <span>Tautkan Pemilik</span>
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
      ) : (
        /* Grid Mode */
        <div>
          {isLoading ? (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {Array.from({ length: 3 }).map((_, i) => (
                <div key={i} className="h-64 rounded-xl border bg-muted/20 animate-pulse" />
              ))}
            </div>
          ) : filteredKosts.length === 0 ? (
            <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
              <Building2 className="size-8 text-muted-foreground mb-3" />
              <h3 className="text-base font-semibold text-foreground">
                Belum ada kost ditemukan
              </h3>
              <p className="text-xs text-muted-foreground max-w-sm mt-1">
                Tidak ada properti kost yang cocok dengan filter atau pencarian Anda.
              </p>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {paginatedKosts.map((kost) => (
                <ManageKostCard
                  key={kost.id}
                  kost={kost}
                  onUpdateRooms={handleUpdateRooms}
                  onToggleStatus={handleToggleStatus}
                  canAssignOwner={canAssignOwner}
                  onAssignOwner={handleOpenAssign}
                />
              ))}
            </div>
          )}
        </div>
      )}

      {/* Pagination (Below Card / Grid) */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div>
          Menampilkan{" "}
          <span className="font-medium text-foreground">
            {filteredKosts.length === 0
              ? 0
              : (currentPage - 1) * itemsPerPage + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(currentPage * itemsPerPage, filteredKosts.length)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {filteredKosts.length}
          </span>{" "}
          properti kost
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

      {/* Assign Owner Dialog */}
      <Dialog
        open={assignDialogState.isOpen}
        onOpenChange={(open) =>
          setAssignDialogState((prev) => ({ ...prev, isOpen: open }))
        }
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Tautkan Pemilik Kost (Delegasi)</DialogTitle>
            <DialogDescription>
              Tautkan properti <strong>{assignDialogState.kost?.name}</strong> ke
              akun Kost Owner terdaftar agar pemilik dapat mengelola kamar secara
              mandiri.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="py-2">
            <Field>
              <FieldLabel>Pilih Kost Owner</FieldLabel>
              <Select
                value={assignDialogState.selectedOwnerId}
                onValueChange={(val) =>
                  setAssignDialogState((prev) => ({
                    ...prev,
                    selectedOwnerId: val ?? "",
                  }))
                }
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder="Pilih akun Kost Owner..." />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="unassigned">
                    -- Belum Ada Pemilik (Unassigned) --
                  </SelectItem>
                  {availableOwners.map((owner) => (
                    <SelectItem key={owner.id} value={owner.id}>
                      {owner.fullName} ({owner.email})
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </Field>
          </FieldGroup>

          <DialogFooter className="gap-2 sm:gap-0">
            <Button
              variant="outline"
              onClick={() =>
                setAssignDialogState({
                  isOpen: false,
                  kost: null,
                  selectedOwnerId: "",
                })
              }
            >
              Batal
            </Button>
            <Button onClick={handleSaveAssign}>Simpan Delegasi</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
