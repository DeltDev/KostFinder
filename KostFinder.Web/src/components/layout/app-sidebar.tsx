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
import { navMessages } from "@/i18n/messages/portal";
import { getPortalRole } from "@/lib/portal-role";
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
import { useIntl } from "react-intl";
import { LogoutConfirmDialog } from "./logout-confirm-dialog";

export function AppSidebar({ ...props }: React.ComponentProps<typeof Sidebar>) {
  const intl = useIntl();
  const { user } = useAuth();
  const routerState = useRouterState();
  const currentPath = routerState.location.pathname;
  const [isLogoutOpen, setIsLogoutOpen] = React.useState(false);

  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const portalRole = getPortalRole(user?.roles);
  const isAdmin = roles.includes("admin");
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const isOwner = roles.includes("kostowner") || isHr || isAdmin;

  return (
    <Sidebar collapsible="icon" {...props}>
      {/* Sidebar Header: App Brand */}
      <SidebarHeader className="h-14 justify-center px-4">
        <Link
          to={portalRole ? "/dashboard" : "/"}
          className="font-semibold text-base tracking-tight text-foreground transition-colors hover:text-primary group-data-[collapsible=icon]:hidden"
        >
          KostFinder
        </Link>
      </SidebarHeader>

      <SidebarSeparator />

      {/* Sidebar Content: Navigation Sections */}
      <SidebarContent>
        {/* Group 1: Menu Utama */}
        <SidebarGroup>
          <SidebarGroupLabel>
            {intl.formatMessage(navMessages.groupMain)}
          </SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              {portalRole ? (
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/dashboard" />}
                    isActive={
                      currentPath === "/dashboard" ||
                      currentPath === "/dashboard/"
                    }
                    tooltip={intl.formatMessage(navMessages.dashboard)}
                  >
                    <LayoutDashboard />
                    <span>{intl.formatMessage(navMessages.dashboard)}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              ) : null}

              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/" />}
                  tooltip={intl.formatMessage(navMessages.catalogTooltip)}
                >
                  <Globe />
                  <span>{intl.formatMessage(navMessages.catalog)}</span>
                </SidebarMenuButton>
              </SidebarMenuItem>
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>

        {/* Group 2: Kelola Properti (Owner, HR, Admin) */}
        {isOwner && (
          <SidebarGroup>
            <SidebarGroupLabel>
              {intl.formatMessage(navMessages.groupManage)}
            </SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/manage/kosts" />}
                    isActive={
                      currentPath === "/manage/kosts" ||
                      currentPath === "/manage/kosts/"
                    }
                    tooltip={intl.formatMessage(
                      isAdmin || isHr
                        ? navMessages.manageKostsAdmin
                        : navMessages.manageKostsOwner,
                    )}
                  >
                    <Building2 />
                    <span>
                      {intl.formatMessage(
                        isAdmin || isHr
                          ? navMessages.manageKostsAdmin
                          : navMessages.manageKostsOwner,
                      )}
                    </span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/manage/reviews" />}
                    isActive={
                      currentPath === "/manage/reviews" ||
                      currentPath === "/manage/reviews/"
                    }
                    tooltip={intl.formatMessage(
                      isAdmin || isHr
                        ? navMessages.reviewsAdmin
                        : navMessages.reviewsOwner,
                    )}
                  >
                    <MessageSquareQuote />
                    <span>
                      {intl.formatMessage(
                        isAdmin || isHr
                          ? navMessages.reviewsAdmin
                          : navMessages.reviewsOwner,
                      )}
                    </span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 3: HR Onboarding (HR Only) */}
        {isHr && (
          <SidebarGroup>
            <SidebarGroupLabel>
              {intl.formatMessage(navMessages.groupHr)}
            </SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/hr/recommendations" />}
                    isActive={currentPath.startsWith("/hr/recommendations")}
                    tooltip={intl.formatMessage(navMessages.hrRecommendations)}
                  >
                    <Sparkles />
                    <span>{intl.formatMessage(navMessages.hrRecommendations)}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 4: Admin & GA Center (Admin Only) */}
        {isAdmin && (
          <SidebarGroup>
            <SidebarGroupLabel>
              {intl.formatMessage(navMessages.groupAdmin)}
            </SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/users" />}
                    isActive={currentPath.startsWith("/admin/users")}
                    tooltip={intl.formatMessage(navMessages.users)}
                  >
                    <Users />
                    <span>{intl.formatMessage(navMessages.users)}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/facilities" />}
                    isActive={currentPath.startsWith("/admin/facilities")}
                    tooltip={intl.formatMessage(navMessages.facilities)}
                  >
                    <Settings />
                    <span>{intl.formatMessage(navMessages.facilities)}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>

                <SidebarMenuItem>
                  <SidebarMenuButton
                    render={<Link to="/admin/office" />}
                    isActive={currentPath.startsWith("/admin/office")}
                    tooltip={intl.formatMessage(navMessages.offices)}
                  >
                    <MapPin />
                    <span>{intl.formatMessage(navMessages.offices)}</span>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}

        {/* Group 5: Akun Saya */}
        <SidebarGroup>
          <SidebarGroupLabel>
            {intl.formatMessage(navMessages.groupAccount)}
          </SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/account/profile" />}
                  isActive={currentPath.startsWith("/account/profile")}
                  tooltip={intl.formatMessage(navMessages.account)}
                >
                  <UserRound />
                  <span>{intl.formatMessage(navMessages.account)}</span>
                </SidebarMenuButton>
              </SidebarMenuItem>

              <SidebarMenuItem>
                <SidebarMenuButton
                  render={<Link to="/account/reviews" />}
                  isActive={currentPath.startsWith("/account/reviews")}
                  tooltip={intl.formatMessage(navMessages.reviews)}
                >
                  <Star />
                  <span>{intl.formatMessage(navMessages.reviews)}</span>
                </SidebarMenuButton>
              </SidebarMenuItem>
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>
      </SidebarContent>

      <SidebarSeparator />

      {/* Sidebar Footer: User Profile & Controls */}
      <SidebarFooter>
        <SidebarMenu className="gap-1.5">
          <SidebarMenuItem>
            <div className="flex items-center gap-2 p-1.5 min-w-0 group-data-[collapsible=icon]:hidden">
              <div className="flex size-7 items-center justify-center rounded-full bg-primary text-primary-foreground text-xs font-bold shrink-0">
                {user?.fullName?.charAt(0) || "U"}
              </div>
              <div className="flex flex-col min-w-0">
                <span className="text-xs font-semibold text-foreground truncate">
                  {user?.fullName || intl.formatMessage(navMessages.userFallback)}
                </span>
                <span className="text-[10px] text-muted-foreground truncate">
                  {user?.email}
                </span>
              </div>
            </div>
          </SidebarMenuItem>

          <SidebarMenuItem>
            <SidebarMenuButton
              tooltip={intl.formatMessage(navMessages.logout)}
              className="text-destructive hover:bg-destructive/10 hover:text-destructive"
              onClick={() => setIsLogoutOpen(true)}
            >
              <LogOut />
              <span>{intl.formatMessage(navMessages.logout)}</span>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarFooter>

      <LogoutConfirmDialog
        open={isLogoutOpen}
        onOpenChange={setIsLogoutOpen}
      />

      {/* Expand/Collapse Draggable Rail */}
      <SidebarRail />
    </Sidebar>
  );
}
