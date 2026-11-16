import {
  MOCK_KOSTS,
  OFFICE_COORDINATES,
  type KostFilterState,
  type KostItem,
} from "@/components/kosts";
import { KostMapPreview } from "@/components/kosts/kost-map-preview";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { createFileRoute, Link } from "@tanstack/react-router";
import {
  ArrowLeft,
  Building2,
  Check,
  Compass,
  Filter,
  List,
  MapPin,
  Map as MapIcon,
  MessageCircle,
  RotateCcw,
  Search,
  Sparkles,
  SlidersHorizontal,
} from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute("/_public/kosts/")({
  component: KostsMapExplorerPage,
});

const INITIAL_FILTER: KostFilterState = {
  search: "",
  type: "ALL",
  minPrice: 0,
  maxPrice: 3000000,
  maxDistanceMeters: 5000,
  onlyAvailable: false,
  facilities: [],
  sortBy: "distance-asc",
};

function KostsMapExplorerPage() {
  const [filter, setFilter] = useState<KostFilterState>(INITIAL_FILTER);
  const [selectedKost, setSelectedKost] = useState<KostItem | null>(null);
  const [mobileView, setMobileView] = useState<"list" | "map">("list");
  const [showFiltersModal, setShowFiltersModal] = useState(false);

  // Filter & sort logic
  const filteredKosts = useMemo(() => {
    return MOCK_KOSTS.filter((kost) => {
      // Search text
      if (filter.search.trim()) {
        const query = filter.search.toLowerCase().trim();
        const matchesName = kost.name.toLowerCase().includes(query);
        const matchesArea = kost.area.toLowerCase().includes(query);
        const matchesAddress = kost.address.toLowerCase().includes(query);
        const matchesFacility = kost.facilities.some((f) =>
          f.toLowerCase().includes(query)
        );
        if (!matchesName && !matchesArea && !matchesAddress && !matchesFacility) {
          return false;
        }
      }

      // Gender / Type
      if (filter.type !== "ALL" && kost.type !== filter.type) {
        return false;
      }

      // Max Distance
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
          kost.facilities.includes(reqFac)
        );
        if (!hasAllFacilities) return false;
      }

      return true;
    }).sort((a, b) => {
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
  }, [filter]);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    }).format(price);
  };

  const handleSelectKost = (kost: KostItem | null) => {
    setSelectedKost(kost);
    if (kost) {
      // On mobile, if card clicked, switch view to map or keep preview visible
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
            <Link
              to="/"
              className="inline-flex items-center gap-1.5 text-xs text-muted-foreground hover:text-foreground font-medium transition-colors"
            >
              <ArrowLeft className="size-3.5" />
              <span>Kembali ke Beranda</span>
            </Link>

            <span className="text-xs text-muted-foreground">
              <strong className="text-foreground font-semibold">
                {filteredKosts.length}
              </strong>{" "}
              kost ditemukan
            </span>
          </div>

          {/* Search Input Bar */}
          <div className="relative">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
            <Input
              type="text"
              placeholder="Cari nama kost, fasilitas, atau jalan..."
              value={filter.search}
              onChange={(e) =>
                setFilter((prev) => ({ ...prev, search: e.target.value }))
              }
              className="pl-9 pr-4 text-xs h-9 bg-background"
            />
            {filter.search && (
              <button
                type="button"
                onClick={() => setFilter((prev) => ({ ...prev, search: "" }))}
                className="absolute right-2.5 top-1/2 -translate-y-1/2 text-xs text-muted-foreground hover:text-foreground"
              >
                ✕
              </button>
            )}
          </div>

          {/* Quick Filter Buttons (Gender/Type & Sort) */}
          <div className="flex items-center gap-1.5 overflow-x-auto pb-1 scrollbar-none text-xs">
            {(
              [
                { label: "Semua", value: "ALL" },
                { label: "Putra", value: "Male" },
                { label: "Putri", value: "Female" },
                { label: "Campur", value: "Mixed" },
              ] as const
            ).map((opt) => {
              const active = filter.type === opt.value;
              return (
                <button
                  key={opt.value}
                  type="button"
                  onClick={() =>
                    setFilter((prev) => ({ ...prev, type: opt.value }))
                  }
                  className={`px-3 py-1 rounded-md text-xs font-medium border transition-colors shrink-0 ${
                    active
                      ? "bg-primary text-primary-foreground border-primary"
                      : "bg-background text-muted-foreground border-border hover:text-foreground hover:bg-muted/50"
                  }`}
                >
                  {opt.label}
                </button>
              );
            })}

            <div className="h-4 w-px bg-border shrink-0 mx-0.5" />

            <button
              type="button"
              onClick={() =>
                setFilter((prev) => ({
                  ...prev,
                  onlyAvailable: !prev.onlyAvailable,
                }))
              }
              className={`px-3 py-1 rounded-md text-xs font-medium border transition-colors shrink-0 ${
                filter.onlyAvailable
                  ? "bg-foreground text-background border-foreground"
                  : "bg-background text-muted-foreground border-border hover:text-foreground hover:bg-muted/50"
              }`}
            >
              Kamar Kosong Saja
            </button>

            {isFilterActive && (
              <Button
                variant="ghost"
                size="sm"
                onClick={handleResetFilter}
                className="h-7 px-2 text-xs text-muted-foreground hover:text-destructive shrink-0"
                title="Reset Filter"
              >
                <RotateCcw className="size-3" />
                <span className="sr-only">Reset</span>
              </Button>
            )}
          </div>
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
                  Coba ubah kata kunci pencarian atau sesuaikan pilihan filter tipe kost Anda.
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
                              {kost.distanceMeters} m ke kantor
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
                                  `Halo, saya ingin menanyakan info kamar di ${kost.name} dari Formulatrix Kost Finder.`
                                );
                                window.open(
                                  `https://wa.me/${kost.contactWhatsApp}?text=${msg}`,
                                  "_blank"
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

      {/* RIGHT PANEL: Full Interactive Map */}
      <div
        className={`flex-1 h-full relative overflow-hidden bg-slate-900 ${
          mobileView === "list" ? "hidden lg:flex" : "flex"
        }`}
      >
        <KostMapPreview
          kosts={filteredKosts}
          selectedKost={selectedKost}
          onSelectKost={handleSelectKost}
          className="h-full w-full rounded-none border-0 shadow-none"
          mapHeightClassName="h-full min-h-[350px]"
        />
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
    </div>
  );
}
