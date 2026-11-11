import type { UserResponseDto } from "@/api/types.gen";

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

export function mapUserResponseDtoToManagedUser(
  dto: UserResponseDto,
): ManagedUser {
  return {
    id: dto.id ?? "",
    fullName: dto.fullName ?? "",
    email: dto.email ?? "",
    phoneNumber: "-",
    role: (dto.role as UserRole) ?? "User",
    status: "Active",
    joinedAt: dto.createdAt ?? new Date().toISOString(),
    propertiesCount: 0,
  };
}

// Backward-compatible aliases
export type AdminRole = UserRole;
export type AdminUser = ManagedUser;
