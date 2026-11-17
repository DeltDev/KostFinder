import type { OfficeResponseDto } from "@/api/types.gen";
import { ThemeToggle } from "@/components/layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxGroup,
  ComboboxInput,
  ComboboxItem,
  ComboboxLabel,
  ComboboxList,
} from "@/components/ui/combobox";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { SidebarHeader, SidebarTrigger } from "@/components/ui/sidebar";
import { Link } from "@tanstack/react-router";
import { ArrowUpDown, Filter, Search } from "lucide-react";
import type {
  KostExplorerFilterState,
  KostSortBy,
  KostSortDirection,
} from "./types";
import { formatDistance, formatPrice } from "./utils";

const getSortLabel = (
  sortBy: KostSortBy,
  sortDirection: KostSortDirection
): string => {
  if (sortBy === "price") {
    return sortDirection === "desc" ? "Harga Tertinggi" : "Harga Terendah";
  }
  if (sortBy === "available") {
    return "Kamar Terbanyak";
  }
  return "Jarak Terdekat";
};

export interface KostExplorerSidebarHeaderProps {
  offices: OfficeResponseDto[];
  isLoadingOffices: boolean;
  selectedOffice: OfficeResponseDto | null;
  onOfficeChange: (office: OfficeResponseDto | null) => void;
  searchInput: string;
  onSearchInputChange: (val: string) => void;
  onClearSearch: () => void;
  activeFilter: KostExplorerFilterState;
  activeFilterCount: number;
  totalKosts: number;
  facilityMap: Record<string, string>;
  onOpenSortDialog: () => void;
  onOpenFilterDialog: () => void;
  sortBy: KostSortBy;
  sortDirection: KostSortDirection;
  onRemoveSort: () => void;
  onRemoveTypeFilter: () => void;
  onRemoveOnlyAvailableFilter: () => void;
  onRemoveMaxDistanceFilter: () => void;
  onRemoveMaxPriceFilter: () => void;
  onRemoveFacilityFilter: (facId: string) => void;
  onResetFilters: () => void;
}

export function KostExplorerSidebarHeader({
  offices,
  isLoadingOffices,
  selectedOffice,
  onOfficeChange,
  searchInput,
  onSearchInputChange,
  onClearSearch,
  activeFilter,
  activeFilterCount,
  totalKosts,
  facilityMap,
  onOpenSortDialog,
  onOpenFilterDialog,
  sortBy,
  sortDirection,
  onRemoveSort,
  onRemoveTypeFilter,
  onRemoveOnlyAvailableFilter,
  onRemoveMaxDistanceFilter,
  onRemoveMaxPriceFilter,
  onRemoveFacilityFilter,
  onResetFilters,
}: KostExplorerSidebarHeaderProps) {
  const isSorted = sortBy !== "distance" || sortDirection !== "asc";
  const hasActiveModifiers = activeFilterCount > 0 || isSorted;
  return (
    <SidebarHeader className="border-b bg-card/60 p-4 flex flex-col gap-3">
      {/* Brand & Quick Home Navigation */}
      <div className="flex items-center justify-between">
        <Link
          to="/"
          className="font-semibold text-base tracking-tight text-foreground hover:text-primary transition-colors cursor-pointer"
        >
          KostFinder
        </Link>

        <div className="flex items-center gap-1">
          <ThemeToggle />
          <SidebarTrigger
            className="size-8 cursor-pointer text-muted-foreground hover:text-foreground"
            title="Tutup Sidebar (Ctrl+B)"
          />
        </div>
      </div>

      {/* Office Reference Combobox */}
      <Combobox
        items={offices}
        value={selectedOffice}
        onValueChange={onOfficeChange}
        itemToStringLabel={(item) => item?.name ?? ""}
        isItemEqualToValue={(a, b) => a?.id === b?.id}
      >
        <ComboboxInput
          placeholder={
            isLoadingOffices ? "Memuat kantor..." : "Pilih kantor..."
          }
        />
        <ComboboxContent>
          <ComboboxEmpty>Kantor tidak ditemukan.</ComboboxEmpty>
          <ComboboxList>
            <ComboboxGroup>
              <ComboboxLabel>Kantor Formulatrix</ComboboxLabel>
              {offices.map((office) => (
                <ComboboxItem key={office.id} value={office}>
                  {office.name}
                </ComboboxItem>
              ))}
            </ComboboxGroup>
          </ComboboxList>
        </ComboboxContent>
      </Combobox>

      {/* Search Input Group + Filter Modal Icon Button */}
      <div className="flex items-center gap-2">
        <InputGroup className="h-9 bg-background flex-1">
          <InputGroupAddon align="inline-start">
            <Search className="size-4 text-muted-foreground" />
          </InputGroupAddon>
          <InputGroupInput
            type="text"
            placeholder="Cari nama atau alamat kost..."
            value={searchInput}
            onChange={(e) => onSearchInputChange(e.target.value)}
            className="text-xs"
          />
          {searchInput && (
            <InputGroupAddon align="inline-end">
              <InputGroupButton
                size="icon-xs"
                variant="ghost"
                onClick={onClearSearch}
                title="Hapus pencarian"
                aria-label="Hapus pencarian"
              >
                ✕
              </InputGroupButton>
            </InputGroupAddon>
          )}
        </InputGroup>

        {/* Sort Button */}
        <Button
          type="button"
          variant={isSorted ? "default" : "outline"}
          size="icon"
          onClick={onOpenSortDialog}
          className="size-9 shrink-0 relative cursor-pointer"
          title="Urutkan"
          aria-label="Urutkan"
        >
          <ArrowUpDown className="size-4" />
        </Button>

        {/* Filter Button */}
        <Button
          type="button"
          variant={activeFilterCount > 0 ? "default" : "outline"}
          size="icon"
          onClick={onOpenFilterDialog}
          className="size-9 shrink-0 relative cursor-pointer"
          title="Filter Lanjutan"
          aria-label="Filter Lanjutan"
        >
          <Filter className="size-4" />
          {activeFilterCount > 0 && (
            <span className="absolute -top-1 -right-1 flex size-4 items-center justify-center rounded-full bg-primary text-primary-foreground text-[9px] font-bold ring-2 ring-background">
              {activeFilterCount}
            </span>
          )}
        </Button>
      </div>

      {/* Active Filter Badges */}
      {hasActiveModifiers && (
        <div className="flex items-center gap-1.5 flex-wrap pt-0.5 text-[11px]">
          {isSorted && (
            <Badge
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={onRemoveSort}
            >
              <span>Urutan: {getSortLabel(sortBy, sortDirection)}</span>
              <span>✕</span>
            </Badge>
          )}
          {activeFilter.type !== "All" && (
            <Badge
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={onRemoveTypeFilter}
            >
              <span>Tipe: {activeFilter.type}</span>
              <span>✕</span>
            </Badge>
          )}
          {activeFilter.onlyAvailable && (
            <Badge
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={onRemoveOnlyAvailableFilter}
            >
              <span>Kamar Kosong</span>
              <span>✕</span>
            </Badge>
          )}
          {activeFilter.maxDistanceMeters != null && (
            <Badge
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={onRemoveMaxDistanceFilter}
            >
              <span>≤ {formatDistance(activeFilter.maxDistanceMeters)}</span>
              <span>✕</span>
            </Badge>
          )}
          {activeFilter.maxPrice != null && (
            <Badge
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={onRemoveMaxPriceFilter}
            >
              <span>≤ {formatPrice(activeFilter.maxPrice)}</span>
              <span>✕</span>
            </Badge>
          )}
          {activeFilter.facilities.map((facId) => (
            <Badge
              key={facId}
              variant="secondary"
              className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
              onClick={() => onRemoveFacilityFilter(facId)}
            >
              <span>{facilityMap[facId] ?? `Fasilitas #${facId}`}</span>
              <span>✕</span>
            </Badge>
          ))}

          <Button
            variant="ghost"
            size="sm"
            onClick={onResetFilters}
            className="h-5 px-1.5 text-[10px] text-muted-foreground hover:text-destructive ml-auto cursor-pointer"
          >
            Reset Semua
          </Button>
        </div>
      )}
    </SidebarHeader>
  );
}
