import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import { Link } from "@tanstack/react-router";
import {
  Building2,
  LayoutDashboard,
  LogIn,
  LogOut,
  Shield,
  User,
} from "lucide-react";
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
              Jelajah Kost
            </Link>
            {isAuthenticated && (
              <>
                <Link
                  to="/manage/kosts"
                  className="text-muted-foreground hover:text-foreground transition-colors"
                  activeProps={{ className: "text-primary font-semibold" }}
                >
                  Kelola Kost
                </Link>
                <Link
                  to="/hr"
                  className="text-muted-foreground hover:text-foreground transition-colors"
                  activeProps={{ className: "text-primary font-semibold" }}
                >
                  HR Portal
                </Link>
                <Link
                  to="/admin"
                  className="text-muted-foreground hover:text-foreground transition-colors"
                  activeProps={{ className: "text-primary font-semibold" }}
                >
                  Admin
                </Link>
              </>
            )}
          </nav>
        </div>

        <div className="flex items-center gap-2 sm:gap-3">
          {/* Theme Toggle Button */}
          <ThemeToggle />

          {isAuthenticated && user ? (
            <div className="flex items-center gap-3">
              <Link
                to="/admin"
                className="hidden sm:inline-flex items-center gap-1.5 text-xs font-medium text-muted-foreground hover:text-foreground transition-colors"
                activeProps={{ className: "text-primary font-semibold" }}
              >
                <Shield className="size-3.5" />
                <span>Admin</span>
              </Link>
              <Link
                to="/dashboard"
                className="hidden sm:inline-flex items-center gap-1.5 text-xs font-medium text-muted-foreground hover:text-foreground transition-colors"
                activeProps={{ className: "text-primary font-semibold" }}
              >
                <LayoutDashboard className="size-3.5" />
                <span>Dashboard</span>
              </Link>
              <div className="flex items-center gap-2 text-sm">
                <User className="size-4 text-muted-foreground" />
                <span className="font-medium hidden sm:inline">
                  {user.fullName || user.email}
                </span>
                {user.roles?.map((role) => (
                  <Badge key={role} variant="secondary" className="text-xs">
                    {role}
                  </Badge>
                ))}
              </div>
              <Button variant="outline" size="sm" onClick={logout}>
                <LogOut data-icon="inline-start" />
                Logout
              </Button>
            </div>
          ) : (
            <Button size="sm" render={<Link to="/auth/login" />}>
              <LogIn data-icon="inline-start" />
              Sign In
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
