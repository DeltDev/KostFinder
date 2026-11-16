import {
  calculateDistanceMeters,
  KostFilterDialog,
  MOCK_KOSTS,
  type KostExplorerFilterState,
  type KostItem,
} from "@/components/kosts";
import { getApiOfficesOptions } from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
import { useQuery } from "@tanstack/react-query";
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
import {
  Map,
  MapControls,
  MapMarker,
  MapRoute,
  MarkerContent,
  MarkerPopup,
  type MapRef,
} from "@/components/ui/map";
import {
  Sidebar,
  SidebarContent,
  SidebarHeader,
  SidebarInset,
  SidebarProvider,
  SidebarRail,
  SidebarTrigger,
  useSidebar,
} from "@/components/ui/sidebar";
import { createFileRoute } from "@tanstack/react-router";
import {
  Building2,
  Compass,
  ExternalLink,
  List,
  MapPin,
  MessageCircle,
  PanelLeft,
  RotateCcw,
  Search,
  SlidersHorizontal,
} from "lucide-react";
import { useEffect, useMemo, useRef, useState } from "react";

export const Route = createFileRoute("/_public/kosts/")({
  component: KostsMapExplorerPage,
});

const INITIAL_FILTER: KostExplorerFilterState = {
  search: "",
  type: "ALL",
  minPrice: 0,
  maxPrice: 3000000,
  maxDistanceMeters: 5000,
  onlyAvailable: false,
  facilities: [],
  sortBy: "distance-asc",
};

interface OfficeOption {
  value: string;
  label: string;
  city: string;
  address: string;
}

function KostsMapExplorerPage() {
  return (
    <SidebarProvider
      defaultOpen={true}
      style={
        {
          "--sidebar-width": "480px",
        } as React.CSSProperties
      }
      className="h-[calc(100vh-3.5rem)] min-h-0 w-full overflow-hidden flex flex-row relative bg-background"
    >
      <KostsExplorerContent />
    </SidebarProvider>
  );
}

function KostsExplorerContent() {
  const { isMobile, setOpenMobile, open, toggleSidebar } = useSidebar();
  const mapRef = useRef<MapRef | null>(null);
  const mapContainerRef = useRef<HTMLDivElement | null>(null);
  const [filter, setFilter] = useState<KostExplorerFilterState>(INITIAL_FILTER);
  const [selectedKost, setSelectedKost] = useState<KostItem | null>(null);
  const [showFiltersModal, setShowFiltersModal] = useState(false);

  const { data: offices = [], isLoading: isLoadingOffices } = useQuery({
    ...getApiOfficesOptions(),
  });
  const [selectedOfficeId, setSelectedOfficeId] = useState<string | null>(null);

  const selectedOffice = useMemo<OfficeResponseDto | null>(() => {
    if (offices.length === 0) return null;
    if (selectedOfficeId) {
      const found = offices.find((o) => o.id === selectedOfficeId);
      if (found) return found;
    }
    return offices[0];
  }, [offices, selectedOfficeId]);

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
    if (filter.type !== "ALL") count++;
    if (filter.onlyAvailable) count++;
    if (filter.maxDistanceMeters < 5000) count++;
    if (filter.maxPrice < 3000000) count++;
    if (filter.facilities.length > 0) count += filter.facilities.length;
    if (filter.sortBy !== "distance-asc") count++;
    return count;
  }, [filter]);

  const officeOptions = useMemo<OfficeOption[]>(
    () =>
      offices.map((office) => ({
        value: office.id,
        label: office.name,
        city: office.city,
        address: office.address,
      })),
    [offices]
  );

  const selectedOfficeOption = useMemo(
    () =>
      officeOptions.find((opt) => opt.value === selectedOffice?.id) ??
      officeOptions[0] ??
      null,
    [selectedOffice?.id, officeOptions]
  );

  const handleOfficeChange = (option: OfficeOption | null) => {
    if (!option) return;
    const office = offices.find((o) => o.id === option.value);
    if (office) {
      setSelectedOfficeId(office.id);
      setSelectedKost(null);
      mapRef.current?.flyTo({
        center: [office.longitude, office.latitude],
        zoom: 14,
        duration: 800,
      });
    }
  };

  const formatDistance = (meters: number) => {
    if (meters >= 1000) {
      return `${(meters / 1000).toFixed(1)} km`;
    }
    return `${meters} m`;
  };

  // Filter & sort logic relative to selectedOffice
  const filteredKosts = useMemo(() => {
    return MOCK_KOSTS.map((kost) => {
      const distanceMeters = selectedOffice
        ? calculateDistanceMeters(
            selectedOffice.latitude,
            selectedOffice.longitude,
            kost.latitude,
            kost.longitude
          )
        : 0;
      return {
        ...kost,
        distanceMeters,
      };
    })
      .filter((kost) => {
        // Search text
        if (filter.search.trim()) {
          const query = filter.search.toLowerCase().trim();
          const matchesName = kost.name.toLowerCase().includes(query);
          const matchesArea = kost.area.toLowerCase().includes(query);
          const matchesAddress = kost.address.toLowerCase().includes(query);
          const matchesFacility = kost.facilities.some((f) =>
            f.toLowerCase().includes(query),
          );
          if (
            !matchesName &&
            !matchesArea &&
            !matchesAddress &&
            !matchesFacility
          ) {
            return false;
          }
        }

        // Gender / Type
        if (filter.type !== "ALL" && kost.type !== filter.type) {
          return false;
        }

        // Max Distance relative to selected office
        if (selectedOffice && kost.distanceMeters > filter.maxDistanceMeters) {
          return false;
        }

        // Price range
        if (
          kost.basePriceMonthly < filter.minPrice ||
          kost.basePriceMonthly > filter.maxPrice
        ) {
          return false;
        }

        // Only available rooms
        if (filter.onlyAvailable && kost.availableRooms <= 0) {
          return false;
        }

        // Required Facilities
        if (filter.facilities.length > 0) {
          const hasAllFacilities = filter.facilities.every((reqFac) =>
            kost.facilities.includes(reqFac),
          );
          if (!hasAllFacilities) return false;
        }

        return true;
      })
      .sort((a, b) => {
        switch (filter.sortBy) {
          case "distance-asc":
            return a.distanceMeters - b.distanceMeters;
          case "price-asc":
            return a.basePriceMonthly - b.basePriceMonthly;
          case "price-desc":
            return b.basePriceMonthly - a.basePriceMonthly;
          case "available-desc":
            return b.availableRooms - a.availableRooms;
          default:
            return 0;
        }
      });
  }, [filter, selectedOffice]);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const routeCoordinates: [number, number][] = useMemo(() => {
    if (!selectedKost || !selectedOffice) return [];
    return [
      [selectedOffice.longitude, selectedOffice.latitude],
      [selectedKost.longitude, selectedKost.latitude],
    ];
  }, [selectedOffice, selectedKost]);

  const handleSelectKost = (kost: KostItem | null) => {
    setSelectedKost(kost);
    if (isMobile) {
      setOpenMobile(false);
    }
    if (kost && selectedOffice && mapRef.current) {
      const minLng = Math.min(selectedOffice.longitude, kost.longitude);
      const maxLng = Math.max(selectedOffice.longitude, kost.longitude);
      const minLat = Math.min(selectedOffice.latitude, kost.latitude);
      const maxLat = Math.max(selectedOffice.latitude, kost.latitude);

      if (
        Math.abs(maxLng - minLng) < 0.0001 &&
        Math.abs(maxLat - minLat) < 0.0001
      ) {
        mapRef.current.flyTo({
          center: [kost.longitude, kost.latitude],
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
          }
        );
      }
    }
  };

  const handleResetFilter = () => {
    setFilter(INITIAL_FILTER);
  };

  return (
    <>
      {/* SHADCN SIDEBAR: Kost Search & List */}
      <Sidebar
        collapsible="offcanvas"
        className="top-14 bottom-0 h-[calc(100vh-3.5rem)] border-r bg-background z-20"
      >
        {/* Header / Search Controls */}
        <SidebarHeader className="border-b bg-card/60 p-4 space-y-3">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <h1 className="text-sm font-semibold text-foreground">
                Daftar Hunian Kost
              </h1>
              <span className="text-xs text-muted-foreground">
                <strong className="text-foreground font-semibold">
                  {filteredKosts.length}
                </strong>{" "}
                kost
              </span>
            </div>

            <SidebarTrigger
              className="size-8 cursor-pointer text-muted-foreground hover:text-foreground"
              title="Tutup Sidebar (Ctrl+B)"
            />
          </div>

          {/* Office Reference Combobox */}
          <Combobox
            items={officeOptions}
            value={selectedOfficeOption}
            onValueChange={handleOfficeChange}
            itemToStringLabel={(item) => item?.label ?? ""}
            isItemEqualToValue={(a, b) => a?.value === b?.value}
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
                  {officeOptions.map((item) => (
                    <ComboboxItem key={item.value} value={item}>
                      {item.label}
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
                placeholder="Cari nama kost, fasilitas, atau jalan..."
                value={filter.search}
                onChange={(e) =>
                  setFilter((prev) => ({ ...prev, search: e.target.value }))
                }
                className="text-xs"
              />
              {filter.search && (
                <InputGroupAddon align="inline-end">
                  <InputGroupButton
                    size="icon-xs"
                    variant="ghost"
                    onClick={() => setFilter((prev) => ({ ...prev, search: "" }))}
                    title="Hapus pencarian"
                    aria-label="Hapus pencarian"
                  >
                    ✕
                  </InputGroupButton>
                </InputGroupAddon>
              )}
            </InputGroup>

            <Button
              type="button"
              variant={activeFilterCount > 0 ? "default" : "outline"}
              size="icon"
              onClick={() => setShowFiltersModal(true)}
              className="size-9 shrink-0 relative cursor-pointer"
              title="Filter Lanjutan"
              aria-label="Filter Lanjutan"
            >
              <SlidersHorizontal className="size-4" />
              {activeFilterCount > 0 && (
                <span className="absolute -top-1 -right-1 flex size-4 items-center justify-center rounded-full bg-primary text-primary-foreground text-[9px] font-bold ring-2 ring-background">
                  {activeFilterCount}
                </span>
              )}
            </Button>
          </div>

          {/* Active Filter Badges */}
          {activeFilterCount > 0 && (
            <div className="flex items-center gap-1.5 flex-wrap pt-0.5 text-[11px]">
              {filter.type !== "ALL" && (
                <Badge
                  variant="secondary"
                  className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                  onClick={() => setFilter((prev) => ({ ...prev, type: "ALL" }))}
                >
                  <span>Tipe: {filter.type}</span>
                  <span>✕</span>
                </Badge>
              )}
              {filter.onlyAvailable && (
                <Badge
                  variant="secondary"
                  className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                  onClick={() =>
                    setFilter((prev) => ({ ...prev, onlyAvailable: false }))
                  }
                >
                  <span>Kamar Kosong</span>
                  <span>✕</span>
                </Badge>
              )}
              {filter.maxDistanceMeters < 5000 && (
                <Badge
                  variant="secondary"
                  className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                  onClick={() =>
                    setFilter((prev) => ({ ...prev, maxDistanceMeters: 5000 }))
                  }
                >
                  <span>≤ {formatDistance(filter.maxDistanceMeters)}</span>
                  <span>✕</span>
                </Badge>
              )}
              {filter.maxPrice < 3000000 && (
                <Badge
                  variant="secondary"
                  className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                  onClick={() =>
                    setFilter((prev) => ({ ...prev, maxPrice: 3000000 }))
                  }
                >
                  <span>≤ {formatPrice(filter.maxPrice)}</span>
                  <span>✕</span>
                </Badge>
              )}
              {filter.facilities.map((fac) => (
                <Badge
                  key={fac}
                  variant="secondary"
                  className="gap-1 pr-1 cursor-pointer hover:bg-destructive/10 hover:text-destructive transition-colors text-[10px]"
                  onClick={() =>
                    setFilter((prev) => ({
                      ...prev,
                      facilities: prev.facilities.filter((f) => f !== fac),
                    }))
                  }
                >
                  <span>{fac}</span>
                  <span>✕</span>
                </Badge>
              ))}

              <Button
                variant="ghost"
                size="sm"
                onClick={handleResetFilter}
                className="h-5 px-1.5 text-[10px] text-muted-foreground hover:text-destructive ml-auto cursor-pointer"
              >
                Reset Semua
              </Button>
            </div>
          )}
        </SidebarHeader>

        {/* Kost Items Scroll List */}
        <SidebarContent className="flex-1 overflow-y-auto p-3 flex flex-col gap-2.5">
          {filteredKosts.length === 0 ? (
            <div className="flex flex-col items-center justify-center h-64 text-center p-6 space-y-3">
              <div className="flex size-12 items-center justify-center rounded-2xl bg-muted text-muted-foreground">
                <Search className="size-6" />
              </div>
              <div className="space-y-1">
                <h4 className="font-semibold text-sm text-foreground">
                  Tidak ada kost yang cocok
                </h4>
                <p className="text-xs text-muted-foreground max-w-xs">
                  Coba ubah kata kunci pencarian atau sesuaikan pilihan filter
                  tipe kost Anda.
                </p>
              </div>
              <Button variant="outline" size="sm" onClick={handleResetFilter}>
                Reset Semua Filter
              </Button>
            </div>
          ) : (
            filteredKosts.map((kost) => {
              const isSelected = selectedKost?.id === kost.id;
              return (
                <div
                  key={kost.id}
                  onClick={() => handleSelectKost(kost)}
                  className="cursor-pointer group transition-all"
                >
                  <div
                    className={`p-3 rounded-2xl border transition-all ${
                      isSelected
                        ? "border-primary bg-primary/5 shadow-xs ring-1 ring-primary"
                        : "border-border/60 bg-card hover:border-foreground/20 hover:bg-muted/20"
                    }`}
                  >
                    <div className="flex gap-3.5">
                      {/* Image Thumbnail */}
                      <div className="relative size-24 sm:size-28 rounded-xl overflow-hidden shrink-0 bg-muted">
                        <img
                          src={kost.primaryImage}
                          alt={kost.name}
                          className="h-full w-full object-cover group-hover:scale-105 transition-transform duration-300"
                          loading="lazy"
                        />
                        <div className="absolute top-1.5 left-1.5">
                          <span className="bg-background/90 text-foreground border border-border/50 text-[10px] font-semibold px-1.5 py-0.5 rounded shadow-2xs backdrop-blur-md">
                            {kost.type === "Male"
                              ? "Putra"
                              : kost.type === "Female"
                                ? "Putri"
                                : "Campur"}
                          </span>
                        </div>
                      </div>

                      {/* Content Details */}
                      <div className="flex flex-col justify-between flex-1 min-w-0">
                        <div className="space-y-1">
                          <div className="flex items-start justify-between gap-1">
                            <h3 className="font-semibold text-sm text-foreground truncate group-hover:text-primary transition-colors">
                              {kost.name}
                            </h3>
                          </div>

                          <div className="flex items-center gap-1 text-xs text-muted-foreground">
                            <Compass className="size-3 text-muted-foreground shrink-0" />
                            <span className="truncate">
                              {selectedOffice
                                ? `${formatDistance(kost.distanceMeters)} ke ${selectedOffice.name}`
                                : "-"}
                            </span>
                          </div>

                          <p className="text-[11px] text-muted-foreground truncate">
                            {kost.address}
                          </p>
                        </div>

                        <div className="pt-2 flex items-end justify-between gap-2 border-t border-border/40 mt-2">
                          <div>
                            <span className="text-xs font-bold text-foreground">
                              {formatPrice(kost.basePriceMonthly)}
                            </span>
                            <span className="text-[10px] text-muted-foreground ml-1">
                              / bln
                            </span>
                          </div>

                          <div className="flex items-center gap-2">
                            <span className="text-[11px] font-medium text-muted-foreground">
                              {kost.availableRooms > 0
                                ? `${kost.availableRooms} kamar kosong`
                                : "Penuh"}
                            </span>

                            <Button
                              size="sm"
                              variant="outline"
                              className="h-7 text-xs px-2 gap-1"
                              onClick={(e) => {
                                e.stopPropagation();
                                const msg = encodeURIComponent(
                                  `Halo, saya ingin menanyakan info kamar di ${kost.name} dari Formulatrix Kost Finder.`,
                                );
                                window.open(
                                  `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                                  "_blank",
                                );
                              }}
                            >
                              <MessageCircle className="size-3" />
                              <span>WA</span>
                            </Button>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              );
            })
          )}
        </SidebarContent>

        {/* Edge rail for dragging / clicking */}
        <SidebarRail />
      </Sidebar>

      {/* MAIN INSET: Full Interactive Map with mapcn */}
      <SidebarInset className="relative flex-1 h-full overflow-hidden bg-muted/20">
        <div
          ref={mapContainerRef}
          className="relative w-full h-full overflow-hidden"
        >
          {/* Floating Top Control Bar */}
          <div className="absolute top-4 left-4 z-20 flex items-center gap-2 max-w-[calc(100%-2rem)] pointer-events-auto flex-wrap">
            {/* Quick Toggle Button for Sidebar */}
            <Button
              size="sm"
              variant="outline"
              onClick={toggleSidebar}
              className="h-8 text-xs px-2.5 gap-1.5 shadow-md bg-background/95 backdrop-blur-md hover:bg-background cursor-pointer"
              title={
                open
                  ? "Sembunyikan Daftar Kost (Ctrl+B)"
                  : "Buka Daftar Kost (Ctrl+B)"
              }
              aria-label={
                open ? "Sembunyikan Daftar Kost" : "Buka Daftar Kost"
              }
            >
              <PanelLeft className="size-3.5 text-primary" />
              <span>
                {open ? "Tutup Panel" : `Daftar Kost (${filteredKosts.length})`}
              </span>
            </Button>

            <div className="flex items-center gap-2 rounded-lg border bg-background/95 px-3 py-1.5 shadow-md backdrop-blur-md text-xs">
              <span className="font-semibold text-foreground flex items-center gap-1.5">
                <MapPin className="size-3.5 text-primary" />
                <span>Peta Kost</span>
              </span>
              <span className="text-muted-foreground">•</span>
              <span className="text-muted-foreground">
                {filteredKosts.length} kost aktif
              </span>
              {selectedOffice && (
                <>
                  <span className="text-muted-foreground hidden sm:inline">•</span>
                  <span className="hidden sm:inline-flex items-center gap-1 text-foreground font-medium">
                    <Building2 className="size-3 text-primary" />
                    <span className="truncate max-w-[200px]">{selectedOffice.name}</span>
                  </span>
                </>
              )}
            </div>

            {selectedKost && (
              <div className="flex items-center gap-1.5 rounded-lg border border-primary/40 bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs">
                <span className="size-2 rounded-full bg-primary animate-pulse" />
                <span className="text-foreground font-medium truncate max-w-[160px] sm:max-w-xs">
                  Rute: <strong>{selectedKost.name}</strong> ({formatDistance(selectedKost.distanceMeters)})
                </span>
                <button
                  type="button"
                  onClick={() => setSelectedKost(null)}
                  className="ml-1 text-muted-foreground hover:text-destructive cursor-pointer text-xs font-bold"
                  title="Hapus Rute"
                  aria-label="Hapus Rute"
                >
                  ✕
                </button>
              </div>
            )}

            <Button
              size="sm"
              variant="outline"
              disabled={!selectedOffice}
              onClick={() => {
                if (!selectedOffice) return;
                setSelectedKost(null);
                mapRef.current?.flyTo({
                  center: [
                    selectedOffice.longitude,
                    selectedOffice.latitude,
                  ],
                  zoom: 14,
                  duration: 700,
                });
              }}
              className="h-8 text-xs px-2.5 gap-1.5 shadow-md bg-background/95 backdrop-blur-md hover:bg-background cursor-pointer"
              title={
                selectedOffice
                  ? `Pusatkan ke ${selectedOffice.name}`
                  : "Pusatkan ke Kantor"
              }
            >
              <RotateCcw className="size-3" />
              <span className="hidden sm:inline">Pusatkan ke Kantor</span>
            </Button>

            {selectedOffice && (
              <a
                href={`https://www.google.com/maps/search/?api=1&query=${selectedOffice.latitude},${selectedOffice.longitude}`}
                target="_blank"
                rel="noopener noreferrer"
                className="hidden xl:inline-flex items-center gap-1 rounded-lg border bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs font-medium text-muted-foreground hover:text-foreground transition-colors cursor-pointer"
              >
                <ExternalLink className="size-3" />
                <span>Buka di Google Maps</span>
              </a>
            )}
          </div>

          {/* mapcn Map Component */}
          <Map
            ref={mapRef}
            center={[
              selectedOffice?.longitude ?? 110.5186,
              selectedOffice?.latitude ?? -7.3482,
            ]}
            zoom={14}
            className="h-full w-full"
          >
            <MapControls
              position="top-right"
              showZoom
              showCompass
              showFullscreen
              showLocate
            />

            {/* Direct Route Line between Selected Kost and Selected Office */}
            {routeCoordinates.length === 2 && (
              <MapRoute
                id="selected-kost-direct-route"
                coordinates={routeCoordinates}
                color="#2563eb"
                width={3.5}
                opacity={0.9}
                dashArray={[3, 2]}
              />
            )}

          {/* Formulatrix Offices Markers */}
          {offices.map((office) => {
            const isSelectedOffice = office.id === selectedOffice?.id;
            return (
              <MapMarker
                key={office.id}
                longitude={office.longitude}
                latitude={office.latitude}
                onClick={() => {
                  setSelectedOfficeId(office.id);
                  setSelectedKost(null);
                  mapRef.current?.flyTo({
                    center: [office.longitude, office.latitude],
                    zoom: 15,
                    duration: 700,
                  });
                }}
              >
                <MarkerContent>
                  <div
                    className={`flex items-center gap-1.5 rounded-full px-3 py-1.5 text-xs font-bold shadow-xl ring-2 cursor-pointer select-none transition-all ${
                      isSelectedOffice
                        ? "bg-primary text-primary-foreground ring-background scale-110 z-30"
                        : "bg-background/95 text-foreground border border-border ring-border hover:scale-105"
                    }`}
                  >
                    <Building2 className="size-3.5 shrink-0" />
                    <span className="truncate max-w-[160px]">{office.name}</span>
                  </div>
                </MarkerContent>
                <MarkerPopup className="w-64 max-w-none space-y-1.5 rounded-2xl shadow-xl">
                  <div className="font-bold text-xs text-primary flex items-center gap-1.5">
                    <Building2 className="size-4 shrink-0" />
                    <span>{office.name}</span>
                  </div>
                  <div className="text-[11px] text-muted-foreground leading-relaxed">
                    {office.address}
                  </div>
                  <div className="text-[10px] text-muted-foreground pt-1.5 border-t border-border/50">
                    {isSelectedOffice
                      ? "Kantor terpilih untuk perhitungan jarak hunian"
                      : "Klik untuk memilih kantor ini"}
                  </div>
                </MarkerPopup>
              </MapMarker>
            );
          })}

          {/* Kost Markers */}
          {filteredKosts.map((kost) => {
            const isSelected = selectedKost?.id === kost.id;
            return (
              <MapMarker
                key={kost.id}
                longitude={kost.longitude}
                latitude={kost.latitude}
                onClick={() => handleSelectKost(kost)}
              >
                <MarkerContent>
                  <button
                    type="button"
                    className={`flex items-center gap-1 rounded-full px-2.5 py-1 text-xs font-bold transition-all shadow-md cursor-pointer ${
                      isSelected
                        ? "bg-foreground text-background ring-2 ring-primary scale-110 z-30"
                        : "bg-background/95 text-foreground border border-border/80 hover:bg-foreground hover:text-background hover:scale-105"
                    }`}
                  >
                    <MapPin className="size-3 shrink-0" />
                    <span>{formatPrice(kost.basePriceMonthly)}</span>
                  </button>
                </MarkerContent>
                <MarkerPopup className="w-72 max-w-none space-y-2.5 rounded-2xl shadow-xl">
                  <div className="flex gap-2.5 items-start">
                    <img
                      src={kost.primaryImage}
                      alt={kost.name}
                      className="size-16 rounded-lg object-cover shrink-0 border"
                    />
                    <div className="min-w-0 flex-1">
                      <div className="flex items-center gap-1">
                        <Badge
                          variant="secondary"
                          className="text-[9px] py-0 px-1 font-semibold"
                        >
                          {kost.type}
                        </Badge>
                        <span className="text-[10px] text-muted-foreground truncate">
                          {kost.area}
                        </span>
                      </div>
                      <div className="font-bold text-xs text-foreground truncate mt-0.5">
                        {kost.name}
                      </div>
                      <div className="text-[11px] text-muted-foreground flex items-center gap-1 mt-0.5">
                        <Compass className="size-3 shrink-0 text-primary" />
                        <span>
                          {selectedOffice
                            ? `${formatDistance(kost.distanceMeters)} ke ${selectedOffice.name}`
                            : "-"}
                        </span>
                      </div>
                      <div className="text-xs font-bold text-primary mt-1">
                        {formatPrice(kost.basePriceMonthly)}
                        <span className="text-[10px] font-normal text-muted-foreground">
                          {" "}
                          / bulan
                        </span>
                      </div>
                    </div>
                  </div>
                  <div className="flex items-center justify-between pt-2 border-t border-border/60 text-[11px]">
                    <span className="text-muted-foreground font-medium">
                      {kost.availableRooms > 0
                        ? `${kost.availableRooms} kamar kosong`
                        : "Kamar Penuh"}
                    </span>
                    <Button
                      size="sm"
                      variant="default"
                      className="h-7 text-xs px-2.5 gap-1.5"
                      onClick={(e) => {
                        e.stopPropagation();
                        const msg = encodeURIComponent(
                          `Halo, saya ingin menanyakan info kamar di ${kost.name} dari Formulatrix Kost Finder.`
                        );
                        window.open(
                          `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                          "_blank"
                        );
                      }}
                    >
                      <MessageCircle className="size-3" />
                      <span>Chat WA</span>
                    </Button>
                  </div>
                </MarkerPopup>
              </MapMarker>
            );
          })}
          </Map>
        </div>
      </SidebarInset>

      {/* Mobile Floating Button to open kost list Sheet */}
      <div className="md:hidden fixed bottom-6 left-1/2 -translate-x-1/2 z-40">
        <Button
          size="default"
          onClick={() => setOpenMobile(true)}
          className="shadow-xl bg-foreground text-background hover:bg-foreground/90 font-medium text-xs px-4 py-2 gap-2 cursor-pointer"
        >
          <List className="size-4" />
          <span>Lihat Daftar Kost ({filteredKosts.length})</span>
        </Button>
      </div>

      {/* Advanced Filter Modal Component */}
      <KostFilterDialog
        open={showFiltersModal}
        onOpenChange={setShowFiltersModal}
        filter={filter}
        onApply={setFilter}
        selectedOffice={selectedOffice}
      />
    </>
  );
}
