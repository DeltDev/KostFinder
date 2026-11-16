import type { OfficeResponseDto } from "@/api/types.gen";
import { getApiFacilitiesOptions } from "@/api/@tanstack/react-query.gen";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
  InputGroupText,
} from "@/components/ui/input-group";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useQuery } from "@tanstack/react-query";
import { useEffect, useMemo, useState } from "react";
import type { KostExplorerFilterState, KostType } from "./types";

export interface KostFilterDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  filter: KostExplorerFilterState;
  onApply: (filter: KostExplorerFilterState) => void;
  selectedOffice?: OfficeResponseDto | null;
}

const TYPE_OPTIONS: Record<KostType | "All", string> = {
  All: "Semua Tipe",
  Male: "Putra",
  Female: "Putri",
  Mixed: "Campur",
};

const DISTANCE_OPTIONS: Record<string, string> = {
  "1000": "≤ 1 km",
  "2000": "≤ 2 km",
  "3000": "≤ 3 km",
  "5000": "≤ 5 km",
  "50000": "Semua Jarak (Bebas)",
  custom: "Kustom",
};

const PRICE_OPTIONS: Record<string, string> = {
  "1000000": "≤ Rp 1.000.000",
  "1500000": "≤ Rp 1.500.000",
  "2000000": "≤ Rp 2.000.000",
  "2500000": "≤ Rp 2.500.000",
  "3000000": "≤ Rp 3.000.000",
  "10000000": "Bebas",
  custom: "Kustom",
};

const PRESET_DISTANCES = ["1000", "2000", "3000", "5000", "50000"];
const PRESET_PRICES = [
  "1000000",
  "1500000",
  "2000000",
  "2500000",
  "3000000",
  "10000000",
];

const CATEGORY_ORDER = ["Room", "Shared", "Environment", "Policy"];

const CATEGORY_TITLES: Record<string, string> = {
  Room: "Fasilitas Kamar",
  Shared: "Fasilitas Bersama",
  Environment: "Keamanan & Lingkungan",
  Policy: "Peraturan & Ketentuan",
};

const INITIAL_FILTER: KostExplorerFilterState = {
  search: "",
  type: "All",
  minPrice: 0,
  maxPrice: 3000000,
  maxDistanceMeters: 5000,
  onlyAvailable: false,
  facilities: [],
  sortBy: "distance",
  sortDirection: "asc",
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

  const [distanceMode, setDistanceMode] = useState<string>(() =>
    PRESET_DISTANCES.includes(String(filter.maxDistanceMeters))
      ? String(filter.maxDistanceMeters)
      : "custom"
  );
  const [customDistanceKm, setCustomDistanceKm] = useState<string>(() =>
    (filter.maxDistanceMeters / 1000).toString()
  );

  const [priceMode, setPriceMode] = useState<string>(() =>
    PRESET_PRICES.includes(String(filter.maxPrice))
      ? String(filter.maxPrice)
      : "custom"
  );
  const [customPriceInput, setCustomPriceInput] = useState<string>(() =>
    filter.maxPrice.toString()
  );

  const { data: facilitiesData, isLoading: isLoadingFacilities } = useQuery({
    ...getApiFacilitiesOptions(),
    staleTime: 10 * 60 * 1000,
  });
  const availableFacilities = facilitiesData?.items ?? [];

  const groupedFacilities = useMemo(() => {
    const groups: Record<string, typeof availableFacilities> = {};
    for (const fac of availableFacilities) {
      const cat = fac.facilityCategory || "Shared";
      if (!groups[cat]) groups[cat] = [];
      groups[cat].push(fac);
    }
    return groups;
  }, [availableFacilities]);

  const sortedCategories = useMemo(() => {
    const keys = Object.keys(groupedFacilities);
    return keys.sort((a, b) => {
      const idxA = CATEGORY_ORDER.indexOf(a);
      const idxB = CATEGORY_ORDER.indexOf(b);
      return (idxA === -1 ? 99 : idxA) - (idxB === -1 ? 99 : idxB);
    });
  }, [groupedFacilities]);

  // Sync draft filter when dialog opens
  useEffect(() => {
    if (open) {
      setDraftFilter(filter);

      const isPresetDist = PRESET_DISTANCES.includes(
        String(filter.maxDistanceMeters)
      );
      setDistanceMode(
        isPresetDist ? String(filter.maxDistanceMeters) : "custom"
      );
      setCustomDistanceKm((filter.maxDistanceMeters / 1000).toString());

      const isPresetPr = PRESET_PRICES.includes(String(filter.maxPrice));
      setPriceMode(isPresetPr ? String(filter.maxPrice) : "custom");
      setCustomPriceInput(filter.maxPrice.toString());
    }
  }, [open, filter]);

  const handleReset = () => {
    setDraftFilter({
      ...INITIAL_FILTER,
      search: draftFilter.search,
      sortBy: draftFilter.sortBy,
      sortDirection: draftFilter.sortDirection,
    });
    setDistanceMode("5000");
    setCustomDistanceKm("5");
    setPriceMode("3000000");
    setCustomPriceInput("3000000");
  };

  const handleApply = () => {
    onApply(draftFilter);
    onOpenChange(false);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>Filter Hunian Kost</DialogTitle>
          <DialogDescription>
            Sesuaikan kriteria pencarian di sekitar{" "}
            {selectedOffice?.name ?? "kantor"}.
          </DialogDescription>
        </DialogHeader>

        <FieldGroup className="gap-4 py-2">
          {/* 1. Tipe Penghuni */}
          <Field>
            <FieldLabel htmlFor="filter-kost-type">Tipe Penghuni</FieldLabel>
            <Select
              value={draftFilter.type}
              onValueChange={(val) =>
                setDraftFilter((prev) => ({
                  ...prev,
                  type: (val as KostType | "All") ?? "All",
                }))
              }
            >
              <SelectTrigger id="filter-kost-type" className="w-full">
                <SelectValue placeholder="Pilih tipe penghuni">
                  {(val: string | null) =>
                    val
                      ? (TYPE_OPTIONS[val as KostType | "All"] ?? val)
                      : "Pilih tipe penghuni"
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="All">Semua Tipe</SelectItem>
                <SelectItem value="Male">Putra</SelectItem>
                <SelectItem value="Female">Putri</SelectItem>
                <SelectItem value="Mixed">Campur</SelectItem>
              </SelectContent>
            </Select>
          </Field>

          {/* 2. Maksimal Jarak ke Kantor */}
          <Field>
            <FieldLabel htmlFor="filter-max-distance">
              Maksimal Jarak ke {selectedOffice?.name ?? "Kantor"}
            </FieldLabel>
            <Select
              value={distanceMode}
              onValueChange={(val) => {
                if (!val) return;
                setDistanceMode(val);
                if (val !== "custom") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxDistanceMeters: Number(val),
                  }));
                } else {
                  const km = parseFloat(customDistanceKm);
                  if (!isNaN(km) && km > 0) {
                    setDraftFilter((prev) => ({
                      ...prev,
                      maxDistanceMeters: Math.round(km * 1000),
                    }));
                  }
                }
              }}
            >
              <SelectTrigger id="filter-max-distance" className="w-full">
                <SelectValue placeholder="Pilih batas jarak">
                  {(val: string | null) =>
                    val ? (DISTANCE_OPTIONS[val] ?? val) : "Pilih batas jarak"
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="1000">≤ 1 km</SelectItem>
                <SelectItem value="2000">≤ 2 km</SelectItem>
                <SelectItem value="3000">≤ 3 km</SelectItem>
                <SelectItem value="5000">≤ 5 km</SelectItem>
                <SelectItem value="50000">Semua Jarak (Bebas)</SelectItem>
                <SelectItem value="custom">Kustom</SelectItem>
              </SelectContent>
            </Select>

            {distanceMode === "custom" && (
              <InputGroup className="mt-2">
                <InputGroupInput
                  id="filter-custom-distance-input"
                  type="number"
                  min="0.1"
                  step="0.5"
                  placeholder="Masukkan batas jarak"
                  value={customDistanceKm}
                  onChange={(e) => {
                    const val = e.target.value;
                    setCustomDistanceKm(val);
                    const km = parseFloat(val);
                    if (!isNaN(km) && km > 0) {
                      setDraftFilter((prev) => ({
                        ...prev,
                        maxDistanceMeters: Math.round(km * 1000),
                      }));
                    }
                  }}
                />
                <InputGroupAddon align="inline-end">
                  <InputGroupText>km</InputGroupText>
                </InputGroupAddon>
              </InputGroup>
            )}
          </Field>

          {/* 3. Maksimal Harga Sewa */}
          <Field>
            <FieldLabel htmlFor="filter-max-price">
              Maksimal Harga Sewa per Bulan
            </FieldLabel>
            <Select
              value={priceMode}
              onValueChange={(val) => {
                if (!val) return;
                setPriceMode(val);
                if (val !== "custom") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxPrice: Number(val),
                  }));
                } else {
                  const num = parseInt(customPriceInput, 10);
                  if (!isNaN(num) && num >= 0) {
                    setDraftFilter((prev) => ({
                      ...prev,
                      maxPrice: num,
                    }));
                  }
                }
              }}
            >
              <SelectTrigger id="filter-max-price" className="w-full">
                <SelectValue placeholder="Pilih batas harga">
                  {(val: string | null) =>
                    val ? (PRICE_OPTIONS[val] ?? val) : "Pilih batas harga"
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="1000000">≤ Rp 1.000.000</SelectItem>
                <SelectItem value="1500000">≤ Rp 1.500.000</SelectItem>
                <SelectItem value="2000000">≤ Rp 2.000.000</SelectItem>
                <SelectItem value="2500000">≤ Rp 2.500.000</SelectItem>
                <SelectItem value="3000000">≤ Rp 3.000.000</SelectItem>
                <SelectItem value="10000000">Bebas</SelectItem>
                <SelectItem value="custom">Kustom</SelectItem>
              </SelectContent>
            </Select>

            {priceMode === "custom" && (
              <InputGroup className="mt-2">
                <InputGroupAddon align="inline-start">
                  <InputGroupText>Rp</InputGroupText>
                </InputGroupAddon>
                <InputGroupInput
                  id="filter-custom-price-input"
                  type="number"
                  min="0"
                  step="100000"
                  placeholder="Masukkan batas harga"
                  value={customPriceInput}
                  onChange={(e) => {
                    const val = e.target.value;
                    setCustomPriceInput(val);
                    const num = parseInt(val, 10);
                    if (!isNaN(num) && num >= 0) {
                      setDraftFilter((prev) => ({
                        ...prev,
                        maxPrice: num,
                      }));
                    }
                  }}
                />
              </InputGroup>
            )}
          </Field>

          {/* 4. Status Kamar */}
          <div className="flex items-center space-x-2 pt-1">
            <Checkbox
              id="only-available"
              checked={draftFilter.onlyAvailable}
              onCheckedChange={(checked) =>
                setDraftFilter((prev) => ({
                  ...prev,
                  onlyAvailable: checked === true,
                }))
              }
            />
            <Label
              htmlFor="only-available"
              className="text-sm font-normal cursor-pointer"
            >
              Hanya tampilkan kost dengan kamar kosong
            </Label>
          </div>

          {/* 5. Fasilitas (Dikelompokkan per Kategori) */}
          <div className="space-y-3 pt-2 border-t">
            <FieldLabel className="text-sm font-semibold">Fasilitas</FieldLabel>
            {isLoadingFacilities ? (
              <div className="flex gap-2 flex-wrap">
                {Array.from({ length: 6 }).map((_, i) => (
                  <div
                    key={i}
                    className="h-7 w-20 bg-muted rounded-md animate-pulse"
                  />
                ))}
              </div>
            ) : availableFacilities.length === 0 ? (
              <p className="text-xs text-muted-foreground">
                Tidak ada fasilitas ditemukan.
              </p>
            ) : (
              <div className="space-y-3 max-h-56 overflow-y-auto pr-1">
                {sortedCategories.map((category) => {
                  const items = groupedFacilities[category];
                  if (!items || items.length === 0) return null;
                  const title = CATEGORY_TITLES[category] ?? category;

                  return (
                    <div key={category} className="space-y-1.5">
                      <span className="text-xs font-medium text-muted-foreground block">
                        {title}
                      </span>
                      <div className="flex flex-wrap gap-1.5">
                        {items.map((facility) => {
                          const facIdStr = String(facility.id);
                          const checked =
                            draftFilter.facilities.includes(facIdStr);
                          return (
                            <Badge
                              key={facility.id}
                              variant={checked ? "default" : "outline"}
                              className="cursor-pointer select-none text-xs"
                              onClick={() => {
                                setDraftFilter((prev) => ({
                                  ...prev,
                                  facilities: checked
                                    ? prev.facilities.filter(
                                        (f) => f !== facIdStr
                                      )
                                    : [...prev.facilities, facIdStr],
                                }));
                              }}
                            >
                              {facility.name}
                            </Badge>
                          );
                        })}
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        </FieldGroup>

        <DialogFooter>
          <Button type="button" variant="outline" onClick={handleReset}>
            Reset
          </Button>
          <Button type="button" variant="default" onClick={handleApply}>
            Terapkan Filter
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
