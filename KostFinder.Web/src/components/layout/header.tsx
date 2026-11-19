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
import { commonMessages } from "@/i18n/messages";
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
import { useIntl } from "react-intl";
import { LanguageToggle } from "./language-toggle";
import { LogoutConfirmDialog } from "./logout-confirm-dialog";
import { ThemeToggle } from "./theme-toggle";

const PORTAL_ROLES = ["admin", "humanresources", "hr", "kostowner"];

export function Header() {
  const intl = useIntl();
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

  const displayName =
    user?.fullName ||
    user?.email ||
    intl.formatMessage(commonMessages.userFallback);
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
          {/* Language & Theme Toggle Buttons */}
          <LanguageToggle />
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
                      aria-label={intl.formatMessage(
                        commonMessages.accountMenu
                      )}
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
                          {user.fullName ||
                            intl.formatMessage(commonMessages.userFallback)}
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
                        <span>
                          {intl.formatMessage(commonMessages.openDashboard)}
                        </span>
                      </DropdownMenuItem>
                    ) : (
                      <>
                        <DropdownMenuItem render={<Link to="/profile" />}>
                          <UserRound />
                          <span>
                            {intl.formatMessage(commonMessages.profile)}
                          </span>
                        </DropdownMenuItem>
                        <DropdownMenuItem render={<Link to="/my-reviews" />}>
                          <MessageSquareQuote />
                          <span>
                            {intl.formatMessage(commonMessages.myReviews)}
                          </span>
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
                      <span>{intl.formatMessage(commonMessages.logout)}</span>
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
              <span>{intl.formatMessage(commonMessages.login)}</span>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
