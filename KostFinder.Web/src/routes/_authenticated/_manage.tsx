import { useAuth } from "@/hooks";
import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_manage")({
  beforeLoad: () => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      throw redirect({ to: "/auth/login" });
    }

    // Role check: KostOwner, HumanResources/HR, or Admin
    const allowed = ["kostowner", "humanresources", "hr", "admin"];
    const hasPermission =
      !user?.roles ||
      user.roles.length === 0 ||
      user.roles.some((r) => allowed.includes(r.toLowerCase()));

    if (!hasPermission) {
      throw redirect({ to: "/dashboard" });
    }
  },
  component: ManageLayout,
});

function ManageLayout() {
  return (
    <div className="flex-1 flex flex-col">
      <Outlet />
    </div>
  );
}

