import type { ManagedKostItemDto, PublicationStatus } from "@/api/types.gen";
import type { KostType } from "@/components/kosts";

export type ManageListingStatus = PublicationStatus | "Draft" | "Published" | "Archived";

export interface KostImageItem {
  id?: string;
  url: string;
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
};

export interface KostFormData {
  name: string;
  type: KostType;
  address: string;
  latitude: number;
  longitude: number;
  gmapsUrl?: string;
  description: string;
  basePriceMonthly: number;
  electricityIncluded: boolean;
  waterIncluded: boolean;
  totalRooms: number;
  availableRooms: number;
  contactName: string;
  contactNumber: string;
  contactWhatsApp?: string;
  facilities: string[];
  primaryImage: string;
  images?: string[];
  kostImages?: KostImageItem[];
  isOfficialPartner?: boolean;
  status: ManageListingStatus;
  area?: string;
}

export interface KostReview {
  id: string;
  kostId: string;
  kostName: string;
  kostOwnerId?: string;
  userId: string;
  userName: string;
  userEmail: string;
  rating: number; // 1 - 5
  cleanlinessRating: number; // 1 - 5
  safetyRating: number; // 1 - 5
  comment: string;
  images?: string[];
  createdAt: string;
}


