import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  ArrowDownNarrowWide,
  ArrowUpNarrowWide,
  Check,
  Compass,
  Filter,
  RotateCcw,
  Search,
  SlidersHorizontal,
  X,
} from "lucide-react";
import { AVAILABLE_FACILITIES } from "./mock-kosts";
import type { KostFilterState, KostType } from "./types";
import { useState } from "react";

export interface KostFilterProps {
  filter: KostFilterState;
  onChange: (filter: KostFilterState) => void;
  onReset: () => void;
  totalResults: number;
  className?: string;
}

export function KostFilter({
  filter,
  onChange,
  onReset,
  totalResults,
  className,
}: KostFilterProps) {
  const [showAdvanced, setShowAdvanced] = useState(false);

  const handleTypeSelect = (type: KostType | "All") => {
    onChange({ ...filter, type });
  };

  const handleDistanceSelect = (maxDistanceKm: number | null) => {
    onChange({ ...filter, maxDistanceKm });
  };

  const handleFacilityToggle = (facility: string) => {
    const exists = filter.selectedFacilities.includes(facility);
    const newFacilities = exists
      ? filter.selectedFacilities.filter((f) => f !== facility)
      : [...filter.selectedFacilities, facility];
    onChange({ ...filter, selectedFacilities: newFacilities });
  };

  const isFiltered =
    filter.searchQuery.trim() !== "" ||
    filter.type !== "All" ||
    filter.maxDistanceKm !== null ||
    filter.selectedFacilities.length > 0 ||
    filter.minPrice !== null ||
    filter.maxPrice !== null;

  return (
    <div className={`flex flex-col gap-4 rounded-xl border bg-card p-4 md:p-6 shadow-xs ${className ?? ""}`}>
      {/* Top Search Bar & Sort */}
      <div className="flex flex-col md:flex-row items-stretch md:items-center gap-3">
        {/* Search Input */}
        <div className="relative flex-1">
          <Search className="absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            value={filter.searchQuery}
            onChange={(e) =>
              onChange({ ...filter, searchQuery: e.target.value })
            }
            placeholder="Cari nama kost atau jalan (misal: Argomulyo, Soekarno Hatta)..."
            className="pl-10 pr-9 h-11 text-sm bg-background"
          />
          {filter.searchQuery && (
            <button
              onClick={() => onChange({ ...filter, searchQuery: "" })}
              className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
              aria-label="Hapus pencarian"
            >
              <X className="size-4" />
            </button>
          )}
        </div>

        {/* Filter Toggle & Reset Button */}
        <div className="flex items-center gap-2">
          <Button
            type="button"
            variant={showAdvanced ? "default" : "outline"}
            className="h-11 gap-2"
            onClick={() => setShowAdvanced(!showAdvanced)}
          >
            <SlidersHorizontal className="size-4" />
            <span>Filter Detail</span>
            {filter.selectedFacilities.length > 0 && (
              <span className="flex size-5 items-center justify-center rounded-full bg-primary-foreground text-primary text-xs font-bold">
                {filter.selectedFacilities.length}
              </span>
            )}
          </Button>

          {isFiltered && (
            <Button
              type="button"
              variant="ghost"
              size="icon"
              onClick={onReset}
              className="h-11 w-11 text-muted-foreground hover:text-foreground"
              title="Reset Semua Filter"
            >
              <RotateCcw className="size-4" />
            </Button>
          )}
        </div>
      </div>

      {/* Quick Filters: Tipe Kost & Jarak Maksimal */}
      <div className="flex flex-wrap items-center justify-between gap-3 border-t pt-3">
        {/* Kost Type Pills */}
        <div className="flex items-center gap-1.5 flex-wrap">
          <span className="text-xs font-medium text-muted-foreground mr-1">
            Tipe Kost:
          </span>
          {(
            [
              { label: "Semua", value: "All" },
              { label: "Putra", value: "Male" },
              { label: "Putri", value: "Female" },
              { label: "Campur", value: "Mixed" },
            ] as const
          ).map((item) => {
            const isSelected = filter.type === item.value;
            return (
              <button
                key={item.value}
                type="button"
                onClick={() => handleTypeSelect(item.value)}
                className={`rounded-full px-3 py-1 text-xs font-medium transition-all ${
                  isSelected
                    ? "bg-primary text-primary-foreground shadow-xs"
                    : "bg-muted text-muted-foreground hover:bg-muted/80 hover:text-foreground"
                }`}
              >
                {item.label}
              </button>
            );
          })}
        </div>

        {/* Distance Filter Pills */}
        <div className="flex items-center gap-1.5 flex-wrap">
          <span className="text-xs font-medium text-muted-foreground mr-1 flex items-center gap-1">
            <Compass className="size-3.5" /> Jarak ke Kantor:
          </span>
          {(
            [
              { label: "Semua", value: null },
              { label: "< 1 km", value: 1 },
              { label: "< 2 km", value: 2 },
              { label: "< 3 km", value: 3 },
            ] as const
          ).map((item) => {
            const isSelected = filter.maxDistanceKm === item.value;
            return (
              <button
                key={item.label}
                type="button"
                onClick={() => handleDistanceSelect(item.value)}
                className={`rounded-full px-3 py-1 text-xs font-medium transition-all ${
                  isSelected
                    ? "bg-primary text-primary-foreground shadow-xs"
                    : "bg-muted text-muted-foreground hover:bg-muted/80 hover:text-foreground"
                }`}
              >
                {item.label}
              </button>
            );
          })}
        </div>
      </div>

      {/* Advanced Filter Collapse: Facilities & Sort */}
      {showAdvanced && (
        <div className="flex flex-col gap-4 rounded-lg bg-muted/40 p-4 border border-dashed animate-in fade-in-50 duration-200">
          <div>
            <span className="text-xs font-semibold uppercase tracking-wider text-muted-foreground block mb-2">
              Fasilitas Populer
            </span>
            <div className="flex flex-wrap gap-2">
              {AVAILABLE_FACILITIES.map((facility) => {
                const isSelected =
                  filter.selectedFacilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => handleFacilityToggle(facility)}
                    className={`inline-flex items-center gap-1.5 rounded-lg border px-3 py-1.5 text-xs font-medium transition-all ${
                      isSelected
                        ? "border-primary bg-primary/10 text-primary font-semibold"
                        : "border-border bg-background text-muted-foreground hover:border-foreground/30 hover:text-foreground"
                    }`}
                  >
                    {isSelected && <Check className="size-3 text-primary" />}
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>

          <div className="flex flex-wrap items-center justify-between gap-3 border-t border-border/60 pt-3">
            <div className="flex items-center gap-2">
              <span className="text-xs font-medium text-muted-foreground">
                Urutkan Berdasarkan:
              </span>
              <div className="flex items-center gap-1">
                {(
                  [
                    { label: "Jarak Terdekat", value: "distance-asc" },
                    { label: "Harga Terendah", value: "price-asc" },
                    { label: "Harga Tertinggi", value: "price-desc" },
                  ] as const
                ).map((s) => {
                  const isSelected = filter.sortBy === s.value;
                  return (
                    <button
                      key={s.value}
                      type="button"
                      onClick={() =>
                        onChange({ ...filter, sortBy: s.value })
                      }
                      className={`rounded-md px-2.5 py-1 text-xs font-medium transition-all ${
                        isSelected
                          ? "bg-foreground text-background font-semibold"
                          : "bg-background text-muted-foreground border hover:text-foreground"
                      }`}
                    >
                      {s.label}
                    </button>
                  );
                })}
              </div>
            </div>

            <span className="text-xs text-muted-foreground">
              Ditemukan <strong>{totalResults}</strong> kost sesuai kriteria
            </span>
          </div>
        </div>
      )}
    </div>
  );
}
