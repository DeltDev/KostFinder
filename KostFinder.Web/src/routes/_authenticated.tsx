import { AppSidebar } from "@/components/layout";
import { LanguageToggle } from "@/components/layout/language-toggle";
import { ThemeToggle } from "@/components/layout/theme-toggle";
import {
  SidebarInset,
  SidebarProvider,
  SidebarTrigger,
} from "@/components/ui/sidebar";
import { useAuth } from "@/hooks";
import { pageTitleMessages } from "@/i18n/messages/portal";
import { redirectToLogin } from "@/lib/auth-redirect";
import {
  createFileRoute,
  Outlet,
  useRouterState,
} from "@tanstack/react-router";
import { useIntl } from "react-intl";

export const Route = createFileRoute("/_authenticated")({
  beforeLoad: ({ location }) => {
    const { isAuthenticated } = useAuth.getState();
    if (!isAuthenticated) {
      redirectToLogin(location);
    }
  },
  component: AuthenticatedLayout,
});

function AuthenticatedLayout() {
  const intl = useIntl();
  const routerState = useRouterState();
  const currentPath = routerState.location.pathname;

  const getPageTitle = () => {
    if (currentPath.startsWith("/manage/kosts/create"))
      return intl.formatMessage(pageTitleMessages.kostsCreate);
    if (currentPath.startsWith("/manage/kosts") && currentPath.includes("/edit"))
      return intl.formatMessage(pageTitleMessages.kostsEdit);
    if (currentPath.startsWith("/manage/kosts"))
      return intl.formatMessage(pageTitleMessages.kosts);
    if (currentPath.startsWith("/manage/reviews"))
      return intl.formatMessage(pageTitleMessages.reviews);
    if (currentPath.startsWith("/account/profile"))
      return intl.formatMessage(pageTitleMessages.accountProfile);
    if (currentPath.startsWith("/account/reviews"))
      return intl.formatMessage(pageTitleMessages.accountReviews);
    if (
      currentPath.startsWith("/hr/recommendations") ||
      currentPath.startsWith("/hr")
    )
      return intl.formatMessage(pageTitleMessages.hrRecommendations);
    if (currentPath.startsWith("/admin/users"))
      return intl.formatMessage(pageTitleMessages.adminUsers);
    if (currentPath.startsWith("/admin/facilities"))
      return intl.formatMessage(pageTitleMessages.adminFacilities);
    if (currentPath.startsWith("/admin/office"))
      return intl.formatMessage(pageTitleMessages.adminOffice);
    if (currentPath.startsWith("/admin"))
      return intl.formatMessage(pageTitleMessages.admin);
    return intl.formatMessage(pageTitleMessages.dashboard);
  };

  return (
    <SidebarProvider>
      <AppSidebar />
      <SidebarInset className="min-w-0">
        {/* Top Header inside SidebarInset - Sticky / Fixed at top */}
        <header className="sticky top-0 z-20 flex h-14 shrink-0 items-center justify-between gap-2 border-b bg-background/95 px-4 backdrop-blur supports-[backdrop-filter]:bg-background/60 transition-[width,height] ease-linear">
          <div className="flex items-center gap-2.5">
            <SidebarTrigger className="-ml-1" />
            <span className="text-sm font-semibold text-foreground">
              {getPageTitle()}
            </span>
          </div>

          <div className="flex items-center gap-2">
            <LanguageToggle />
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
