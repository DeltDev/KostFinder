import {
  getApiFacilitiesAllOptions,
  getApiKostsByIdOptions,
  getApiOfficesOptions,
} from "@/api/@tanstack/react-query.gen";
import type { KostSummaryDto, OfficeResponseDto } from "@/api/types.gen";
import {
  KostExplorerMap,
  KostExplorerSidebarDetail,
  KostExplorerSidebarHeader,
  KostExplorerSidebarList,
  KostFilterDialog,
  KostSortDialog,
  useKostExplorerKosts,
  type KostExplorerFilterState,
  type KostSortBy,
  type KostSortDirection,
} from "@/components/kosts";
import { Button } from "@/components/ui/button";
import type { MapRef } from "@/components/ui/map";
import {
  Sidebar,
  SidebarProvider,
  SidebarRail,
  useSidebar,
} from "@/components/ui/sidebar";
import { publicKostValueMessages } from "@/i18n/messages/public-kosts";
import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { List } from "lucide-react";
import { useEffect, useMemo, useRef, useState, type CSSProperties } from "react";
import { useIntl } from "react-intl";
import { kostsSearchSchema } from "@/lib/route-search";

export type { KostsSearchParams } from "@/lib/route-search";

export const Route = createFileRoute("/_public/kosts/")({
  validateSearch: kostsSearchSchema,
  component: KostsMapExplorerPage,
});

function KostsMapExplorerPage() {
  return (
    <SidebarProvider
      defaultOpen={true}
      style={
        {
          "--sidebar-width": "480px",
        } as CSSProperties
      }
      className="h-screen min-h-0 w-full overflow-hidden flex flex-row relative bg-background"
    >
      <KostsExplorerContent />
    </SidebarProvider>
  );
}

function KostsExplorerContent() {
  const intl = useIntl();
  const { isMobile, setOpenMobile, open, toggleSidebar } = useSidebar();
  const searchParams = Route.useSearch();
  const navigate = Route.useNavigate();

  const mapRef = useRef<MapRef | null>(null);
  const mapContainerRef = useRef<HTMLDivElement | null>(null);

  // Synchronize active filter state from URL search parameters
  const activeFilter: KostExplorerFilterState = useMemo(
    () => ({
      search: searchParams.search ?? "",
      type: searchParams.type ?? "All",
      minPrice: searchParams.minPrice,
      maxPrice: searchParams.maxPrice,
      maxDistanceMeters: searchParams.maxDistance,
      onlyAvailable: searchParams.onlyAvailable ?? false,
      facilities: searchParams.facilities
        ? searchParams.facilities.split(",").filter(Boolean)
        : [],
      sortBy: searchParams.sortBy ?? "distance",
      sortDirection: searchParams.sortDirection ?? "asc",
    }),
    [searchParams],
  );

  const [searchInput, setSearchInput] = useState<string>(activeFilter.search);
  const [showFiltersModal, setShowFiltersModal] = useState(false);
  const [showSortModal, setShowSortModal] = useState(false);

  // Debounce search input by 300ms and sync to URL
  useEffect(() => {
    const timer = setTimeout(() => {
      const trimmed = searchInput.trim();
      if (trimmed !== (searchParams.search ?? "")) {
        navigate({
          search: (prev) => ({
            ...prev,
            search: trimmed || undefined,
          }),
          replace: true,
        });
      }
    }, 300);
    return () => clearTimeout(timer);
  }, [searchInput, searchParams.search, navigate]);

  // Sync search input if URL changes externally
  useEffect(() => {
    setSearchInput(searchParams.search ?? "");
  }, [searchParams.search]);

  // 1. Fetch Formulatrix Offices
  const { data: offices = [], isLoading: isLoadingOffices } = useQuery({
    ...getApiOfficesOptions(),
  });

  // Fetch specific kost directly if kostId is in URL to ensure availability
  const { data: directKostDetail, isLoading: isLoadingDirectKost } = useQuery({
    ...getApiKostsByIdOptions({ path: { id: searchParams.kostId! } }),
    enabled: !!searchParams.kostId,
  });

  const selectedOffice = useMemo<OfficeResponseDto | null>(() => {
    if (offices.length === 0) return null;
    if (searchParams.officeId) {
      const found = offices.find((o) => o.id === searchParams.officeId);
      if (found) return found;
    }
    // If a kost is specified in URL without explicit officeId, pick its closest office
    if (searchParams.kostId && directKostDetail?.officeDistances?.[0]?.officeId) {
      const nearestOfficeId = directKostDetail.officeDistances[0].officeId;
      const matched = offices.find((o) => o.id === nearestOfficeId);
      if (matched) return matched;
    }
    return offices[0];
  }, [offices, searchParams.officeId, searchParams.kostId, directKostDetail]);

  // Keep the resolved office in the URL so the initial selection is shareable.
  // Wait for the direct kost lookup first, otherwise the nearest office for
  // ?kostId=... would be replaced by the first office before it loads.
  useEffect(() => {
    if (!selectedOffice) return;
    if (searchParams.kostId && isLoadingDirectKost) return;
    if (searchParams.officeId === selectedOffice.id) return;

    navigate({
      search: (prev) => ({ ...prev, officeId: selectedOffice.id }),
      replace: true,
    });
  }, [
    selectedOffice,
    searchParams.officeId,
    searchParams.kostId,
    isLoadingDirectKost,
    navigate,
  ]);

  // 2. Fetch Master Facilities (for active filter badge labels)
  const { data: facilitiesData } = useQuery({
    ...getApiFacilitiesAllOptions(),
    staleTime: 10 * 60 * 1000,
  });

  const facilityMap = useMemo(() => {
    const map: Record<string, string> = {};
    facilitiesData?.forEach((f) => {
      if (f.id != null && f.name) {
        map[String(f.id)] = f.name;
      }
    });
    return map;
  }, [facilitiesData]);

  // Fetch Live Kosts Catalog, one page at a time as the sidebar scrolls.
  const {
    kosts: pagedKosts,
    totalCount,
    isLoading: isLoadingKosts,
    isError: isErrorKosts,
    isFetchingNextPage: isFetchingNextKosts,
    hasNextPage: hasMoreKosts,
    fetchNextPage: fetchNextKosts,
    refetch: refetchKosts,
  } = useKostExplorerKosts({
    OfficeId: selectedOffice?.id,
    SearchTerm: activeFilter.search.trim() || undefined,
    Type: activeFilter.type !== "All" ? activeFilter.type : undefined,
    MinPrice: activeFilter.minPrice,
    MaxPrice: activeFilter.maxPrice,
    MaxDistanceKm:
      activeFilter.maxDistanceMeters != null
        ? Math.ceil(activeFilter.maxDistanceMeters / 1000)
        : undefined,
    FacilityIds:
      activeFilter.facilities.length > 0
        ? activeFilter.facilities.join(",")
        : undefined,
    AvailableOnly: activeFilter.onlyAvailable ? true : undefined,
    SortBy:
      activeFilter.sortBy !== "available" ? activeFilter.sortBy : undefined,
    SortDirection:
      activeFilter.sortBy !== "available"
        ? activeFilter.sortDirection
        : undefined,
  });

  // Client-side sort fallback for "available" (rooms available)
  const kostList = useMemo(() => {
    if (activeFilter.sortBy === "available") {
      return [...pagedKosts].sort((a, b) =>
        activeFilter.sortDirection === "asc"
          ? (a.availableRooms ?? 0) - (b.availableRooms ?? 0)
          : (b.availableRooms ?? 0) - (a.availableRooms ?? 0),
      );
    }
    return pagedKosts;
  }, [pagedKosts, activeFilter.sortBy, activeFilter.sortDirection]);

  // Reset the sidebar scroll position whenever the catalog query changes.
  const listResetKey = JSON.stringify({
    officeId: selectedOffice?.id,
    ...activeFilter,
  });

  // Selected kost derived from URL search parameter (e.g. ?kostId=...)
  const selectedKost = useMemo<KostSummaryDto | null>(() => {
    if (!searchParams.kostId) return null;
    const found = kostList.find((k) => k.id === searchParams.kostId);
    if (found) return found;
    if (directKostDetail && directKostDetail.id === searchParams.kostId) {
      const nearestOffice = directKostDetail.officeDistances?.[0];
      return {
        id: directKostDetail.id,
        name: directKostDetail.name,
        type: directKostDetail.type,
        address: directKostDetail.address,
        latitude: directKostDetail.latitude,
        longitude: directKostDetail.longitude,
        basePriceMonthly: directKostDetail.basePriceMonthly,
        primaryThumbnailUrl:
          directKostDetail.images?.[0]?.thumbnailPath ?? "",
        availableRooms:
          directKostDetail.rooms?.reduce(
            (sum, r) => sum + (r.availableRooms ?? 0),
            0,
          ) ?? 0,
        isAvailable:
          (directKostDetail.rooms?.reduce(
            (sum, r) => sum + (r.availableRooms ?? 0),
            0,
          ) ?? 0) > 0,
        officeId: nearestOffice?.officeId,
        officeName: nearestOffice?.officeName,
        distanceToOfficeMeters: nearestOffice?.distanceMeters,
      };
    }
    return null;
  }, [kostList, searchParams.kostId, directKostDetail]);

  // Center camera and fit bounds when selected kost changes
  useEffect(() => {
    if (
      selectedKost &&
      selectedOffice?.longitude != null &&
      selectedOffice?.latitude != null &&
      mapRef.current &&
      selectedKost.longitude != null &&
      selectedKost.latitude != null
    ) {
      const minLng = Math.min(selectedOffice.longitude, selectedKost.longitude);
      const maxLng = Math.max(selectedOffice.longitude, selectedKost.longitude);
      const minLat = Math.min(selectedOffice.latitude, selectedKost.latitude);
      const maxLat = Math.max(selectedOffice.latitude, selectedKost.latitude);

      if (
        Math.abs(maxLng - minLng) < 0.0001 &&
        Math.abs(maxLat - minLat) < 0.0001
      ) {
        mapRef.current.flyTo({
          center: [selectedKost.longitude, selectedKost.latitude],
          zoom: 15.5,
          duration: 800,
        });
      } else {
        mapRef.current.fitBounds(
          [
            [minLng, minLat],
            [maxLng, maxLat],
          ],
          {
            padding: { top: 120, bottom: 120, left: 100, right: 100 },
            maxZoom: 16,
            duration: 800,
          },
        );
      }
    }
  }, [selectedKost, selectedOffice]);

  useEffect(() => {
    if (!mapContainerRef.current) return;
    const resizeObserver = new ResizeObserver(() => {
      mapRef.current?.resize();
    });
    resizeObserver.observe(mapContainerRef.current);
    return () => resizeObserver.disconnect();
  }, []);

  useEffect(() => {
    const timer = setTimeout(() => {
      mapRef.current?.resize();
    }, 220);
    return () => clearTimeout(timer);
  }, [open]);

  const activeFilterCount = useMemo(() => {
    let count = 0;
    if (activeFilter.type !== "All") count++;
    if (activeFilter.onlyAvailable) count++;
    if (activeFilter.maxDistanceMeters != null) count++;
    if (activeFilter.maxPrice != null) count++;
    if (activeFilter.facilities.length > 0)
      count += activeFilter.facilities.length;
    return count;
  }, [activeFilter]);

  const handleApplySort = (
    newSortBy: KostSortBy,
    newSortDirection: KostSortDirection,
  ) => {
    const isDefault = newSortBy === "distance" && newSortDirection === "asc";
    navigate({
      search: (prev) => ({
        ...prev,
        sortBy: isDefault ? undefined : newSortBy,
        sortDirection: isDefault ? undefined : newSortDirection,
      }),
      replace: true,
    });
  };

  const handleOfficeChange = (office: OfficeResponseDto | null) => {
    if (!office) return;
    navigate({
      search: (prev) => ({
        ...prev,
        officeId: office.id,
        kostId: undefined,
        tab: undefined,
      }),
      replace: true,
    });
    if (office.longitude != null && office.latitude != null) {
      mapRef.current?.flyTo({
        center: [office.longitude, office.latitude],
        zoom: 14,
        duration: 800,
      });
    }
  };

  const handleApplyFilter = (newFilter: KostExplorerFilterState) => {
    navigate({
      search: (prev) => ({
        ...prev,
        type:
          newFilter.type === "All" || newFilter.type === "Unknown"
            ? undefined
            : newFilter.type,
        minPrice: newFilter.minPrice,
        maxPrice: newFilter.maxPrice,
        maxDistance: newFilter.maxDistanceMeters,
        onlyAvailable: newFilter.onlyAvailable ? true : undefined,
        facilities:
          newFilter.facilities.length > 0
            ? newFilter.facilities.join(",")
            : undefined,
      }),
      replace: true,
    });
  };

  const handleRemoveFacility = (facId: string) => {
    const nextFacilities = activeFilter.facilities.filter((f) => f !== facId);
    navigate({
      search: (prev) => ({
        ...prev,
        facilities:
          nextFacilities.length > 0 ? nextFacilities.join(",") : undefined,
      }),
      replace: true,
    });
  };

  const handleResetFilter = () => {
    navigate({
      search: (prev) => ({
        officeId: prev.officeId,
      }),
      replace: true,
    });
    setSearchInput("");
  };

  const handleSelectKost = (kost: KostSummaryDto | null) => {
    navigate({
      search: (prev) => ({
        ...prev,
        kostId: kost?.id ?? undefined,
        tab: undefined,
      }),
    });
    if (isMobile && kost) {
      setOpenMobile(false);
    }
  };

  const handleTabChange = (tab: "rooms" | "reviews") => {
    navigate({
      search: (prev) => ({
        ...prev,
        tab: tab === "rooms" ? undefined : tab,
      }),
      replace: true,
    });
  };

  return (
    <>
      {/* SHADCN SIDEBAR: Kost Search & List */}
      <Sidebar
        collapsible="offcanvas"
        className="top-0 bottom-0 h-screen border-r bg-background z-20"
      >
        {selectedKost ? (
          <KostExplorerSidebarDetail
            kost={selectedKost}
            selectedOffice={selectedOffice}
            distanceMeters={selectedKost.distanceToOfficeMeters ?? 0}
            activeTab={searchParams.tab ?? "rooms"}
            onTabChange={handleTabChange}
            onBack={() => handleSelectKost(null)}
          />
        ) : (
          <>
            <KostExplorerSidebarHeader
              offices={offices}
              isLoadingOffices={isLoadingOffices}
              selectedOffice={selectedOffice}
              onOfficeChange={handleOfficeChange}
              searchInput={searchInput}
              onSearchInputChange={setSearchInput}
              onClearSearch={() => {
                setSearchInput("");
                navigate({
                  search: (prev) => ({ ...prev, search: undefined }),
                  replace: true,
                });
              }}
              activeFilter={activeFilter}
              activeFilterCount={activeFilterCount}
              facilityMap={facilityMap}
              onOpenSortDialog={() => setShowSortModal(true)}
              onOpenFilterDialog={() => setShowFiltersModal(true)}
              sortBy={activeFilter.sortBy}
              sortDirection={activeFilter.sortDirection}
              onRemoveSort={() => handleApplySort("distance", "asc")}
              onRemoveTypeFilter={() =>
                navigate({
                  search: (prev) => ({ ...prev, type: undefined }),
                  replace: true,
                })
              }
              onRemoveOnlyAvailableFilter={() =>
                navigate({
                  search: (prev) => ({ ...prev, onlyAvailable: undefined }),
                  replace: true,
                })
              }
              onRemoveMaxDistanceFilter={() =>
                navigate({
                  search: (prev) => ({ ...prev, maxDistance: undefined }),
                  replace: true,
                })
              }
              onRemoveMaxPriceFilter={() =>
                navigate({
                  search: (prev) => ({ ...prev, maxPrice: undefined }),
                  replace: true,
                })
              }
              onRemoveFacilityFilter={handleRemoveFacility}
              onResetFilters={handleResetFilter}
            />

            <KostExplorerSidebarList
              kosts={kostList}
              totalCount={totalCount}
              isLoading={isLoadingKosts}
              isError={isErrorKosts}
              hasNextPage={hasMoreKosts}
              isFetchingNextPage={isFetchingNextKosts}
              onLoadMore={() => fetchNextKosts()}
              resetScrollKey={listResetKey}
              selectedKost={selectedKost}
              selectedOffice={selectedOffice}
              onSelectKost={handleSelectKost}
              onRetry={() => refetchKosts()}
              onResetFilters={handleResetFilter}
            />
          </>
        )}

        <SidebarRail />
      </Sidebar>

      {/* MAIN INSET: Full Interactive Map with mapcn */}
      <KostExplorerMap
        mapRef={mapRef}
        mapContainerRef={mapContainerRef}
        offices={offices}
        kosts={kostList}
        selectedOffice={selectedOffice}
        selectedKost={selectedKost}
        isSidebarOpen={open}
        onToggleSidebar={toggleSidebar}
        onSelectOffice={handleOfficeChange}
        onSelectKost={handleSelectKost}
        onClearSelectedKost={() => handleSelectKost(null)}
      />

      {/* Mobile Floating Button to open kost list Sheet */}
      <div className="md:hidden fixed bottom-6 left-1/2 -translate-x-1/2 z-40">
        <Button
          size="default"
          onClick={() => setOpenMobile(true)}
          className="shadow-xl bg-foreground text-background hover:bg-foreground/90 font-medium text-xs px-4 py-2 gap-2 cursor-pointer"
        >
          <List className="size-4" />
          <span>
            {intl.formatMessage(publicKostValueMessages.mobileListButton, {
              count: kostList.length,
            })}
          </span>
        </Button>
      </div>

      {/* Advanced Filter Modal Component */}
      <KostFilterDialog
        open={showFiltersModal}
        onOpenChange={setShowFiltersModal}
        filter={activeFilter}
        onApply={handleApplyFilter}
        selectedOffice={selectedOffice}
      />

      {/* Sorting Modal Component */}
      <KostSortDialog
        open={showSortModal}
        onOpenChange={setShowSortModal}
        sortBy={activeFilter.sortBy}
        sortDirection={activeFilter.sortDirection}
        onApply={handleApplySort}
      />
    </>
  );
}
