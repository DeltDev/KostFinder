import { useAuth } from "@/hooks";
import { redirectToLogin } from "@/lib/auth-redirect";
import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_admin")({
  beforeLoad: ({ location }) => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      redirectToLogin(location);
    }

    // Role check: Only Admin
    const hasAdmin =
      user?.roles?.some((role) => role.toLowerCase() === "admin") ?? false;

    if (!hasAdmin) {
      throw redirect({ to: "/dashboard" });
    }
  },
  component: AdminLayout,
});

function AdminLayout() {
  return (
    <div className="container mx-auto flex flex-col p-4 py-6 md:p-8">
      <Outlet />
    </div>
  );
}
