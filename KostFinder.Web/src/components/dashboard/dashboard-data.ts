import { dashboardMessages } from "@/i18n/messages/dashboard";
import {
  Building2,
  LayoutGrid,
  MapPin,
  MessageSquareQuote,
  Plus,
  Settings,
  Sparkles,
  Users,
} from "lucide-react";
import type { LucideIcon } from "lucide-react";
import type { MessageDescriptor } from "react-intl";

export type DashboardRoute =
  | "/"
  | "/manage/kosts"
  | "/manage/kosts/create"
  | "/manage/reviews"
  | "/hr/recommendations"
  | "/admin/users"
  | "/admin/facilities"
  | "/admin/office";

export type DashboardUserRole = "user" | "owner" | "hr" | "admin";

export interface DashboardKost {
  id: string;
  name: string;
  address: string;
  status: "public" | "private";
  availableRooms: number;
  totalRooms: number;
  monthlyPrice: number;
}

export interface DashboardReview {
  id: string;
  reviewerName: string;
  kostName: string;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface DashboardQuickAction {
  id: string;
  label: MessageDescriptor;
  description: MessageDescriptor;
  href: DashboardRoute;
  icon: LucideIcon;
}

export interface DashboardActionItem {
  id: string;
  title: MessageDescriptor;
  description: MessageDescriptor;
  count: number;
  href: DashboardRoute;
  icon: LucideIcon;
}

export interface DashboardRecommendedKost {
  id: string;
  name: string;
  area: string;
  distanceKm: number;
  availableRooms: number;
  monthlyPrice: number;
  rating: number;
}

export interface DashboardUser {
  id: string;
  fullName: string;
  email: string;
  role: DashboardUserRole;
  joinedAt: string;
}

export interface DashboardRoleShare {
  role: DashboardUserRole;
  count: number;
}

export const roleLabelMessages: Record<DashboardUserRole, MessageDescriptor> = {
  user: dashboardMessages.roleUser,
  owner: dashboardMessages.roleOwner,
  hr: dashboardMessages.roleHr,
  admin: dashboardMessages.roleAdmin,
};

export const ownerQuickActions: DashboardQuickAction[] = [
  {
    id: "add-kost",
    label: dashboardMessages.ownerQuickAddKost,
    description: dashboardMessages.ownerQuickAddKostDescription,
    href: "/manage/kosts/create",
    icon: Plus,
  },
  {
    id: "manage-kosts",
    label: dashboardMessages.quickManageKosts,
    description: dashboardMessages.quickManageKostsDescription,
    href: "/manage/kosts",
    icon: Building2,
  },
  {
    id: "reviews",
    label: dashboardMessages.ownerQuickReviews,
    description: dashboardMessages.ownerQuickReviewsDescription,
    href: "/manage/reviews",
    icon: MessageSquareQuote,
  },
  {
    id: "catalog",
    label: dashboardMessages.quickCatalog,
    description: dashboardMessages.quickCatalogDescription,
    href: "/",
    icon: LayoutGrid,
  },
];

export const hrQuickActions: DashboardQuickAction[] = [
  {
    id: "manage-kosts",
    label: dashboardMessages.quickManageKosts,
    description: dashboardMessages.quickManageKostsDescription,
    href: "/manage/kosts",
    icon: Building2,
  },
  {
    id: "recommendations",
    label: dashboardMessages.hrQuickRecommendations,
    description: dashboardMessages.hrQuickRecommendationsDescription,
    href: "/hr/recommendations",
    icon: Sparkles,
  },
  {
    id: "reviews",
    label: dashboardMessages.hrQuickReviews,
    description: dashboardMessages.hrQuickReviewsDescription,
    href: "/manage/reviews",
    icon: MessageSquareQuote,
  },
  {
    id: "catalog",
    label: dashboardMessages.quickCatalog,
    description: dashboardMessages.quickCatalogDescription,
    href: "/",
    icon: LayoutGrid,
  },
];

export const adminQuickActions: DashboardQuickAction[] = [
  {
    id: "users",
    label: dashboardMessages.adminQuickUsers,
    description: dashboardMessages.adminQuickUsersDescription,
    href: "/admin/users",
    icon: Users,
  },
  {
    id: "facilities",
    label: dashboardMessages.adminQuickFacilities,
    description: dashboardMessages.adminQuickFacilitiesDescription,
    href: "/admin/facilities",
    icon: Settings,
  },
  {
    id: "offices",
    label: dashboardMessages.adminQuickOffices,
    description: dashboardMessages.adminQuickOfficesDescription,
    href: "/admin/office",
    icon: MapPin,
  },
  {
    id: "reviews",
    label: dashboardMessages.adminQuickReviews,
    description: dashboardMessages.adminQuickReviewsDescription,
    href: "/manage/reviews",
    icon: MessageSquareQuote,
  },
];
