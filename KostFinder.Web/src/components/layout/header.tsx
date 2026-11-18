import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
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
import { Link, useRouter } from "@tanstack/react-router";
import {
  LayoutDashboard,
  LogIn,
  LogOut,
  MessageSquareQuote,
  UserRound,
} from "lucide-react";
import { useRef, useState } from "react";
import { ThemeToggle } from "./theme-toggle";

const PORTAL_ROLES = ["admin", "humanresources", "hr", "kostowner"];

export function Header() {
  const { user, isAuthenticated, logout } = useAuth();
  const router = useRouter();
  const [isLogoutOpen, setIsLogoutOpen] = useState(false);
  const logoutRequested = useRef(false);

  const roles = user?.roles?.map((role) => role.toLowerCase()) ?? [];
  const isPortalUser = roles.some((role) => PORTAL_ROLES.includes(role));

  const displayName = user?.fullName || user?.email || "Pengguna";
  const initial = displayName.charAt(0).toUpperCase();

  const handleLogout = async () => {
    await logout();
    await router.invalidate();
  };

  return (
    <header className="sticky top-0 z-40 border-b bg-card/95 backdrop-blur-md">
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

              <AlertDialog open={isLogoutOpen} onOpenChange={setIsLogoutOpen}>
                <AlertDialogContent>
                  <AlertDialogHeader>
                    <AlertDialogTitle>Konfirmasi Keluar</AlertDialogTitle>
                    <AlertDialogDescription>
                      Apakah Anda yakin ingin keluar dari akun? Sesi Anda akan
                      berakhir.
                    </AlertDialogDescription>
                  </AlertDialogHeader>
                  <AlertDialogFooter>
                    <AlertDialogCancel>Batal</AlertDialogCancel>
                    <AlertDialogAction
                      variant="destructive"
                      onClick={() => {
                        setIsLogoutOpen(false);
                        void handleLogout();
                      }}
                    >
                      Keluar
                    </AlertDialogAction>
                  </AlertDialogFooter>
                </AlertDialogContent>
              </AlertDialog>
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
