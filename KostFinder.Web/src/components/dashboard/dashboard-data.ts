import { dashboardMessages } from "@/i18n/messages/dashboard";
import {
  Building2,
  LayoutGrid,
  LockKeyhole,
  MapPin,
  MessageSquareQuote,
  Plus,
  Settings,
  Sparkles,
  Star,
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

function daysAgo(days: number): string {
  const date = new Date();
  date.setDate(date.getDate() - days);
  return date.toISOString();
}

export const ownerKosts: DashboardKost[] = [
  {
    id: "kost-griya-salatiga",
    name: "Kost Griya Salatiga",
    address: "Jl. Diponegoro No. 42, Salatiga",
    status: "public",
    availableRooms: 6,
    totalRooms: 10,
    monthlyPrice: 1_450_000,
  },
  {
    id: "kost-arum-residence",
    name: "Kost Arum Residence",
    address: "Jl. Kartini No. 18, Salatiga",
    status: "public",
    availableRooms: 3,
    totalRooms: 8,
    monthlyPrice: 1_250_000,
  },
  {
    id: "kost-banyu-biru",
    name: "Kost Banyu Biru",
    address: "Jl. Setiabudi No. 7, Semarang",
    status: "private",
    availableRooms: 5,
    totalRooms: 6,
    monthlyPrice: 1_650_000,
  },
  {
    id: "kost-cendana",
    name: "Kost Cendana",
    address: "Jl. Ahmad Yani No. 25, Salatiga",
    status: "public",
    availableRooms: 0,
    totalRooms: 4,
    monthlyPrice: 1_100_000,
  },
];

const ownerTotalRooms = ownerKosts.reduce(
  (total, kost) => total + kost.totalRooms,
  0,
);
const ownerAvailableRooms = ownerKosts.reduce(
  (total, kost) => total + kost.availableRooms,
  0,
);

export const ownerSummary = {
  totalKosts: ownerKosts.length,
  publicCount: ownerKosts.filter((kost) => kost.status === "public").length,
  privateCount: ownerKosts.filter((kost) => kost.status === "private").length,
  totalRooms: ownerTotalRooms,
  availableRooms: ownerAvailableRooms,
  occupiedRooms: ownerTotalRooms - ownerAvailableRooms,
  averageRating: 4.6,
  reviewCount: 18,
};

export const ownerRecentReviews: DashboardReview[] = [
  {
    id: "review-ratna",
    reviewerName: "Ratna Puspita",
    kostName: "Kost Griya Salatiga",
    rating: 5,
    comment:
      "Kamar bersih, air panas stabil, dan pemilik sangat responsif.",
    createdAt: daysAgo(2),
  },
  {
    id: "review-dimas",
    reviewerName: "Dimas Prakoso",
    kostName: "Kost Arum Residence",
    rating: 4,
    comment: "Lokasi dekat kampus, tetapi parkir motor agak terbatas.",
    createdAt: daysAgo(4),
  },
  {
    id: "review-sari",
    reviewerName: "Sari Wulandari",
    kostName: "Kost Banyu Biru",
    rating: 2,
    comment: "Wi-Fi sering terputus di lantai dua dan perlu dipasang ulang.",
    createdAt: daysAgo(6),
  },
  {
    id: "review-yoga",
    reviewerName: "Yoga Pratama",
    kostName: "Kost Griya Salatiga",
    rating: 5,
    comment: "Lingkungan tenang, dapur bersih, cocok untuk bekerja.",
    createdAt: daysAgo(9),
  },
];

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

export const hrSummary = {
  totalKosts: 48,
  publicCount: 39,
  privateCount: 9,
  unassignedCount: 5,
  availableRooms: 126,
  totalRooms: 214,
  lowReviewCount: 6,
};

export const hrActionItems: DashboardActionItem[] = [
  {
    id: "unassigned",
    title: dashboardMessages.hrActionUnassignedTitle,
    description: dashboardMessages.hrActionUnassignedDescription,
    count: hrSummary.unassignedCount,
    href: "/manage/kosts",
    icon: Building2,
  },
  {
    id: "private",
    title: dashboardMessages.hrActionPrivateTitle,
    description: dashboardMessages.hrActionPrivateDescription,
    count: 3,
    href: "/manage/kosts",
    icon: LockKeyhole,
  },
  {
    id: "reviews",
    title: dashboardMessages.hrActionReviewsTitle,
    description: dashboardMessages.hrActionReviewsDescription,
    count: hrSummary.lowReviewCount,
    href: "/manage/reviews",
    icon: Star,
  },
  {
    id: "recommendations",
    title: dashboardMessages.hrActionRecommendationsTitle,
    description: dashboardMessages.hrActionRecommendationsDescription,
    count: 2,
    href: "/hr/recommendations",
    icon: Sparkles,
  },
];

export const hrLowRatingReviews: DashboardReview[] = [
  {
    id: "hr-review-sari",
    reviewerName: "Sari Wulandari",
    kostName: "Kost Banyu Biru",
    rating: 2,
    comment: "Wi-Fi sering terputus di lantai dua dan perlu dipasang ulang.",
    createdAt: daysAgo(1),
  },
  {
    id: "hr-review-andi",
    reviewerName: "Andi Setiawan",
    kostName: "Kost Melati",
    rating: 1,
    comment:
      "Kamar mandi tidak sesuai foto dan airnya keruh saat malam.",
    createdAt: daysAgo(3),
  },
  {
    id: "hr-review-maya",
    reviewerName: "Maya Lestari",
    kostName: "Kost Cendana",
    rating: 2,
    comment: "Kebersihan area bersama kurang terjaga sejak bulan lalu.",
    createdAt: daysAgo(5),
  },
];

export const hrRecommendations: DashboardRecommendedKost[] = [
  {
    id: "hr-recommendation-griya",
    name: "Kost Griya Salatiga",
    area: "Salatiga · Diponegoro",
    distanceKm: 1.2,
    availableRooms: 6,
    monthlyPrice: 1_450_000,
    rating: 4.8,
  },
  {
    id: "hr-recommendation-arum",
    name: "Kost Arum Residence",
    area: "Salatiga · Kartini",
    distanceKm: 1.6,
    availableRooms: 3,
    monthlyPrice: 1_250_000,
    rating: 4.6,
  },
  {
    id: "hr-recommendation-banyu",
    name: "Kost Banyu Biru",
    area: "Semarang · Setiabudi",
    distanceKm: 2.4,
    availableRooms: 5,
    monthlyPrice: 1_650_000,
    rating: 4.4,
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

export const adminSummary = {
  totalUsers: 128,
  newUsersThisMonth: 7,
  totalKosts: 48,
  publicCount: 39,
  privateCount: 9,
  activeOffices: 3,
  cityCount: 3,
  facilityCount: 24,
};

export const adminHealthItems: DashboardActionItem[] = [
  {
    id: "unassigned",
    title: dashboardMessages.adminHealthUnassignedTitle,
    description: dashboardMessages.adminHealthUnassignedDescription,
    count: 5,
    href: "/manage/kosts",
    icon: Building2,
  },
  {
    id: "private",
    title: dashboardMessages.adminHealthPrivateTitle,
    description: dashboardMessages.adminHealthPrivateDescription,
    count: adminSummary.privateCount,
    href: "/manage/kosts",
    icon: LockKeyhole,
  },
  {
    id: "reviews",
    title: dashboardMessages.adminHealthReviewsTitle,
    description: dashboardMessages.adminHealthReviewsDescription,
    count: 6,
    href: "/manage/reviews",
    icon: Star,
  },
  {
    id: "offices",
    title: dashboardMessages.adminHealthOfficesTitle,
    description: dashboardMessages.adminHealthOfficesDescription,
    count: 1,
    href: "/admin/office",
    icon: MapPin,
  },
];

export const adminRoleDistribution: DashboardRoleShare[] = [
  { role: "user", count: 96 },
  { role: "owner", count: 22 },
  { role: "hr", count: 6 },
  { role: "admin", count: 4 },
];

export const adminRecentUsers: DashboardUser[] = [
  {
    id: "user-nadia",
    fullName: "Nadia Kusuma",
    email: "nadia.kusuma@formulatrix.com",
    role: "user",
    joinedAt: daysAgo(1),
  },
  {
    id: "user-bagas",
    fullName: "Bagas Prasetyo",
    email: "bagas.prasetyo@formulatrix.com",
    role: "owner",
    joinedAt: daysAgo(3),
  },
  {
    id: "user-intan",
    fullName: "Intan Maharani",
    email: "intan.maharani@formulatrix.com",
    role: "hr",
    joinedAt: daysAgo(5),
  },
  {
    id: "user-raka",
    fullName: "Raka Firmansyah",
    email: "raka.firmansyah@formulatrix.com",
    role: "user",
    joinedAt: daysAgo(8),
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
