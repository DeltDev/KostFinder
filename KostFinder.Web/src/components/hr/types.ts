import type { KostType } from "@/api/types.gen";

export interface HrKostListing {
  id: string;
  name: string;
  type: KostType;
  address: string;
  officeName: string;
  distanceMeters: number | null;
  basePriceMonthly: number;
  availableRooms: number;
  ownerName: string | null;
  isRecommended: boolean;
  primaryImage: string;
}
