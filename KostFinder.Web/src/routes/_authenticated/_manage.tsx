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
      user?.roles?.some((role) => allowed.includes(role.toLowerCase())) ??
      false;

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

