import { Badge } from "@/components/ui/badge";
import { useAuth } from "@/hooks";
import { Link, useRouterState } from "@tanstack/react-router";
import { Building2, LayoutDashboard, MapPin, Settings, Shield, Users } from "lucide-react";

export function AdminHeader() {
  const { user } = useAuth();
  const routerState = useRouterState();
  const currentPath = routerState.location.pathname;

  const isExactAdmin = currentPath === "/admin" || currentPath === "/admin/";
  const isUsers = currentPath.startsWith("/admin/users");
  const isFacilities = currentPath.startsWith("/admin/facilities");
  const isOffice = currentPath.startsWith("/admin/office");

  return (
    <div className="flex flex-col gap-6">
      {/* Top Banner */}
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

        {/* Current Admin User Profile Pill */}
        <div className="flex items-center gap-2 text-xs bg-muted/40 rounded-lg p-2.5 border self-start sm:self-auto">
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

      {/* Sub-Page Navigation Links (True Page Routes) */}
      <div className="flex items-center gap-2 overflow-x-auto border-b pb-2 scrollbar-none">
        <Link
          to="/admin"
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            isExactAdmin
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <LayoutDashboard className="size-3.5" />
          <span>Ringkasan & Moderasi Kost</span>
        </Link>

        <Link
          to="/admin/users"
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            isUsers
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <Users className="size-3.5" />
          <span>Pengguna & Peran (RBAC)</span>
        </Link>

        <Link
          to="/admin/facilities"
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            isFacilities
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <Settings className="size-3.5" />
          <span>Master Fasilitas</span>
        </Link>

        <Link
          to="/admin/office"
          className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-xs font-medium transition-all whitespace-nowrap ${
            isOffice
              ? "bg-primary text-primary-foreground shadow-2xs font-semibold"
              : "text-muted-foreground hover:bg-muted hover:text-foreground"
          }`}
        >
          <MapPin className="size-3.5" />
          <span>Titik Acuan Kantor</span>
        </Link>
      </div>
    </div>
  );
}

