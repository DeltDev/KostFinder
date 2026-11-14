import type {
  KostType,
  ManagedKostItemDto,
  PublicationStatus,
} from "@/api/types.gen";

export type ManageListingStatus = PublicationStatus | "Draft" | "Published" | "Archived";

export interface KostImageItem {
  id?: string;
  url: string;
  thumbnailUrl?: string;
  caption?: string;
  displayOrder: number;
}

export type ManagedKost = ManagedKostItemDto & {
  // Legacy or optional properties for mock/forms fallback
  area?: string;
  latitude?: number;
  longitude?: number;
  gmapsUrl?: string;
  totalRooms?: number;
  contactName?: string;
  contactNumber?: string;
  contactWhatsApp?: string;
  primaryImage?: string;
  images?: string[];
  kostImages?: KostImageItem[];
  facilities?: string[];
  isOfficialPartner?: boolean;
  distanceMeters?: number;
};

export interface KostFormData {
  id?: string;
  name: string;
  type: KostType;
  address: string;
  latitude: number;
  longitude: number;
  gmapsUrl?: string;
  description: string;
  basePriceMonthly?: number;
  electricityIncluded?: boolean;
  waterIncluded?: boolean;
  totalRooms?: number;
  availableRooms?: number;
  contactName: string;
  contactNumber: string;
  contactWhatsApp?: string;
  facilities?: string[];
  facilityIds?: number[];
  primaryImage?: string;
  images?: string[];
  kostImages?: KostImageItem[];
  isOfficialPartner?: boolean;
  status?: ManageListingStatus;
  area?: string;
}
