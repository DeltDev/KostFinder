export type KostType = "Male" | "Female" | "Mixed";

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

export type KostSortOption =
  | "distance-asc"
  | "price-asc"
  | "price-desc"
  | "available-desc";

export interface KostExplorerFilterState {
  search: string;
  type: KostType | "All";
  minPrice: number;
  maxPrice: number;
  maxDistanceMeters: number;
  onlyAvailable: boolean;
  facilities: string[];
  sortBy: KostSortOption;
}

