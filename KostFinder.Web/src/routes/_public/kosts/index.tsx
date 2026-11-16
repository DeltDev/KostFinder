import {
  calculateDistanceMeters,
  FORMULATRIX_OFFICES,
  KostFilterDialog,
  MOCK_KOSTS,
  type KostExplorerFilterState,
  type KostItem,
  type OfficeLocation,
} from "@/components/kosts";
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
import { Input } from "@/components/ui/input";
import {
  Map,
  MapControls,
  MapMarker,
  MarkerContent,
  MarkerPopup,
  type MapRef,
} from "@/components/ui/map";
import { createFileRoute } from "@tanstack/react-router";
import {
  Building2,
  Compass,
  ExternalLink,
  List,
  Map as MapIcon,
  MapPin,
  MessageCircle,
  RotateCcw,
  Search,
  SlidersHorizontal,
} from "lucide-react";
import { useMemo, useRef, useState } from "react";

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
  const mapRef = useRef<MapRef | null>(null);
  const [filter, setFilter] = useState<KostExplorerFilterState>(INITIAL_FILTER);
  const [selectedKost, setSelectedKost] = useState<KostItem | null>(null);
  const [mobileView, setMobileView] = useState<"list" | "map">("list");
  const [showFiltersModal, setShowFiltersModal] = useState(false);
  const [selectedOffice, setSelectedOffice] = useState<OfficeLocation>(
    FORMULATRIX_OFFICES[0]
  );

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

  const officeOptions: OfficeOption[] = useMemo(
    () =>
      FORMULATRIX_OFFICES.map((office) => ({
        value: office.id,
        label: office.shortName,
        city: office.city,
        address: office.address,
      })),
    []
  );

  const selectedOfficeOption = useMemo(
    () =>
      officeOptions.find((opt) => opt.value === selectedOffice.id) ??
      officeOptions[0],
    [selectedOffice.id, officeOptions]
  );

  const handleOfficeChange = (option: OfficeOption | null) => {
    if (!option) return;
    const office = FORMULATRIX_OFFICES.find((o) => o.id === option.value);
    if (office) {
      setSelectedOffice(office);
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
      const distanceMeters = calculateDistanceMeters(
        selectedOffice.latitude,
        selectedOffice.longitude,
        kost.latitude,
        kost.longitude
      );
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
        if (kost.distanceMeters > filter.maxDistanceMeters) {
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

  const handleSelectKost = (kost: KostItem | null) => {
    setSelectedKost(kost);
    if (kost && mapRef.current) {
      mapRef.current.flyTo({
        center: [kost.longitude, kost.latitude],
        zoom: 15.5,
        duration: 800,
      });
    }
  };

  const handleResetFilter = () => {
    setFilter(INITIAL_FILTER);
  };

  const isFilterActive =
    filter.search.trim() !== "" ||
    filter.type !== "ALL" ||
    filter.sortBy !== "distance-asc" ||
    filter.onlyAvailable ||
    filter.facilities.length > 0;

  return (
    <div className="h-[calc(100vh-3.5rem)] w-full overflow-hidden flex flex-col lg:flex-row relative bg-background">
      {/* LEFT PANEL: Search & Kost List */}
      <div
        className={`w-full lg:w-[480px] xl:w-[520px] shrink-0 border-r bg-background flex flex-col h-full overflow-hidden ${
          mobileView === "map" ? "hidden lg:flex" : "flex"
        }`}
      >
        {/* Header / Search Controls */}
        <div className="border-b bg-card/60 p-4 space-y-3">
          <div className="flex items-center justify-between">
            <h1 className="text-sm font-semibold text-foreground">
              Daftar Hunian Kost
            </h1>

            <span className="text-xs text-muted-foreground">
              <strong className="text-foreground font-semibold">
                {filteredKosts.length}
              </strong>{" "}
              kost ditemukan
            </span>
          </div>

          {/* Office Reference Combobox */}
          <Combobox
            items={officeOptions}
            value={selectedOfficeOption}
            onValueChange={handleOfficeChange}
            itemToStringLabel={(item) => item?.label ?? ""}
            isItemEqualToValue={(a, b) => a?.value === b?.value}
          >
            <ComboboxInput placeholder="Pilih kantor acuan..." />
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

          {/* Search Input Bar + Filter Modal Icon Button */}
          <div className="flex items-center gap-2">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
              <Input
                type="text"
                placeholder="Cari nama kost, fasilitas, atau jalan..."
                value={filter.search}
                onChange={(e) =>
                  setFilter((prev) => ({ ...prev, search: e.target.value }))
                }
                className="pl-9 pr-8 text-xs h-9 bg-background"
              />
              {filter.search && (
                <button
                  type="button"
                  onClick={() => setFilter((prev) => ({ ...prev, search: "" }))}
                  className="absolute right-2.5 top-1/2 -translate-y-1/2 text-xs text-muted-foreground hover:text-foreground cursor-pointer"
                >
                  ✕
                </button>
              )}
            </div>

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
        </div>

        {/* Kost Items Scroll List */}
        <div className="flex-1 overflow-y-auto p-4 space-y-3.5 divide-y divide-border/30">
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
                  onClick={() => setSelectedKost(kost)}
                  className={`pt-3.5 first:pt-0 cursor-pointer group transition-all`}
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
                              {formatDistance(kost.distanceMeters)} ke {selectedOffice.shortName}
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
        </div>
      </div>

      {/* RIGHT PANEL: Full Interactive Map with mapcn */}
      <div
        className={`flex-1 h-full relative overflow-hidden bg-muted/20 ${
          mobileView === "list" ? "hidden lg:flex" : "flex"
        }`}
      >
        {/* Floating Top Control Bar */}
        <div className="absolute top-4 left-4 z-20 flex items-center gap-2 max-w-[calc(100%-4rem)] pointer-events-auto">
          <div className="flex items-center gap-2 rounded-lg border bg-background/95 px-3 py-1.5 shadow-md backdrop-blur-md text-xs">
            <span className="font-semibold text-foreground flex items-center gap-1.5">
              <MapPin className="size-3.5 text-primary" />
              <span>Peta Kost</span>
            </span>
            <span className="text-muted-foreground">•</span>
            <span className="text-muted-foreground">
              {filteredKosts.length} kost aktif
            </span>
            <span className="text-muted-foreground hidden sm:inline">•</span>
            <span className="hidden sm:inline-flex items-center gap-1 text-foreground font-medium">
              <Building2 className="size-3 text-primary" />
              <span>{selectedOffice.shortName}</span>
            </span>
          </div>

          <Button
            size="sm"
            variant="outline"
            onClick={() => {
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
          >
            <RotateCcw className="size-3" />
            <span className="hidden sm:inline">Pusatkan ke {selectedOffice.city}</span>
          </Button>

          <a
            href={`https://www.google.com/maps/search/?api=1&query=${selectedOffice.latitude},${selectedOffice.longitude}`}
            target="_blank"
            rel="noopener noreferrer"
            className="hidden xl:inline-flex items-center gap-1 rounded-lg border bg-background/95 px-2.5 py-1.5 shadow-md backdrop-blur-md text-xs font-medium text-muted-foreground hover:text-foreground transition-colors cursor-pointer"
          >
            <span>Google Maps</span>
            <ExternalLink className="size-3" />
          </a>
        </div>

        {/* mapcn Map Component */}
        <Map
          ref={mapRef}
          center={[selectedOffice.longitude, selectedOffice.latitude]}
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

          {/* Formulatrix Offices Markers */}
          {FORMULATRIX_OFFICES.map((office) => {
            const isSelectedOffice = office.id === selectedOffice.id;
            return (
              <MapMarker
                key={office.id}
                longitude={office.longitude}
                latitude={office.latitude}
                onClick={() => {
                  setSelectedOffice(office);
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
                    <span>{office.shortName}</span>
                    {isSelectedOffice && (
                      <span className="ml-1 rounded-full bg-background/20 px-1 py-0.5 text-[9px] uppercase tracking-wider">
                        Acuan
                      </span>
                    )}
                  </div>
                </MarkerContent>
                <MarkerPopup>
                  <div className="w-64 rounded-xl border bg-popover p-3 text-popover-foreground shadow-xl space-y-1.5">
                    <div className="font-bold text-xs text-primary flex items-center gap-1.5">
                      <Building2 className="size-4 shrink-0" />
                      <span>{office.name}</span>
                    </div>
                    <div className="text-[11px] text-muted-foreground leading-relaxed">
                      {office.address}
                    </div>
                    <div className="text-[10px] text-muted-foreground pt-1.5 border-t border-border/50">
                      {isSelectedOffice
                        ? "Titik acuan radius & perhitungan estimasi jarak saat ini"
                        : "Klik untuk memilih kantor ini sebagai acuan perhitungan jarak"}
                    </div>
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
                <MarkerPopup>
                  <div className="w-72 rounded-xl border bg-popover p-3 text-popover-foreground shadow-xl space-y-2.5">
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
                            {formatDistance(kost.distanceMeters)} ke{" "}
                            {selectedOffice.shortName}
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
                            `Halo, saya ingin menanyakan info kamar di ${kost.name} dari Formulatrix Kost Finder.`,
                          );
                          window.open(
                            `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                            "_blank",
                          );
                        }}
                      >
                        <MessageCircle className="size-3" />
                        <span>Chat WA</span>
                      </Button>
                    </div>
                  </div>
                </MarkerPopup>
              </MapMarker>
            );
          })}
        </Map>
      </div>

      {/* Mobile Floating View Switcher Toggle Button */}
      <div className="lg:hidden fixed bottom-6 left-1/2 -translate-x-1/2 z-40">
        <Button
          size="default"
          onClick={() =>
            setMobileView((prev) => (prev === "list" ? "map" : "list"))
          }
          className="shadow-xl bg-foreground text-background hover:bg-foreground/90 font-medium text-xs px-4 py-2 gap-2"
        >
          {mobileView === "list" ? (
            <>
              <MapIcon className="size-4" />
              <span>Lihat di Peta ({filteredKosts.length})</span>
            </>
          ) : (
            <>
              <List className="size-4" />
              <span>Lihat Daftar Kost ({filteredKosts.length})</span>
            </>
          )}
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
    </div>
  );
}
