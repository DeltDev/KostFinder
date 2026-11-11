export type UserRole = "Admin" | "HumanResources" | "KostOwner" | "User";

export interface ManagedUser {
  id: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  role: UserRole;
  status: "Active" | "Suspended";
  joinedAt: string;
  propertiesCount: number;
}

// Backward-compatible aliases
export type AdminRole = UserRole;
export type AdminUser = ManagedUser;

