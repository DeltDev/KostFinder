import type { KostType } from "@/api/types.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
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
  PaginationEllipsis,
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
import { getRouteApi, Link } from "@tanstack/react-router";
import {
  Building2,
  Compass,
  Edit2,
  ExternalLink,
  Filter,
  LayoutGrid,
  LayoutList,
  MapPin,
  MoreVertical,
  Power,
  Search,
  Sparkles,
  UserCheck,
  X,
} from "lucide-react";
import { useEffect, useState } from "react";
import { ManageKostCard } from "./manage-kost-card";
import type { ManagedKost, ManageListingStatus } from "./types";

const routeApi = getRouteApi("/_authenticated/_manage/manage/kosts/");

const getVisiblePages = (
  current: number,
  total: number,
): (number | "ellipsis")[] => {
  if (total <= 7) {
    return Array.from({ length: total }, (_, i) => i + 1);
  }
  if (current <= 4) {
    return [1, 2, 3, 4, 5, "ellipsis", total];
  }
  if (current >= total - 3) {
    return [1, "ellipsis", total - 4, total - 3, total - 2, total - 1, total];
  }
  return [1, "ellipsis", current - 1, current, current + 1, "ellipsis", total];
};

export interface ManageKostTableProps {
  kosts: ManagedKost[];
  totalCount?: number;
  totalPages?: number;
  canAssignOwner?: boolean;
  onAssignOwner?: (kost: ManagedKost) => void;
  onToggleStatus?: (id: string, currentStatus: ManageListingStatus) => void;
  isLoading?: boolean;
  className?: string;
}

export function ManageKostTable({
  kosts,
  totalCount,
  totalPages,
  canAssignOwner = false,
  onAssignOwner,
  onToggleStatus,
  isLoading = false,
  className,
}: ManageKostTableProps) {
  const search = routeApi.useSearch();
  const navigate = routeApi.useNavigate();

  const activeSearch = search.search ?? "";
  const statusFilter = search.status ?? "All";
  const typeFilter = search.type ?? "All";
  const assignmentFilter = search.assigned ?? "All";
  const currentPage = search.page ?? 1;
  const pageSize = search.pageSize ?? 6;

  const [searchInput, setSearchInput] = useState(activeSearch);
  const [viewMode, setViewMode] = useState<"table" | "grid">("table");

  // Synchronize local search input when URL search param changes
  useEffect(() => {
    setSearchInput(activeSearch);
  }, [activeSearch]);

  // Debounced search param updater
  useEffect(() => {
    const handler = setTimeout(() => {
      const trimmed = searchInput.trim();
      if (trimmed !== activeSearch) {
        navigate({
          search: (prev) => ({
            ...prev,
            search: trimmed || undefined,
            page: undefined,
          }),
          replace: true,
        });
      }
    }, 350);

    return () => clearTimeout(handler);
  }, [searchInput, activeSearch, navigate]);

  const handleClearSearch = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
        page: undefined,
      }),
      replace: true,
    });
  };

  const isFilterActive =
    activeSearch !== "" ||
    statusFilter !== "All" ||
    typeFilter !== "All" ||
    (canAssignOwner && assignmentFilter !== "All");

  const handleResetFilter = () => {
    setSearchInput("");
    navigate({
      search: (prev) => ({
        ...prev,
        search: undefined,
        status: undefined,
        type: undefined,
        assigned: undefined,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleStatusFilterChange = (val: string) => {
    const nextStatus = val as ManageListingStatus | "All";
    navigate({
      search: (prev) => ({
        ...prev,
        status: nextStatus === "All" ? undefined : nextStatus,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleTypeFilterChange = (val: string) => {
    const nextType = val as KostType | "All";
    navigate({
      search: (prev) => ({
        ...prev,
        type: nextType === "All" ? undefined : nextType,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handleAssignmentFilterChange = (val: string) => {
    const nextAssignment = val as "All" | "Assigned" | "Unassigned";
    navigate({
      search: (prev) => ({
        ...prev,
        assigned: nextAssignment === "All" ? undefined : nextAssignment,
        page: undefined,
      }),
      replace: true,
    });
  };

  const handlePageChange = (newPage: number) => {
    navigate({
      search: (prev) => ({
        ...prev,
        page: newPage === 1 ? undefined : newPage,
      }),
    });
  };

  const resolvedTotalCount = totalCount ?? kosts.length;
  const resolvedTotalPages = Math.max(
    1,
    totalPages ?? Math.ceil(resolvedTotalCount / pageSize),
  );
  const safeCurrentPage = Math.min(
    Math.max(1, currentPage),
    resolvedTotalPages,
  );

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status: ManageListingStatus) => {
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
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="Cari properti berdasarkan nama, alamat, atau pemilik..."
            />
            {searchInput && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={handleClearSearch}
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
                  onValueChange={handleStatusFilterChange}
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Status
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Published">
                    Tayang
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Draft">
                    Draft
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              <DropdownMenuSeparator />

              <DropdownMenuGroup>
                <DropdownMenuLabel>Tipe Kost</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={typeFilter}
                  onValueChange={handleTypeFilterChange}
                >
                  <DropdownMenuRadioItem value="All">
                    Semua Tipe
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Male">
                    Putra
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Female">
                    Putri
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Mixed">
                    Campur
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>

              {canAssignOwner && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuGroup>
                    <DropdownMenuLabel>Delegasi Pemilik</DropdownMenuLabel>
                    <DropdownMenuRadioGroup
                      value={assignmentFilter}
                      onValueChange={handleAssignmentFilterChange}
                    >
                      <DropdownMenuRadioItem value="All">
                        Semua Properti
                      </DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Assigned">
                        Sudah Ditautkan
                      </DropdownMenuRadioItem>
                      <DropdownMenuRadioItem value="Unassigned">
                        Belum Di-assign
                      </DropdownMenuRadioItem>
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
                    Tidak ada properti kost yang cocok dengan kriteria
                    pencarian.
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
                          src={
                            kost.primaryThumbnailUrl ||
                            kost.primaryImage ||
                            "/images/placeholder.webp"
                          }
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
                            <span className="font-semibold text-sm text-foreground truncate">
                              {kost.name}
                            </span>
                          )}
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
                      <span className="text-xs text-muted-foreground">
                        {" "}
                        / bln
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
                              onClick={() =>
                                kost.id &&
                                onToggleStatus?.(
                                  kost.id,
                                  (kost.status as ManageListingStatus) ??
                                    "Draft",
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
                                  {kost.ownerId
                                    ? "Ganti Pemilik"
                                    : "Tautkan Pemilik"}
                                </span>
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
                <div
                  key={i}
                  className="h-64 rounded-xl border bg-muted/20 animate-pulse"
                />
              ))}
            </div>
          ) : kosts.length === 0 ? (
            <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
              <Building2 className="size-8 text-muted-foreground mb-3" />
              <h3 className="text-base font-semibold text-foreground">
                Belum ada kost ditemukan
              </h3>
              <p className="text-xs text-muted-foreground max-w-sm mt-1">
                Tidak ada properti kost yang cocok dengan filter atau pencarian
                Anda.
              </p>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {kosts.map((kost) => (
                <ManageKostCard
                  key={kost.id}
                  kost={kost}
                  onToggleStatus={(id, currentStatus) =>
                    onToggleStatus?.(id, currentStatus)
                  }
                  canAssignOwner={canAssignOwner}
                  onAssignOwner={onAssignOwner}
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
            {resolvedTotalCount === 0
              ? 0
              : (safeCurrentPage - 1) * pageSize + 1}
          </span>
          {" - "}
          <span className="font-medium text-foreground">
            {Math.min(safeCurrentPage * pageSize, resolvedTotalCount)}
          </span>
          {" dari "}
          <span className="font-medium text-foreground">
            {resolvedTotalCount}
          </span>{" "}
          properti kost
        </div>

        {resolvedTotalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (safeCurrentPage > 1)
                      handlePageChange(safeCurrentPage - 1);
                  }}
                  className={
                    safeCurrentPage === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {getVisiblePages(safeCurrentPage, resolvedTotalPages).map(
                (p, idx) =>
                  p === "ellipsis" ? (
                    <PaginationItem key={`ellipsis-${idx}`}>
                      <PaginationEllipsis />
                    </PaginationItem>
                  ) : (
                    <PaginationItem key={p}>
                      <PaginationLink
                        isActive={safeCurrentPage === p}
                        onClick={(e) => {
                          e.preventDefault();
                          handlePageChange(p);
                        }}
                        className="cursor-pointer"
                      >
                        {p}
                      </PaginationLink>
                    </PaginationItem>
                  ),
              )}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (safeCurrentPage < resolvedTotalPages)
                      handlePageChange(safeCurrentPage + 1);
                  }}
                  className={
                    safeCurrentPage === resolvedTotalPages
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>
            </PaginationContent>
          </Pagination>
        )}
      </div>
    </div>
  );
}
