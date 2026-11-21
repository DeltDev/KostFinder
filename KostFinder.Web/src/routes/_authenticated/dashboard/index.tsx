import {
  AdminDashboard,
  HrDashboard,
  OwnerDashboard,
} from "@/components/dashboard";
import { useAuth } from "@/hooks";
import { redirectToLogin } from "@/lib/auth-redirect";
import { getPortalRole } from "@/lib/portal-role";
import { createFileRoute, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/dashboard/")({
  beforeLoad: ({ location }) => {
    const { isAuthenticated, user } = useAuth.getState();

    if (!isAuthenticated) {
      redirectToLogin(location);
    }

    // The dashboard is a portal surface. Regular users stay in the catalog.
    if (!getPortalRole(user?.roles)) {
      throw redirect({ to: "/" });
    }
  },
  component: DashboardPage,
});

function DashboardPage() {
  const { user } = useAuth();
  const role = getPortalRole(user?.roles);

  if (role === "admin") {
    return <AdminDashboard />;
  }

  if (role === "hr") {
    return <HrDashboard />;
  }

  if (role === "owner") {
    return <OwnerDashboard />;
  }

  return null;
}
