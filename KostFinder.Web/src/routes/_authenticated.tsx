import { AppSidebar } from "@/components/layout";
import { ThemeToggle } from "@/components/layout/theme-toggle";
import { Separator } from "@/components/ui/separator";
import {
  SidebarInset,
  SidebarProvider,
  SidebarTrigger,
} from "@/components/ui/sidebar";
import { useAuth } from "@/hooks";
import {
  createFileRoute,
  Outlet,
  redirect,
  useRouterState,
} from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated")({
  beforeLoad: () => {
    const { isAuthenticated } = useAuth.getState();
    if (!isAuthenticated) {
      throw redirect({
        to: "/auth/login",
      });
    }
  },
  component: AuthenticatedLayout,
});

function AuthenticatedLayout() {
  const routerState = useRouterState();
  const currentPath = routerState.location.pathname;

  const getPageTitle = () => {
    if (currentPath.startsWith("/manage/kosts/create"))
      return "Tambah Kost Baru";
    if (currentPath.startsWith("/manage/kosts") && currentPath.includes("/edit"))
      return "Edit Kost";
    if (currentPath.startsWith("/manage/kosts")) return "Kelola Properti Kost";
    if (currentPath.startsWith("/hr/export")) return "Cetak Onboarding Kit";
    if (currentPath.startsWith("/hr")) return "Portal HR Onboarding";
    if (currentPath.startsWith("/admin/users")) return "Pengguna & Role (RBAC)";
    if (currentPath.startsWith("/admin/facilities")) return "Master Fasilitas";
    if (currentPath.startsWith("/admin/office")) return "Manajemen Kantor FMLX";
    if (currentPath.startsWith("/admin")) return "Admin & GA Control Center";
    return "Dashboard Hub";
  };

  return (
    <SidebarProvider>
      <AppSidebar />
      <SidebarInset>
        {/* Top Header inside SidebarInset - Sticky / Fixed at top */}
        <header className="sticky top-0 z-20 flex h-14 shrink-0 items-center justify-between gap-2 border-b bg-background/95 px-4 backdrop-blur supports-[backdrop-filter]:bg-background/60 transition-[width,height] ease-linear">
          <div className="flex items-center gap-2">
            <SidebarTrigger className="-ml-1" />
            <Separator
              orientation="vertical"
              className="mr-2 h-4 my-auto self-center"
            />
            <span className="text-sm font-semibold text-foreground">
              {getPageTitle()}
            </span>
          </div>

          <div className="flex items-center gap-2">
            <ThemeToggle />
          </div>
        </header>

        {/* Page Content */}
        <div className="flex flex-1 flex-col">
          <Outlet />
        </div>
      </SidebarInset>
    </SidebarProvider>
  );
}
