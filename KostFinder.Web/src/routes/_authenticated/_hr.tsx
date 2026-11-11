import { useAuth } from "@/hooks";
import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_hr")({
  beforeLoad: () => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      throw redirect({ to: "/auth/login" });
    }

    // Role check: HumanResources/HR or Admin
    const allowed = ["humanresources", "hr", "admin"];
    const hasPermission =
      !user?.roles ||
      user.roles.length === 0 ||
      user.roles.some((r) => allowed.includes(r.toLowerCase()));

    if (!hasPermission) {
      throw redirect({ to: "/dashboard" });
    }
  },
  component: HrLayout,
});

function HrLayout() {
  return (
    <div className="container mx-auto flex flex-col p-4 py-6 md:p-8">
      <Outlet />
    </div>
  );
}

