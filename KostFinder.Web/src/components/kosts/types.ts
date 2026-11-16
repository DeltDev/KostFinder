import type { KostType } from "@/api/types.gen";

export type { KostType };

export interface KostFacility {
  id: string;
  name: string;
  category: "Room" | "Shared" | "Policy";
  iconName?: string;
}

export interface KostItem {
  id: string;
  name: string;
  slug: string;
  type: KostType;
  address: string;
  area: string;
  distanceMeters: number;
  basePriceMonthly: number;
  electricityIncluded: boolean;
  waterIncluded: boolean;
  totalRooms: number;
  availableRooms: number;
  contactWhatsApp: string;
  primaryImage: string;
  images: string[];
  facilities: string[];
  latitude: number;
  longitude: number;
  description: string;
  isRecommended?: boolean;
}

export interface KostFilterState {
  searchQuery: string;
  type: KostType | "All";
  maxDistanceKm: number | null;
  minPrice: number | null;
  maxPrice: number | null;
  selectedFacilities: string[];
  sortBy: "distance-asc" | "price-asc" | "price-desc";
}

export type KostSortBy = "distance" | "price" | "available";
export type KostSortDirection = "asc" | "desc";

export interface KostSortOption {
  sortBy: KostSortBy;
  sortDirection: KostSortDirection;
}

export interface KostExplorerFilterState {
  search: string;
  type: KostType | "All";
  minPrice?: number;
  maxPrice?: number;
  maxDistanceMeters?: number;
  onlyAvailable: boolean;
  facilities: string[];
  sortBy: KostSortBy;
  sortDirection: KostSortDirection;
}

