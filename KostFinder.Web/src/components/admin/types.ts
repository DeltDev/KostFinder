export type ListingStatus =
  "Published" | "PendingApproval" | "Rejected" | "Archived";

export type AdminRole = "Admin" | "HumanResources" | "KostOwner" | "User";

export interface AdminKostListing {
  id: string;
  name: string;
  type: "Male" | "Female" | "Mixed";
  ownerId?: string;
  ownerName: string;
  ownerEmail?: string;
  ownerPhone?: string;
  address: string;
  area: string;
  basePriceMonthly: number;
  totalRooms: number;
  availableRooms: number;
  status: ListingStatus;
  distanceMeters: number;
  createdAt: string;
}

export interface AdminUser {
  id: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  role: AdminRole;
  status: "Active" | "Suspended";
  joinedAt: string;
  propertiesCount: number;
}

export interface AdminFacility {
  id: number;
  name: string;
  category: "Room" | "Shared" | "Environment" | "Policy";
  iconName: string;
  kostCount: number;
}

export interface OfficeBranch {
  id: string;
  name: string;
  code: string;
  city: string;
  address: string;
  latitude: number;
  longitude: number;
  radiusKm: number;
  isPrimary: boolean;
  phoneNumber?: string;
  employeeCount?: number;
  status: "Active" | "Inactive";
  updatedAt: string;
  updatedBy: string;
}

export interface AdminOfficeConfig {
  officeName: string;
  address: string;
  latitude: number;
  longitude: number;
  radiusKm: number;
  updatedAt: string;
  updatedBy: string;
}
