export interface RoomFacility {
  id: number;
  name: string;
  iconName?: string;
}

export interface RoomImageItem {
  id?: string;
  imagePath: string;
  thumbnailPath?: string;
  caption?: string;
  displayOrder: number;
}

export interface RoomTier {
  id: string;
  kostId: string;
  name: string;
  availableRooms: number;
  priceMonthly: number;
  length?: number | null;
  width?: number | null;
  description?: string;
  createdAt?: string;
  updatedAt?: string | null;
  images: RoomImageItem[];
  facilities: RoomFacility[];
}

export interface RoomFormData {
  name: string;
  availableRooms: number;
  priceMonthly: number;
  length?: number | null;
  width?: number | null;
  description?: string;
  facilityIds: number[];
  images: RoomImageItem[];
}

