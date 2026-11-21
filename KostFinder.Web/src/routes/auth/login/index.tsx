import { LoginForm } from "@/components/auth";
import { useAuth } from "@/hooks";
import { getSafeRedirect, loginSearchSchema } from "@/lib/auth-redirect";
import { createFileRoute, redirect } from "@tanstack/react-router";

export const Route = createFileRoute("/auth/login/")({
  validateSearch: loginSearchSchema,
  beforeLoad: ({ search }) => {
    const { isAuthenticated } = useAuth.getState();
    if (isAuthenticated) {
      const redirectTo = getSafeRedirect(search.redirect);
      if (redirectTo) {
        throw redirect({ href: redirectTo });
      }
      throw redirect({ to: "/" });
    }
  },
  component: LoginPage,
});

function LoginPage() {
  const { redirect: redirectParam } = Route.useSearch();
  const redirectTo = getSafeRedirect(redirectParam) ?? "/";

  return (
    <div className="flex min-h-screen flex-col items-center justify-center bg-muted/40 p-6 md:p-10">
      <div className="w-full max-w-sm md:max-w-3xl">
        <LoginForm redirectTo={redirectTo} />
      </div>
    </div>
  );
}
