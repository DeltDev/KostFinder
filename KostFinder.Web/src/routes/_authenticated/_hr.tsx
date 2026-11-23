import { useAuth } from "@/hooks";
import { redirectToLogin } from "@/lib/auth-redirect";
import { createFileRoute, Outlet, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/_authenticated/_hr")({
  beforeLoad: ({ location }) => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      redirectToLogin(location);
    }

    // Role check: HumanResources/HR only
    const allowed = ["humanresources", "hr"];
    const hasPermission =
      user?.roles?.some((role) => allowed.includes(role.toLowerCase())) ??
      false;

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

