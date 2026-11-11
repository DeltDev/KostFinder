import type { KostType } from "@/components/kosts";

export interface HrKostListing {
  id: string;
  name: string;
  type: KostType;
  address: string;
  area: string;
  distanceMeters: number;
  basePriceMonthly: number;
  totalRooms: number;
  availableRooms: number;
  contactWhatsApp: string;
  isRecommended: boolean;
  primaryImage: string;
}
