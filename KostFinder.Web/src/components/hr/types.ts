import type { KostType } from "@/components/kosts";

export interface HrPartnerListing {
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
  isVerified: boolean;
  notesForNewHires: string;
  primaryImage: string;
}

export interface OnboardingKitSummary {
  preparedBy: string;
  department: string;
  targetBatch: string;
  generatedDate: string;
  totalRecommendations: number;
}

