import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Check, RotateCcw, SlidersHorizontal } from "lucide-react";
import { useEffect, useState } from "react";
import { AVAILABLE_FACILITIES } from "./mock-kosts";
import type { OfficeResponseDto } from "@/api/types.gen";
import type {
  KostExplorerFilterState,
  KostType,
} from "./types";

export interface KostFilterDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  filter: KostExplorerFilterState;
  onApply: (filter: KostExplorerFilterState) => void;
  selectedOffice?: OfficeResponseDto | null;
}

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

export function KostFilterDialog({
  open,
  onOpenChange,
  filter,
  onApply,
  selectedOffice,
}: KostFilterDialogProps) {
  const [draftFilter, setDraftFilter] =
    useState<KostExplorerFilterState>(filter);

  // Sync draft filter when modal opens
  useEffect(() => {
    if (open) {
      setDraftFilter(filter);
    }
  }, [open, filter]);

  const formatDistance = (meters: number) => {
    if (meters >= 1000) {
      return `${(meters / 1000).toFixed(1)} km`;
    }
    return `${meters} m`;
  };

  const handleReset = () => {
    setDraftFilter({
      ...INITIAL_FILTER,
      search: draftFilter.search,
    });
  };

  const handleApply = () => {
    onApply(draftFilter);
    onOpenChange(false);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-md max-h-[85vh] flex flex-col p-0 gap-0 overflow-hidden">
        <DialogHeader className="p-4 pb-3 border-b">
          <div className="flex items-center gap-2">
            <SlidersHorizontal className="size-4 text-primary" />
            <DialogTitle className="text-base font-semibold">
              Filter Hunian Kost
            </DialogTitle>
          </div>
          <DialogDescription className="text-xs text-muted-foreground">
            Sesuaikan kriteria pencarian di sekitar{" "}
            {selectedOffice?.name ?? "kantor"}
          </DialogDescription>
        </DialogHeader>

        <div className="flex-1 overflow-y-auto p-4 space-y-5 text-xs">
          {/* 1. Tipe Penghuni */}
          <div className="space-y-2">
            <label className="font-semibold text-foreground text-xs block">
              Tipe Penghuni
            </label>
            <div className="grid grid-cols-4 gap-1.5">
              {(
                [
                  { label: "Semua", value: "ALL" },
                  { label: "Putra", value: "Male" },
                  { label: "Putri", value: "Female" },
                  { label: "Campur", value: "Mixed" },
                ] as const
              ).map((opt) => {
                const active = draftFilter.type === opt.value;
                return (
                  <button
                    key={opt.value}
                    type="button"
                    onClick={() =>
                      setDraftFilter((prev) => ({
                        ...prev,
                        type: opt.value as KostType | "ALL",
                      }))
                    }
                    className={`py-2 px-2 rounded-lg text-xs font-medium border text-center transition-all cursor-pointer ${
                      active
                        ? "bg-primary text-primary-foreground border-primary"
                        : "bg-background text-muted-foreground border-border hover:bg-muted/50"
                    }`}
                  >
                    {opt.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* 2. Ketersediaan Kamar */}
          <div className="space-y-2">
            <label className="font-semibold text-foreground text-xs block">
              Status Kamar
            </label>
            <button
              type="button"
              onClick={() =>
                setDraftFilter((prev) => ({
                  ...prev,
                  onlyAvailable: !prev.onlyAvailable,
                }))
              }
              className={`w-full flex items-center justify-between p-2.5 rounded-lg border text-xs font-medium transition-all cursor-pointer ${
                draftFilter.onlyAvailable
                  ? "bg-primary/10 border-primary text-foreground"
                  : "bg-background text-muted-foreground border-border hover:bg-muted/50"
              }`}
            >
              <span>Hanya tampilkan kamar yang tersedia</span>
              <span
                className={`flex size-4 items-center justify-center rounded border ${
                  draftFilter.onlyAvailable
                    ? "bg-primary border-primary text-primary-foreground"
                    : "border-muted-foreground/40 bg-background"
                }`}
              >
                {draftFilter.onlyAvailable && <Check className="size-3" />}
              </span>
            </button>
          </div>

          {/* 3. Radius Jarak Maksimal */}
          <div className="space-y-2">
            <div className="flex items-center justify-between">
              <label className="font-semibold text-foreground text-xs">
                Maksimal Jarak ke{" "}
                {selectedOffice?.name ?? "Kantor"}
              </label>
              <span className="text-muted-foreground font-medium text-[11px]">
                {draftFilter.maxDistanceMeters >= 10000
                  ? "Semua Jarak"
                  : formatDistance(draftFilter.maxDistanceMeters)}
              </span>
            </div>
            <div className="grid grid-cols-4 gap-1.5">
              {[
                { label: "1 km", value: 1000 },
                { label: "2 km", value: 2000 },
                { label: "3 km", value: 3000 },
                { label: "5 km", value: 5000 },
              ].map((d) => {
                const active = draftFilter.maxDistanceMeters === d.value;
                return (
                  <button
                    key={d.value}
                    type="button"
                    onClick={() =>
                      setDraftFilter((prev) => ({
                        ...prev,
                        maxDistanceMeters: d.value,
                      }))
                    }
                    className={`py-1.5 px-2 rounded-lg text-xs font-medium border text-center transition-all cursor-pointer ${
                      active
                        ? "bg-primary text-primary-foreground border-primary"
                        : "bg-background text-muted-foreground border-border hover:bg-muted/50"
                    }`}
                  >
                    ≤ {d.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* 4. Rentang Harga */}
          <div className="space-y-2">
            <label className="font-semibold text-foreground text-xs block">
              Maksimal Harga Sewa per Bulan
            </label>
            <div className="grid grid-cols-3 gap-1.5">
              {[
                { label: "≤ 1 Juta", value: 1000000 },
                { label: "≤ 1.5 Juta", value: 1500000 },
                { label: "≤ 2 Juta", value: 2000000 },
                { label: "≤ 2.5 Juta", value: 2500000 },
                { label: "≤ 3 Juta", value: 3000000 },
                { label: "Bebas", value: 10000000 },
              ].map((p) => {
                const active = draftFilter.maxPrice === p.value;
                return (
                  <button
                    key={p.value}
                    type="button"
                    onClick={() =>
                      setDraftFilter((prev) => ({
                        ...prev,
                        maxPrice: p.value,
                      }))
                    }
                    className={`py-1.5 px-2 rounded-lg text-xs font-medium border text-center transition-all cursor-pointer ${
                      active
                        ? "bg-primary text-primary-foreground border-primary"
                        : "bg-background text-muted-foreground border-border hover:bg-muted/50"
                    }`}
                  >
                    {p.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* 5. Urutan Tampilan */}
          <div className="space-y-2">
            <label className="font-semibold text-foreground text-xs block">
              Urutkan Berdasarkan
            </label>
            <div className="grid grid-cols-2 gap-1.5">
              {(
                [
                  { label: "Jarak Terdekat", value: "distance-asc" },
                  { label: "Harga Terendah", value: "price-asc" },
                  { label: "Harga Tertinggi", value: "price-desc" },
                  { label: "Kamar Terbanyak", value: "available-desc" },
                ] as const
              ).map((s) => {
                const active = draftFilter.sortBy === s.value;
                return (
                  <button
                    key={s.value}
                    type="button"
                    onClick={() =>
                      setDraftFilter((prev) => ({
                        ...prev,
                        sortBy: s.value,
                      }))
                    }
                    className={`py-1.5 px-2 rounded-lg text-xs font-medium border text-center transition-all cursor-pointer ${
                      active
                        ? "bg-primary text-primary-foreground border-primary"
                        : "bg-background text-muted-foreground border-border hover:bg-muted/50"
                    }`}
                  >
                    {s.label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* 6. Fasilitas Kost */}
          <div className="space-y-2">
            <label className="font-semibold text-foreground text-xs block">
              Fasilitas Kost
            </label>
            <div className="flex flex-wrap gap-1.5">
              {AVAILABLE_FACILITIES.map((facility) => {
                const checked = draftFilter.facilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => {
                      setDraftFilter((prev) => ({
                        ...prev,
                        facilities: checked
                          ? prev.facilities.filter((f) => f !== facility)
                          : [...prev.facilities, facility],
                      }));
                    }}
                    className={`inline-flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg border text-xs font-medium transition-all cursor-pointer ${
                      checked
                        ? "bg-primary text-primary-foreground border-primary"
                        : "bg-background text-muted-foreground border-border hover:bg-muted/50"
                    }`}
                  >
                    {checked && <Check className="size-3" />}
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>
        </div>

        <DialogFooter className="p-3 border-t bg-muted/30 flex items-center justify-between sm:justify-between gap-2">
          <Button
            type="button"
            variant="ghost"
            size="sm"
            onClick={handleReset}
            className="text-xs h-8 text-muted-foreground hover:text-destructive cursor-pointer"
          >
            <RotateCcw className="size-3 mr-1" />
            <span>Reset</span>
          </Button>

          <div className="flex items-center gap-2">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => onOpenChange(false)}
              className="text-xs h-8 cursor-pointer"
            >
              Batal
            </Button>
            <Button
              type="button"
              variant="default"
              size="sm"
              onClick={handleApply}
              className="text-xs h-8 px-4 cursor-pointer"
            >
              Terapkan Filter
            </Button>
          </div>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
