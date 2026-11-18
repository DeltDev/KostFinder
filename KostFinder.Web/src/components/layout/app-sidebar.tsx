import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarGroup,
  SidebarGroupContent,
  SidebarGroupLabel,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarRail,
  SidebarSeparator,
} from "@/components/ui/sidebar";
import { useAuth } from "@/hooks";
import { Link, useRouterState } from "@tanstack/react-router";
import {
  Building2,
  Globe,
  LayoutDashboard,
  LogOut,
  MapPin,
  MessageSquareQuote,
  Settings,
  Sparkles,
  Star,
  UserRound,
  Users,
} from "lucide-react";
import * as React from "react";

export function AppSidebar({ ...props }: React.ComponentProps<typeof Sidebar>) {
  const { user, logout } = useAuth();
  const routerState = useRouterState();
  const currentPath = routerState.location.pathname;

  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin");
  const isHr =
    roles.includes("humanresources") || roles.includes("hr") || isAdmin;
  const isOwner = roles.includes("kostowner") || isHr || isAdmin;

  const primaryRole = user?.roles?.[0] || (isAdmin ? "Admin" : "Kost-Owner");

  return (
    <Sidebar collapsible="icon" {...props}>
      {/* Sidebar Header: App Brand & User Role */}
      <SidebarHeader>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton
              size="lg"
              render={<Link to="/dashboard" />}
              className="data-open:bg-sidebar-accent data-open:text-sidebar-accent-foreground"
            >
              <div className="flex aspect-square size-8 items-center justify-center rounded-lg bg-primary text-primary-foreground">
                <Building2 className="size-4" />
              </div>
              <div className="grid flex-1 text-left text-sm leading-tight">
                <span className="truncate font-extrabold text-foreground">
                  KostFinder
                </span>
                <span className="truncate text-xs text-muted-foreground">
                  {primaryRole}
                </span>
              </div>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarHeader>

      <SidebarSeparator />

      {/* Sidebar Content: Navigation Sections */}
      <SidebarContent>
        {/* Group 1: Menu Utama */}
        <SidebarGroup>
          <SidebarGroupLabel>Menu Utama</SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/dashboard" />}
                  isActive={
                    currentPath === "/dashboard" ||
                    currentPath === "/dashboard/"
                  }
                  tooltip="Dashboard Hub"
                >
                  <LayoutDashboard />
                  <span>Dashboard Hub</span>
                </SidebarMenuButton>
              </SidebarMenuItem>

              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/" />}
                  tooltip="Katalog Pencarian Publik"
                >
                  <Globe />
                  <span>Katalog Pencarian</span>
                </SidebarMenuButton>
              </SidebarMenuItem>
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>

        {/* Group 2: Kelola Properti (Owner, HR, Admin) */}
        {isOwner && (
          <SidebarGroup>
            <SidebarGroupLabel>Kelola Properti</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/manage/kosts" />}
                    isActive={
                      currentPath === "/manage/kosts" ||
                      currentPath === "/manage/kosts/"
                    }
                    tooltip={isAdmin || isHr ? "Kelola & Delegasi Kost" : "Daftar Kost Saya"}
                  >
                    <Building2 />
                    <span>{isAdmin || isHr ? "Kelola & Delegasi Kost" : "Daftar Kost Saya"}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/manage/reviews" />}
                    isActive={
                      currentPath === "/manage/reviews" ||
                      currentPath === "/manage/reviews/"
                    }
                    tooltip={isAdmin || isHr ? "Ulasan & Moderasi" : "Ulasan Penghuni"}
                  >
                    <MessageSquareQuote />
                    <span>{isAdmin || isHr ? "Ulasan & Moderasi" : "Ulasan Penghuni"}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 3: HR Onboarding (HR, Admin) */}
        {isHr && (
          <SidebarGroup>
            <SidebarGroupLabel>HR Onboarding</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/hr/recommendations" />}
                    isActive={currentPath.startsWith("/hr/recommendations")}
                    tooltip="Rekomendasi Kos HR"
                  >
                    <Sparkles />
                    <span>Rekomendasi Kos HR</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 4: Admin & GA Center (Admin Only) */}
        {isAdmin && (
          <SidebarGroup>
            <SidebarGroupLabel>Admin & GA Center</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/users" />}
                    isActive={currentPath.startsWith("/admin/users")}
                    tooltip="Pengguna & Role (RBAC)"
                  >
                    <Users />
                    <span>Pengguna & Role (RBAC)</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/facilities" />}
                    isActive={currentPath.startsWith("/admin/facilities")}
                    tooltip="Master Fasilitas"
                  >
                    <Settings />
                    <span>Master Fasilitas</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/office" />}
                    isActive={currentPath.startsWith("/admin/office")}
                    tooltip="Cabang Kantor FMLX"
                  >
                    <MapPin />
                    <span>Cabang Kantor FMLX</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 5: Akun Saya */}
        <SidebarGroup>
          <SidebarGroupLabel>Akun</SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/account/profile" />}
                  isActive={currentPath.startsWith("/account/profile")}
                  tooltip="Akun Saya"
                >
                  <UserRound />
                  <span>Akun Saya</span>
                </SidebarMenuButton>
              </SidebarMenuItem>

              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/account/reviews" />}
                  isActive={currentPath.startsWith("/account/reviews")}
                  tooltip="Review Saya"
                >
                  <Star />
                  <span>Review Saya</span>
                </SidebarMenuButton>
              </SidebarMenuItem>
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>
      </SidebarContent>

      <SidebarSeparator />

      {/* Sidebar Footer: User Profile & Controls */}
      <SidebarFooter>
        <SidebarMenu>
          <SidebarMenuItem>
            <div className="flex items-center gap-2 p-1.5 min-w-0 group-data-[collapsible=icon]:hidden">
              <div className="flex size-7 items-center justify-center rounded-full bg-primary text-primary-foreground text-xs font-bold shrink-0">
                {user?.fullName?.charAt(0) || "U"}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-xs font-semibold text-foreground truncate">
                  {user?.fullName || "User"}
                </span>
                <span className="text-[10px] text-muted-foreground truncate">
                  {user?.email}
                </span>
              </div>
            </div>
          </SidebarMenuItem>

          <SidebarMenuItem>
            <AlertDialog>
              <AlertDialogTrigger
                render={
                  <SidebarMenuButton
                    tooltip="Keluar Akun"
                    className="text-destructive hover:bg-destructive/10 hover:text-destructive"
                  />
                }
              >
                <LogOut />
                <span>Keluar Akun</span>
              </AlertDialogTrigger>
              <AlertDialogContent>
                <AlertDialogHeader>
                  <AlertDialogTitle>Konfirmasi Keluar</AlertDialogTitle>
                  <AlertDialogDescription>
                    Apakah Anda yakin ingin keluar dari akun? Sesi Anda akan
                    berakhir.
                  </AlertDialogDescription>
                </AlertDialogHeader>
                <AlertDialogFooter>
                  <AlertDialogCancel>Batal</AlertDialogCancel>
                  <AlertDialogAction variant="destructive" onClick={logout}>
                    Keluar
                  </AlertDialogAction>
                </AlertDialogFooter>
              </AlertDialogContent>
            </AlertDialog>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarFooter>

      {/* Expand/Collapse Draggable Rail */}
      <SidebarRail />
    </Sidebar>
  );
}
