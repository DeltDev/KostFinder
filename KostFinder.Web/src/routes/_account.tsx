import { Footer, Header } from "@/components/layout";
import { useAuth } from "@/hooks";
import { redirectToLogin } from "@/lib/auth-redirect";
import { createFileRoute, Outlet } from "@tanstack/react-router";

export const Route = createFileRoute("/_account")({
  beforeLoad: ({ location }) => {
    const { isAuthenticated } = useAuth.getState();
    if (!isAuthenticated) {
      redirectToLogin(location);
    }
  },
  component: AccountLayout,
});

function AccountLayout() {
  return (
    <div className="flex min-h-screen flex-col bg-background text-foreground">
      <Header />
      <main className="flex flex-1 flex-col">
        <Outlet />
      </main>
      <Footer />
    </div>
  );
}
