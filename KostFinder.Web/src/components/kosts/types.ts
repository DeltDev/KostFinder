import type { KostType, PublicReviewDto, ReviewImageDto } from "@/api/types.gen";

export type { KostType };

/** A review as the public kost page sees it, exactly as the backend returns it. */
export type KostReviewItem = PublicReviewDto;

/** One photo of a review: a stored image and its thumbnail, with a required caption. */
export type KostReviewImage = ReviewImageDto;

export interface KostFacility {
  id: string;
  name: string;
  category: "Room" | "Shared" | "Policy";
  iconName?: string;
}

/** One kost's precomputed distance to an office, mirroring KostOfficeDistanceDto from the API. */
export interface KostOfficeDistanceItem {
  officeId: string;
  officeName?: string;
  distanceMeters: number;
}

export interface KostItem {
  id: string;
  name: string;
  slug: string;
  type: KostType;
  address: string;
  area: string;
  distanceMeters: number;
  officeDistances: KostOfficeDistanceItem[];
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

/** The subset of a featured kost the landing carousel renders, mapped from FeaturedKostDto. */
export interface FeaturedKostCardItem {
  id: string;
  name: string;
  type: KostType;
  address: string;
  primaryImage: string;
  distanceMeters: number;
  basePriceMonthly: number;
  availableRooms: number;
  facilities: string[];
  contactNumber: string;
}

/** One carousel slide: an office and its three nearest available kosts. */
export interface FeaturedOfficeGroup {
  officeId: string;
  officeName: string;
  city: string;
  /** Derived from officeName; the featured API intentionally has no branchLabel field. */
  branchLabel?: string;
  title: string;
  kosts: FeaturedKostCardItem[];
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

/**
 * Averages over the reviews the client has loaded, not over every review of the kost: the public
 * listing is paged (five reviews per page) and has no aggregate endpoint yet.
 *
 * TODO(backend): replace this page-based approximation with a summary endpoint.
 */
export interface KostReviewSummary {
  /** Average overall rating; 0 when nothing is loaded or no review carries a rating. */
  averageRating: number;
  /** Average cleanliness rating, or null when no loaded review rated it. */
  cleanlinessRating: number | null;
  /** Average safety rating, or null when no loaded review rated it. */
  safetyRating: number | null;
  /** Number of reviews the averages were computed from (the loaded pages). */
  totalReviews: number;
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

