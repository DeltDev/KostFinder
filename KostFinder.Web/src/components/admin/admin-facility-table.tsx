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
  Bath,
  Bike,
  Car,
  Clock,
  Edit2,
  Filter,
  MoreVertical,
  Plus,
  Search,
  ShieldAlert,
  Sparkles,
  Trash2,
  Utensils,
  Video,
  Wifi,
  Wind,
  X,
} from "lucide-react";
import type { AdminFacility } from "./types";

export type AdminFacilityCategoryFilter = AdminFacility["category"] | "all";

export interface AdminFacilityTableProps {
  /** Facilities of the current page, already searched, filtered and paged by the backend. */
  facilities: AdminFacility[];
  /** Facility search text; owned by the page because it drives the backend query. */
  searchQuery: string;
  /** Selected category, or "all" to let the backend return every category. */
  categoryFilter: AdminFacilityCategoryFilter;
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  isLoading?: boolean;
  onSearchChange: (value: string) => void;
  onCategoryChange: (value: AdminFacilityCategoryFilter) => void;
  onPageChange: (page: number) => void;
  onClickCreateFacility: () => void;
  onClickEditFacility: (facility: AdminFacility) => void;
  onClickDeleteFacility: (facility: AdminFacility) => void;
  className?: string;
}

export function AdminFacilityTable({
  facilities,
  searchQuery,
  categoryFilter,
  pageNumber,
  pageSize,
  totalCount,
  isLoading = false,
  onSearchChange,
  onCategoryChange,
  onPageChange,
  onClickCreateFacility,
  onClickEditFacility,
  onClickDeleteFacility,
  className,
}: AdminFacilityTableProps) {
  // Pagination is decided by the backend: it reports the page size and the total match count.
  const totalPages = Math.max(
    1,
    pageSize > 0 ? Math.ceil(totalCount / pageSize) : 1
  );

  const firstRowOnPage = totalCount === 0 ? 0 : (pageNumber - 1) * pageSize + 1;
  const lastRowOnPage = Math.min(pageNumber * pageSize, totalCount);

  const getCategoryBadge = (cat: AdminFacility["category"]) => {
    switch (cat) {
      case "Room":
        return <Badge variant="outline">Kamar Pribadi</Badge>;
      case "Shared":
        return <Badge variant="secondary">Fasilitas Bersama</Badge>;
      case "Environment":
        return <Badge variant="default">Keamanan Sekitar</Badge>;
      case "Policy":
      default:
        return <Badge variant="outline">Aturan & Akses</Badge>;
    }
  };

  const getIcon = (name: string) => {
    switch (name) {
      case "bath":
      case "Bath":
        return <Bath className="size-3.5" />;
      case "air-vent":
      case "Wind":
        return <Wind className="size-3.5" />;
      case "wifi":
      case "Wifi":
        return <Wifi className="size-3.5" />;
      case "car":
      case "Car":
        return <Car className="size-3.5" />;
      case "bike":
      case "Bike":
        return <Bike className="size-3.5" />;
      case "cooking-pot":
      case "utensils":
      case "Utensils":
        return <Utensils className="size-3.5" />;
      case "clock":
      case "Clock":
        return <Clock className="size-3.5" />;
      case "shield-check":
      case "paw-print":
      case "ShieldAlert":
        return <ShieldAlert className="size-3.5" />;
      case "cctv":
      case "Video":
        return <Video className="size-3.5" />;
      default:
        return <Sparkles className="size-3.5" />;
    }
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search, Filter & Actions Toolbar (Outside Card) */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          {/* Search */}
          <InputGroup className="w-full sm:w-80">
            <InputGroupAddon align="inline-start">
              <Search />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => onSearchChange(e.target.value)}
              placeholder="Cari nama fasilitas..."
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <InputGroupButton
                  size="icon-xs"
                  onClick={() => onSearchChange("")}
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
                  variant={categoryFilter !== "all" ? "default" : "outline"}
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
                <DropdownMenuLabel>Filter Kategori</DropdownMenuLabel>
                <DropdownMenuRadioGroup
                  value={categoryFilter}
                  onValueChange={(val) =>
                    onCategoryChange(val as AdminFacilityCategoryFilter)
                  }
                >
                  <DropdownMenuRadioItem value="all">
                    Semua Kategori
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Room">
                    Kamar Pribadi
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Shared">
                    Fasilitas Bersama
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Environment">
                    Keamanan Sekitar
                  </DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Policy">
                    Aturan & Akses
                  </DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuGroup>
              {categoryFilter !== "all" && (
                <>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    onClick={() => onCategoryChange("all")}
                    className="cursor-pointer justify-center text-xs text-muted-foreground"
                  >
                    Reset Filter
                  </DropdownMenuItem>
                </>
              )}
            </DropdownMenuContent>
          </DropdownMenu>
        </div>

        {/* Create Facility Button */}
        <Button onClick={onClickCreateFacility}>
          <Plus />
          <span>Tambah Fasilitas</span>
        </Button>
      </div>

      {/* Card containing only the Table */}
      <Card className="p-0 gap-0 overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow className="bg-muted/40 hover:bg-muted/40">
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Nama Fasilitas
              </TableHead>
              <TableHead className="px-4 py-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Kategori
              </TableHead>
              <TableHead className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                Aksi
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {isLoading ? (
              <TableRow>
                <TableCell
                  colSpan={3}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Memuat data fasilitas...
                </TableCell>
              </TableRow>
            ) : facilities.length === 0 ? (
              <TableRow>
                <TableCell
                  colSpan={3}
                  className="p-8 text-center text-xs text-muted-foreground"
                >
                  Tidak ada fasilitas yang cocok dengan pencarian atau filter.
                </TableCell>
              </TableRow>
            ) : (
              facilities.map((fac) => (
                <TableRow
                  key={fac.id}
                  className="hover:bg-muted/30 transition-colors"
                >
                  {/* Name with Icon */}
                  <TableCell className="px-4 py-3.5 font-semibold text-foreground whitespace-nowrap text-sm">
                    <span className="flex items-center gap-2.5">
                      <span className="flex size-6 items-center justify-center rounded-md bg-muted text-foreground shrink-0">
                        {getIcon(fac.iconName)}
                      </span>
                      <span>{fac.name}</span>
                    </span>
                  </TableCell>

                  {/* Category */}
                  <TableCell className="px-4 py-3.5 whitespace-nowrap">
                    {getCategoryBadge(fac.category)}
                  </TableCell>

                  {/* Actions Dropdown */}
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
                      <DropdownMenuContent align="end" className="w-40">
                        <DropdownMenuGroup>
                          <DropdownMenuLabel>Aksi Fasilitas</DropdownMenuLabel>
                          <DropdownMenuItem
                            onClick={() => onClickEditFacility(fac)}
                            className="cursor-pointer"
                          >
                            <Edit2 />
                            <span>Ubah Fasilitas</span>
                          </DropdownMenuItem>
                          <DropdownMenuSeparator />
                          <DropdownMenuItem
                            variant="destructive"
                            onClick={() => onClickDeleteFacility(fac)}
                            className="cursor-pointer"
                          >
                            <Trash2 />
                            <span>Hapus Fasilitas</span>
                          </DropdownMenuItem>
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

      {/* Pagination (Below Card) */}
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 text-xs text-muted-foreground px-1">
        <div>
          Menampilkan{" "}
          <span className="font-medium text-foreground">{firstRowOnPage}</span>
          {" - "}
          <span className="font-medium text-foreground">{lastRowOnPage}</span>
          {" dari "}
          <span className="font-medium text-foreground">{totalCount}</span>{" "}
          fasilitas
        </div>

        {totalPages > 1 && (
          <Pagination className="mx-0 w-auto justify-end">
            <PaginationContent>
              <PaginationItem>
                <PaginationPrevious
                  onClick={(e) => {
                    e.preventDefault();
                    if (pageNumber > 1) onPageChange(pageNumber - 1);
                  }}
                  className={
                    pageNumber === 1
                      ? "pointer-events-none opacity-50"
                      : "cursor-pointer"
                  }
                />
              </PaginationItem>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map(
                (page) => (
                  <PaginationItem key={page}>
                    <PaginationLink
                      isActive={pageNumber === page}
                      onClick={(e) => {
                        e.preventDefault();
                        onPageChange(page);
                      }}
                      className="cursor-pointer"
                    >
                      {page}
                    </PaginationLink>
                  </PaginationItem>
                )
              )}

              <PaginationItem>
                <PaginationNext
                  onClick={(e) => {
                    e.preventDefault();
                    if (pageNumber < totalPages) onPageChange(pageNumber + 1);
                  }}
                  className={
                    pageNumber === totalPages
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
