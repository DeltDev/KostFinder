import type { KostType } from "@/components/kosts";

export type ManageListingStatus = "Draft" | "Published" | "Archived";

export interface ManagedKost {
  id: string;
  name: string;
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
  status: ManageListingStatus;
  isOfficialPartner?: boolean;
  ownerName: string;
  createdAt: string;
  updatedAt: string;
}

export interface KostFormData {
  name: string;
  type: KostType;
  address: string;
  area: string;
  description: string;
  latitude: number;
  longitude: number;
  basePriceMonthly: number;
  electricityIncluded: boolean;
  waterIncluded: boolean;
  totalRooms: number;
  availableRooms: number;
  contactWhatsApp: string;
  facilities: string[];
  primaryImage: string;
  isOfficialPartner?: boolean;
  status: ManageListingStatus;
}

