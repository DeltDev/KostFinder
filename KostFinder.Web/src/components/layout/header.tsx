import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import { Link } from "@tanstack/react-router";
import { LayoutDashboard, LogIn, LogOut } from "lucide-react";
import { ThemeToggle } from "./theme-toggle";

export function Header() {
  const { user, isAuthenticated, logout } = useAuth();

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
            <div className="flex items-center gap-2">
              <Button
                render={<Link to="/dashboard" />}
              >
                <LayoutDashboard className="size-4" />
                <span className="hidden sm:inline">Buka Dashboard</span>
                <span className="sm:hidden">Dashboard</span>
              </Button>

              <AlertDialog>
                <AlertDialogTrigger
                  render={
                    <Button
                      variant="outline"
                      size="icon"
                      className="text-muted-foreground hover:text-destructive"
                      title="Keluar akun"
                    />
                  }
                >
                  <LogOut className="size-4" />
                </AlertDialogTrigger>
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
                    <AlertDialogAction variant="destructive" onClick={logout}>
                      Keluar
                    </AlertDialogAction>
                  </AlertDialogFooter>
                </AlertDialogContent>
              </AlertDialog>
            </div>
          ) : (
            <Button
              render={<Link to="/auth/login" />}
            >
              <LogIn className="size-4" />
              <span>Masuk Akun</span>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
