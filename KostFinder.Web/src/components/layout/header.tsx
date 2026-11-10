import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import { Link } from "@tanstack/react-router";
import { Building2, LayoutDashboard, LogIn, LogOut } from "lucide-react";
import { ThemeToggle } from "./theme-toggle";

export function Header() {
  const { user, isAuthenticated, logout } = useAuth();

  return (
    <header className="sticky top-0 z-40 border-b bg-card/95 backdrop-blur-md">
      <div className="container mx-auto flex h-14 items-center justify-between px-4">
        <div className="flex items-center gap-6">
          <Link
            to="/"
            className="flex items-center gap-2 font-bold text-lg text-primary tracking-tight"
          >
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary text-primary-foreground">
              <Building2 className="size-4" />
            </div>
            <span>KostFinder</span>
          </Link>

          <nav className="hidden md:flex items-center gap-4 text-sm font-medium">
            <Link
              to="/"
              className="text-muted-foreground hover:text-foreground transition-colors"
              activeProps={{ className: "text-primary font-semibold" }}
            >
              Jelajah Kost Sekitar Kantor
            </Link>
          </nav>
        </div>

        <div className="flex items-center gap-2 sm:gap-3">
          {/* Theme Toggle Button */}
          <ThemeToggle />

          {isAuthenticated && user ? (
            <div className="flex items-center gap-2">
              <Button
                size="sm"
                variant="default"
                render={<Link to="/dashboard" />}
                className="gap-1.5 text-xs h-8"
              >
                <LayoutDashboard className="size-3.5" />
                <span className="hidden sm:inline">Buka Dashboard</span>
                <span className="sm:hidden">Portal</span>
              </Button>

              <Button
                variant="outline"
                size="icon"
                onClick={logout}
                className="size-8 text-muted-foreground hover:text-destructive"
                title="Keluar akun"
              >
                <LogOut className="size-3.5" />
              </Button>
            </div>
          ) : (
            <Button
              size="sm"
              render={<Link to="/auth/login" />}
              className="h-8 text-xs gap-1.5"
            >
              <LogIn className="size-3.5" />
              <span>Masuk Akun</span>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
