import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useAuth } from "@/hooks";
import { cn } from "@/lib/utils";
import { Link, useRouterState } from "@tanstack/react-router";
import {
  LayoutDashboard,
  LogIn,
  LogOut,
  MessageSquareQuote,
  UserRound,
} from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { LogoutConfirmDialog } from "./logout-confirm-dialog";
import { ThemeToggle } from "./theme-toggle";

const PORTAL_ROLES = ["admin", "humanresources", "hr", "kostowner"];

export function Header() {
  const { user, isAuthenticated } = useAuth();
  const pathname = useRouterState({ select: (s) => s.location.pathname });
  const [isLogoutOpen, setIsLogoutOpen] = useState(false);
  const [isScrolled, setIsScrolled] = useState(false);
  const logoutRequested = useRef(false);

  const isHome = pathname === "/";
  const isTransparent = isHome && !isScrolled;

  useEffect(() => {
    if (!isHome) {
      setIsScrolled(false);
      return;
    }

    const handleScroll = () => setIsScrolled(window.scrollY > 0);

    handleScroll();
    window.addEventListener("scroll", handleScroll, { passive: true });
    return () => window.removeEventListener("scroll", handleScroll);
  }, [isHome]);

  const roles = user?.roles?.map((role) => role.toLowerCase()) ?? [];
  const isPortalUser = roles.some((role) => PORTAL_ROLES.includes(role));

  const displayName = user?.fullName || user?.email || "Pengguna";
  const initial = displayName.charAt(0).toUpperCase();

  return (
    <header
      className={cn(
        "sticky top-0 z-40 border-b transition-colors duration-200",
        isTransparent
          ? "border-transparent bg-transparent"
          : "border-border bg-card/95 backdrop-blur-md",
      )}
    >
      <div className="container max-w-7xl mx-auto flex h-14 items-center justify-between px-4 sm:px-6 lg:px-8">
        <div className="flex items-center gap-6">
          <Link
            to="/"
            className="font-semibold text-base tracking-tight text-foreground hover:text-primary transition-colors"
          >
            KostFinder
          </Link>
        </div>

        <div className="flex items-center gap-2 sm:gap-3">
          {/* Theme Toggle Button */}
          <ThemeToggle />

          {isAuthenticated && user ? (
            <>
              <DropdownMenu
                onOpenChangeComplete={(open) => {
                  if (!open && logoutRequested.current) {
                    logoutRequested.current = false;
                    setIsLogoutOpen(true);
                  }
                }}
              >
                <DropdownMenuTrigger
                  render={
                    <Button
                      variant="ghost"
                      size="icon"
                      className="rounded-full"
                      aria-label="Menu akun"
                    />
                  }
                >
                  <Avatar size="sm">
                    <AvatarFallback className="bg-primary font-semibold text-primary-foreground">
                      {initial}
                    </AvatarFallback>
                  </Avatar>
                </DropdownMenuTrigger>

                <DropdownMenuContent align="end" className="w-56">
                  <DropdownMenuGroup>
                    <DropdownMenuLabel className="p-0 font-normal">
                      <div className="flex flex-col gap-0.5 px-1.5 py-1">
                        <span className="truncate text-sm font-medium text-foreground">
                          {user.fullName || "Pengguna"}
                        </span>
                        <span className="truncate text-xs text-muted-foreground">
                          {user.email || "-"}
                        </span>
                      </div>
                    </DropdownMenuLabel>
                  </DropdownMenuGroup>

                  <DropdownMenuSeparator />

                  <DropdownMenuGroup>
                    {isPortalUser ? (
                      <DropdownMenuItem render={<Link to="/dashboard" />}>
                        <LayoutDashboard />
                        <span>Buka Dashboard</span>
                      </DropdownMenuItem>
                    ) : (
                      <>
                        <DropdownMenuItem render={<Link to="/profile" />}>
                          <UserRound />
                          <span>Profil Saya</span>
                        </DropdownMenuItem>
                        <DropdownMenuItem render={<Link to="/my-reviews" />}>
                          <MessageSquareQuote />
                          <span>Review Saya</span>
                        </DropdownMenuItem>
                      </>
                    )}
                  </DropdownMenuGroup>

                  <DropdownMenuSeparator />

                  <DropdownMenuGroup>
                    <DropdownMenuItem
                      variant="destructive"
                      onClick={() => {
                        logoutRequested.current = true;
                      }}
                    >
                      <LogOut />
                      <span>Keluar</span>
                    </DropdownMenuItem>
                  </DropdownMenuGroup>
                </DropdownMenuContent>
              </DropdownMenu>

              <LogoutConfirmDialog
                open={isLogoutOpen}
                onOpenChange={setIsLogoutOpen}
              />
            </>
          ) : (
            <Button render={<Link to="/auth/login" />}>
              <LogIn className="size-4" />
              <span>Masuk Akun</span>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
