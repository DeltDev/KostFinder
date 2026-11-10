import { useAuth } from "@/hooks";
import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_admin")({
  beforeLoad: () => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      throw redirect({ to: "/auth/login" });
    }

    // Role check: Only Admin
    const hasAdmin =
      !user?.roles ||
      user.roles.length === 0 ||
      user.roles.some((r) => r.toLowerCase() === "admin");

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
