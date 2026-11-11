import type { KostType } from "@/components/kosts";

export type ManageListingStatus = "Draft" | "Published" | "Archived";

export interface KostImageItem {
  id?: string;
  url: string;
  caption?: string;
  displayOrder: number;
}

export interface ManagedKost {
  id: string;
  name: string;
  type: KostType;
  address: string;
  area?: string;
  latitude?: number;
  longitude?: number;
  gmapsUrl?: string;
  distanceMeters: number;
  basePriceMonthly: number;
  electricityIncluded: boolean;
  waterIncluded: boolean;
  totalRooms: number;
  availableRooms: number;
  contactName?: string;
  contactNumber?: string;
  contactWhatsApp: string;
  primaryImage: string;
  images: string[];
  kostImages?: KostImageItem[];
  facilities: string[];
  status: ManageListingStatus;
  isOfficialPartner?: boolean;
  ownerId?: string;
  ownerName: string;
  createdAt: string;
  updatedAt: string;
}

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


