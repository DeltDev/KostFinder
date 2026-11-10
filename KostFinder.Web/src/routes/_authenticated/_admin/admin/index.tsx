import {
  AdminFacilityTable,
  AdminKostTable,
  AdminOfficeSettings,
  AdminOverview,
  AdminUserTable,
  MOCK_ADMIN_FACILITIES,
  MOCK_ADMIN_LISTINGS,
  MOCK_ADMIN_USERS,
  MOCK_OFFICE_CONFIG,
} from "@/components/admin";
import type {
  AdminFacility,
  AdminKostListing,
  AdminOfficeConfig,
  AdminUser,
} from "@/components/admin";
import { Badge } from "@/components/ui/badge";
import { useAuth } from "@/hooks";
import { createFileRoute } from "@tanstack/react-router";
import {
  Building2,
  LayoutDashboard,
  MapPin,
  Settings,
  Shield,
  Users,
} from "lucide-react";
import { useState } from "react";

export const Route = createFileRoute("/_authenticated/_admin/admin/")({
  component: AdminPage,
});

type AdminTab = "overview" | "listings" | "users" | "facilities" | "office";

function AdminPage() {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState<AdminTab>("overview");

  // Local state for admin operations
  const [listings, setListings] =
    useState<AdminKostListing[]>(MOCK_ADMIN_LISTINGS);
  const [users, setUsers] = useState<AdminUser[]>(MOCK_ADMIN_USERS);
  const [facilities, setFacilities] = useState<AdminFacility[]>(
    MOCK_ADMIN_FACILITIES
  );
  const [officeConfig, setOfficeConfig] =
    useState<AdminOfficeConfig>(MOCK_OFFICE_CONFIG);

  const pendingCount = listings.filter(
    (l) => l.status === "PendingApproval"
  ).length;

  return (
    <div className="container mx-auto flex flex-col gap-8 p-4 py-8 md:p-8">
      {/* Header Bar */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-6">
        <div className="flex flex-col gap-1">
          <div className="flex items-center gap-2">
            <div className="flex size-7 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Shield className="size-4" />
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
              Admin & GA Portal
            </h1>
            <Badge
              variant="outline"
              className="border-primary/40 bg-primary/10 text-primary text-xs font-semibold"
            >
              Control Center
            </Badge>
          </div>
          <p className="text-xs sm:text-sm text-muted-foreground">
            Kelola moderasi listing kost, otorisasi peran pengguna (RBAC),
            master data fasilitas, dan titik acuan kantor Formulatrix.
          </p>
        </div>

        {/* Current Admin Identity */}
        <div className="flex items-center gap-2 text-xs bg-muted/40 rounded-lg p-2.5 border">
          <div className="flex size-8 items-center justify-center rounded-full bg-primary text-primary-foreground font-bold">
            {user?.fullName?.charAt(0) || "A"}
          </div>
          <div className="flex flex-col">
            <span className="font-semibold text-foreground">
              {user?.fullName || "Administrator"}
            </span>
            <span className="text-[11px] text-muted-foreground">
              {user?.email || "admin@formulatrix.com"}
            </span>
          </div>
        </div>
      </div>

      {/* Admin Tab Navigation */}
      <div className="flex items-center gap-2 overflow-x-auto border-b pb-2 scrollbar-none">
        <button
          type="button"
          onClick={() => setActiveTab("overview")}
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            activeTab === "overview"
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <LayoutDashboard className="size-3.5" />
          <span>Ringkasan</span>
        </button>

        <button
          type="button"
          onClick={() => setActiveTab("listings")}
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            activeTab === "listings"
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <Building2 className="size-3.5" />
          <span>Moderasi Kost</span>
          {pendingCount > 0 && (
            <span
              className={`flex size-4 items-center justify-center rounded-full text-[10px] font-bold ${
                activeTab === "listings"
                  ? "bg-primary-foreground text-primary"
                  : "bg-amber-500 text-white"
              }`}
            >
              {pendingCount}
            </span>
          )}
        </button>

        <button
          type="button"
          onClick={() => setActiveTab("users")}
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            activeTab === "users"
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <Users className="size-3.5" />
          <span>Pengguna & Role</span>
        </button>

        <button
          type="button"
          onClick={() => setActiveTab("facilities")}
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            activeTab === "facilities"
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <Settings className="size-3.5" />
          <span>Master Fasilitas</span>
        </button>

        <button
          type="button"
          onClick={() => setActiveTab("office")}
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            activeTab === "office"
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <MapPin className="size-3.5" />
          <span>Koordinat Kantor FMLX</span>
        </button>
      </div>

      {/* Tab Panels */}
      <div className="flex flex-col">
        {activeTab === "overview" && (
          <AdminOverview
            listings={listings}
            users={users}
            onNavigateTab={setActiveTab}
          />
        )}

        {activeTab === "listings" && (
          <AdminKostTable
            listings={listings}
            onUpdateListings={setListings}
          />
        )}

        {activeTab === "users" && (
          <AdminUserTable users={users} onUpdateUsers={setUsers} />
        )}

        {activeTab === "facilities" && (
          <AdminFacilityTable
            facilities={facilities}
            onUpdateFacilities={setFacilities}
          />
        )}

        {activeTab === "office" && (
          <AdminOfficeSettings
            config={officeConfig}
            onUpdateConfig={setOfficeConfig}
          />
        )}
      </div>
    </div>
  );
}

