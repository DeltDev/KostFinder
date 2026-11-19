import { getApiFacilitiesAllOptions } from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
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
  publicKostMessages,
  publicKostValueMessages,
} from "@/i18n/messages/public-kosts";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useQuery } from "@tanstack/react-query";
import { useEffect, useMemo, useState } from "react";
import { useIntl, type MessageDescriptor } from "react-intl";
import type { KostExplorerFilterState, KostType } from "./types";

export interface KostFilterDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  filter: KostExplorerFilterState;
  onApply: (filter: KostExplorerFilterState) => void;
  selectedOffice?: OfficeResponseDto | null;
}

const TYPE_OPTIONS: Record<KostType | "All", MessageDescriptor> = {
  All: publicKostMessages.typeAllTypes,
  Male: publicKostMessages.typeMale,
  Female: publicKostMessages.typeFemale,
  Mixed: publicKostMessages.typeMixed,
  Unknown: publicKostMessages.typeUnknown,
};

const PRESET_DISTANCES = ["1000", "2000", "3000", "5000"];
const PRESET_PRICES = ["1000000", "1500000", "2000000", "2500000", "3000000"];

const CATEGORY_ORDER = ["Room", "Shared", "Environment", "Policy"];

const CATEGORY_TITLES: Record<string, MessageDescriptor> = {
  Room: publicKostMessages.filterDialogCategoryRoom,
  Shared: publicKostMessages.filterDialogCategoryShared,
  Environment: publicKostMessages.filterDialogCategoryEnvironment,
  Policy: publicKostMessages.filterDialogCategoryPolicy,
};

const INITIAL_FILTER: KostExplorerFilterState = {
  search: "",
  type: "All",
  minPrice: undefined,
  maxPrice: undefined,
  maxDistanceMeters: undefined,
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
  const intl = useIntl();
  const [draftFilter, setDraftFilter] =
    useState<KostExplorerFilterState>(filter);

  const formatPrice = (price: number) => {
    return intl.formatNumber(price, {
      style: "currency",
      currency: "IDR",
      maximumFractionDigits: 0,
    });
  };

  const getDistanceOptionLabel = (value: string) => {
    if (value === "all") {
      return intl.formatMessage(publicKostMessages.filterDialogDistanceAll);
    }
    if (value === "custom") {
      return intl.formatMessage(publicKostMessages.filterDialogCustom);
    }
    return intl.formatMessage(
      publicKostValueMessages.filterDialogDistanceOption,
      { km: Number(value) / 1000 }
    );
  };

  const getPriceOptionLabel = (value: string) => {
    if (value === "all") {
      return intl.formatMessage(publicKostMessages.filterDialogPriceFree);
    }
    if (value === "custom") {
      return intl.formatMessage(publicKostMessages.filterDialogCustom);
    }
    return intl.formatMessage(publicKostValueMessages.filterDialogPriceOption, {
      price: formatPrice(Number(value)),
    });
  };

  const [distanceMode, setDistanceMode] = useState<string>(() => {
    if (filter.maxDistanceMeters == null) return "all";
    const str = String(filter.maxDistanceMeters);
    return PRESET_DISTANCES.includes(str) ? str : "custom";
  });
  const [customDistanceKm, setCustomDistanceKm] = useState<string>(() =>
    filter.maxDistanceMeters != null
      ? (filter.maxDistanceMeters / 1000).toString()
      : "",
  );

  const [priceMode, setPriceMode] = useState<string>(() => {
    if (filter.maxPrice == null) return "all";
    const str = String(filter.maxPrice);
    return PRESET_PRICES.includes(str) ? str : "custom";
  });
  const [customPriceInput, setCustomPriceInput] = useState<string>(() =>
    filter.maxPrice != null ? filter.maxPrice.toString() : "",
  );

  const { data: facilitiesData, isLoading: isLoadingFacilities } = useQuery({
    ...getApiFacilitiesAllOptions(),
    staleTime: 10 * 60 * 1000,
  });
  const availableFacilities = facilitiesData ?? [];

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

      if (filter.maxDistanceMeters == null) {
        setDistanceMode("all");
        setCustomDistanceKm("");
      } else if (PRESET_DISTANCES.includes(String(filter.maxDistanceMeters))) {
        setDistanceMode(String(filter.maxDistanceMeters));
        setCustomDistanceKm((filter.maxDistanceMeters / 1000).toString());
      } else {
        setDistanceMode("custom");
        setCustomDistanceKm((filter.maxDistanceMeters / 1000).toString());
      }

      if (filter.maxPrice == null) {
        setPriceMode("all");
        setCustomPriceInput("");
      } else if (PRESET_PRICES.includes(String(filter.maxPrice))) {
        setPriceMode(String(filter.maxPrice));
        setCustomPriceInput(filter.maxPrice.toString());
      } else {
        setPriceMode("custom");
        setCustomPriceInput(filter.maxPrice.toString());
      }
    }
  }, [open, filter]);

  const handleReset = () => {
    setDraftFilter({
      ...INITIAL_FILTER,
      search: draftFilter.search,
      sortBy: draftFilter.sortBy,
      sortDirection: draftFilter.sortDirection,
    });
    setDistanceMode("all");
    setCustomDistanceKm("");
    setPriceMode("all");
    setCustomPriceInput("");
  };

  const handleApply = () => {
    onApply(draftFilter);
    onOpenChange(false);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>
            {intl.formatMessage(publicKostMessages.filterDialogTitle)}
          </DialogTitle>
          <DialogDescription>
            {intl.formatMessage(
              publicKostValueMessages.filterDialogDescription,
              {
                office:
                  selectedOffice?.name ??
                  intl.formatMessage(
                    publicKostMessages.filterDialogOfficeFallback
                  ),
              }
            )}
          </DialogDescription>
        </DialogHeader>

        <FieldGroup className="gap-4 py-2">
          {/* 1. Tipe Penghuni */}
          <Field>
            <FieldLabel htmlFor="filter-kost-type">
              {intl.formatMessage(publicKostMessages.filterDialogOccupantType)}
            </FieldLabel>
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
                <SelectValue
                  placeholder={intl.formatMessage(
                    publicKostMessages.filterDialogSelectOccupantType
                  )}
                >
                  {(val: string | null) =>
                    val
                      ? intl.formatMessage(TYPE_OPTIONS[val as KostType | "All"])
                      : intl.formatMessage(
                          publicKostMessages.filterDialogSelectOccupantType
                        )
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="All">
                  {intl.formatMessage(publicKostMessages.typeAllTypes)}
                </SelectItem>
                <SelectItem value="Male">
                  {intl.formatMessage(publicKostMessages.typeMale)}
                </SelectItem>
                <SelectItem value="Female">
                  {intl.formatMessage(publicKostMessages.typeFemale)}
                </SelectItem>
                <SelectItem value="Mixed">
                  {intl.formatMessage(publicKostMessages.typeMixed)}
                </SelectItem>
              </SelectContent>
            </Select>
          </Field>

          {/* 2. Maksimal Jarak ke Kantor */}
          <Field>
            <FieldLabel htmlFor="filter-max-distance">
              {intl.formatMessage(
                publicKostValueMessages.filterDialogMaxDistance,
                {
                  office:
                    selectedOffice?.name ??
                    intl.formatMessage(
                      publicKostMessages.filterDialogOfficeFallbackCapitalized
                    ),
                }
              )}
            </FieldLabel>
            <Select
              value={distanceMode}
              onValueChange={(val) => {
                if (!val) return;
                setDistanceMode(val);
                if (val === "all") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxDistanceMeters: undefined,
                  }));
                } else if (val !== "custom") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxDistanceMeters: Number(val),
                  }));
                } else {
                  const km = parseFloat(customDistanceKm);
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxDistanceMeters:
                      !isNaN(km) && km > 0 ? Math.round(km * 1000) : undefined,
                  }));
                }
              }}
            >
              <SelectTrigger id="filter-max-distance" className="w-full">
                <SelectValue
                  placeholder={intl.formatMessage(
                    publicKostMessages.filterDialogSelectDistance
                  )}
                >
                  {(val: string | null) =>
                    val
                      ? getDistanceOptionLabel(val)
                      : intl.formatMessage(
                          publicKostMessages.filterDialogSelectDistance
                        )
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">
                  {intl.formatMessage(
                    publicKostMessages.filterDialogDistanceAll
                  )}
                </SelectItem>
                <SelectItem value="1000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogDistanceOption,
                    { km: 1 }
                  )}
                </SelectItem>
                <SelectItem value="2000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogDistanceOption,
                    { km: 2 }
                  )}
                </SelectItem>
                <SelectItem value="3000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogDistanceOption,
                    { km: 3 }
                  )}
                </SelectItem>
                <SelectItem value="5000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogDistanceOption,
                    { km: 5 }
                  )}
                </SelectItem>
                <SelectItem value="custom">
                  {intl.formatMessage(publicKostMessages.filterDialogCustom)}
                </SelectItem>
              </SelectContent>
            </Select>

            {distanceMode === "custom" && (
              <InputGroup className="mt-2">
                <InputGroupInput
                  id="filter-custom-distance-input"
                  type="number"
                  min="0.1"
                  step="0.5"
                  placeholder={intl.formatMessage(
                    publicKostMessages.filterDialogCustomDistancePlaceholder
                  )}
                  value={customDistanceKm}
                  onChange={(e) => {
                    const val = e.target.value;
                    setCustomDistanceKm(val);
                    const km = parseFloat(val);
                    setDraftFilter((prev) => ({
                      ...prev,
                      maxDistanceMeters:
                        !isNaN(km) && km > 0
                          ? Math.round(km * 1000)
                          : undefined,
                    }));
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
              {intl.formatMessage(publicKostMessages.filterDialogMaxPrice)}
            </FieldLabel>
            <Select
              value={priceMode}
              onValueChange={(val) => {
                if (!val) return;
                setPriceMode(val);
                if (val === "all") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxPrice: undefined,
                  }));
                } else if (val !== "custom") {
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxPrice: Number(val),
                  }));
                } else {
                  const num = parseInt(customPriceInput, 10);
                  setDraftFilter((prev) => ({
                    ...prev,
                    maxPrice: !isNaN(num) && num > 0 ? num : undefined,
                  }));
                }
              }}
            >
              <SelectTrigger id="filter-max-price" className="w-full">
                <SelectValue
                  placeholder={intl.formatMessage(
                    publicKostMessages.filterDialogSelectPrice
                  )}
                >
                  {(val: string | null) =>
                    val
                      ? getPriceOptionLabel(val)
                      : intl.formatMessage(
                          publicKostMessages.filterDialogSelectPrice
                        )
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">
                  {intl.formatMessage(publicKostMessages.filterDialogPriceFree)}
                </SelectItem>
                <SelectItem value="1000000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogPriceOption,
                    { price: formatPrice(1000000) }
                  )}
                </SelectItem>
                <SelectItem value="1500000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogPriceOption,
                    { price: formatPrice(1500000) }
                  )}
                </SelectItem>
                <SelectItem value="2000000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogPriceOption,
                    { price: formatPrice(2000000) }
                  )}
                </SelectItem>
                <SelectItem value="2500000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogPriceOption,
                    { price: formatPrice(2500000) }
                  )}
                </SelectItem>
                <SelectItem value="3000000">
                  {intl.formatMessage(
                    publicKostValueMessages.filterDialogPriceOption,
                    { price: formatPrice(3000000) }
                  )}
                </SelectItem>
                <SelectItem value="custom">
                  {intl.formatMessage(publicKostMessages.filterDialogCustom)}
                </SelectItem>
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
                  placeholder={intl.formatMessage(
                    publicKostMessages.filterDialogCustomPricePlaceholder
                  )}
                  value={customPriceInput}
                  onChange={(e) => {
                    const val = e.target.value;
                    setCustomPriceInput(val);
                    const num = parseInt(val, 10);
                    setDraftFilter((prev) => ({
                      ...prev,
                      maxPrice: !isNaN(num) && num > 0 ? num : undefined,
                    }));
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
              {intl.formatMessage(publicKostMessages.filterDialogOnlyAvailable)}
            </Label>
          </div>

          {/* 5. Fasilitas (Dikelompokkan per Kategori) */}
          <div className="space-y-3 pt-2 border-t">
            <FieldLabel className="text-sm font-semibold">
              {intl.formatMessage(publicKostMessages.filterDialogFacilities)}
            </FieldLabel>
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
                {intl.formatMessage(publicKostMessages.filterDialogNoFacilities)}
              </p>
            ) : (
              <div className="space-y-3 max-h-56 overflow-y-auto pr-1">
                {sortedCategories.map((category) => {
                  const items = groupedFacilities[category];
                  if (!items || items.length === 0) return null;
                  const title = CATEGORY_TITLES[category];

                  return (
                    <div key={category} className="space-y-1.5">
                      <span className="text-xs font-medium text-muted-foreground block">
                        {title ? intl.formatMessage(title) : category}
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
                                        (f) => f !== facIdStr,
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
            {intl.formatMessage(publicKostMessages.commonReset)}
          </Button>
          <Button type="button" variant="default" onClick={handleApply}>
            {intl.formatMessage(publicKostMessages.filterDialogApply)}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
