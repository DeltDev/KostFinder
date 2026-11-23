import type { OfficeResponseDto } from "@/api/types.gen";
import { LanguageToggle, ThemeToggle } from "@/components/layout";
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
import {
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import { Link } from "@tanstack/react-router";
import { ArrowUpDown, Filter, Search, X } from "lucide-react";
import type {
  KostExplorerFilterState,
  KostSortBy,
  KostSortDirection,
} from "./types";
import { formatDistance } from "./utils";
import { useIntl } from "react-intl";

type Intl = ReturnType<typeof useIntl>;

const getSortLabel = (
  intl: Intl,
  sortBy: KostSortBy,
  sortDirection: KostSortDirection
): string => {
  if (sortBy === "price") {
    return intl.formatMessage(
      sortDirection === "desc"
        ? publicKostMessages.sortPriceDesc
        : publicKostMessages.sortPriceAsc
    );
  }
  if (sortBy === "available") {
    return intl.formatMessage(publicKostMessages.sortAvailableDesc);
  }
  return intl.formatMessage(publicKostMessages.sortDistanceAsc);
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
  const intl = useIntl();
  const isSorted = sortBy !== "distance" || sortDirection !== "asc";
  const hasActiveModifiers = activeFilterCount > 0 || isSorted;

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };
  return (
    <SidebarHeader className="border-b bg-card/60 p-3 flex flex-col gap-2.5">
      {/* Brand & Quick Home Navigation */}
      <div className="flex items-center justify-between">
        <Link
          to="/"
          className="font-semibold text-base tracking-tight text-foreground hover:text-primary transition-colors cursor-pointer"
        >
          KostFinder
        </Link>

        <div className="flex items-center gap-1">
          <LanguageToggle />
          <ThemeToggle />
          <SidebarTrigger
            className="size-8 cursor-pointer text-muted-foreground hover:text-foreground"
            title={intl.formatMessage(
              publicKostMessages.sidebarCloseSidebarShortcut
            )}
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
            isLoadingOffices
              ? intl.formatMessage(publicKostMessages.sidebarOfficeLoading)
              : intl.formatMessage(publicKostMessages.sidebarOfficePlaceholder)
          }
        />
        <ComboboxContent>
          <ComboboxEmpty>
            {intl.formatMessage(publicKostMessages.sidebarOfficeNotFound)}
          </ComboboxEmpty>
          <ComboboxList>
            <ComboboxGroup>
              <ComboboxLabel>
                {intl.formatMessage(publicKostMessages.sidebarOfficeGroup)}
              </ComboboxLabel>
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
            placeholder={intl.formatMessage(
              publicKostMessages.sidebarSearchPlaceholder
            )}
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
                title={intl.formatMessage(publicKostMessages.filterClearSearch)}
                aria-label={intl.formatMessage(
                  publicKostMessages.filterClearSearch
                )}
              >
                <X className="size-3" />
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
          title={intl.formatMessage(publicKostMessages.sidebarSort)}
          aria-label={intl.formatMessage(publicKostMessages.sidebarSort)}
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
          title={intl.formatMessage(publicKostMessages.sidebarAdvancedFilter)}
          aria-label={intl.formatMessage(
            publicKostMessages.sidebarAdvancedFilter
          )}
        >
          <Filter className="size-4" />
          {activeFilterCount > 0 && (
            <span className="absolute -top-1 -right-1 flex size-4 items-center justify-center rounded-full bg-primary text-primary-foreground text-[9px] font-bold ring-2 ring-background">
              {activeFilterCount}
            </span>
          )}
        </Button>
      </div>

      {/* Active Filter Badges: a single scrollable row keeps the header compact */}
      {hasActiveModifiers && (
        <div className="flex items-center gap-2 min-w-0">
          <div className="no-scrollbar flex items-center gap-1.5 overflow-x-auto py-0.5 text-[11px]">
            {isSorted && (
              <Badge
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={onRemoveSort}
              >
                <span>
                  {intl.formatMessage(
                    publicKostValueMessages.sidebarSortBadge,
                    { sort: getSortLabel(intl, sortBy, sortDirection) }
                  )}
                </span>
                <X className="size-2.5" />
              </Badge>
            )}
            {activeFilter.type !== "All" && (
              <Badge
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={onRemoveTypeFilter}
              >
                <span>
                  {intl.formatMessage(
                    publicKostValueMessages.sidebarTypeBadge,
                    { type: activeFilter.type }
                  )}
                </span>
                <X className="size-2.5" />
              </Badge>
            )}
            {activeFilter.onlyAvailable && (
              <Badge
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={onRemoveOnlyAvailableFilter}
              >
                <span>
                  {intl.formatMessage(publicKostMessages.sidebarAvailableRooms)}
                </span>
                <X className="size-2.5" />
              </Badge>
            )}
            {activeFilter.maxDistanceMeters != null && (
              <Badge
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={onRemoveMaxDistanceFilter}
              >
                <span>≤ {formatDistance(activeFilter.maxDistanceMeters)}</span>
                <X className="size-2.5" />
              </Badge>
            )}
            {activeFilter.maxPrice != null && (
              <Badge
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={onRemoveMaxPriceFilter}
              >
                <span>≤ {formatPrice(activeFilter.maxPrice)}</span>
                <X className="size-2.5" />
              </Badge>
            )}
            {activeFilter.facilities.map((facId) => (
              <Badge
                key={facId}
                variant="secondary"
                className="shrink-0 gap-1 pr-1 whitespace-nowrap cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                onClick={() => onRemoveFacilityFilter(facId)}
              >
                <span>
                  {facilityMap[facId] ??
                    intl.formatMessage(
                      publicKostValueMessages.sidebarFacilityFallback,
                      { id: facId }
                    )}
                </span>
                <X className="size-2.5" />
              </Badge>
            ))}
          </div>

          <Button
            variant="ghost"
            size="sm"
            onClick={onResetFilters}
            className="shrink-0 h-6 px-1.5 text-[10px] text-muted-foreground hover:text-destructive cursor-pointer"
          >
            {intl.formatMessage(publicKostMessages.sidebarResetAll)}
          </Button>
        </div>
      )}
    </SidebarHeader>
  );
}
