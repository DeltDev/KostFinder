import { Footer, Header } from "@/components/layout";
import { createFileRoute, Outlet, useRouterState } from "@tanstack/react-router";

export const Route = createFileRoute("/_public")({
  component: PublicLayout,
});

function PublicLayout() {
  const pathname = useRouterState({ select: (s) => s.location.pathname });
  const isMapExplorer = pathname === "/kosts" || pathname === "/kosts/";

  return (
    <div className="min-h-screen flex flex-col bg-background text-foreground">
      {!isMapExplorer && <Header />}
      <main className="flex-1 flex flex-col">
        <Outlet />
      </main>
      {!isMapExplorer && <Footer />}
    </div>
  );
}

