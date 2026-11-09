import { Link } from "@tanstack/react-router";
import { Building2, LogIn, LogOut, User } from "lucide-react";
import { useAuth } from "@/lib/auth";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";

export function Header() {
  const { user, isAuthenticated, logout } = useAuth();

  return (
    <header className="border-b bg-card">
      <div className="container mx-auto flex h-14 items-center justify-between px-4">
        <Link to="/" className="flex items-center gap-2 font-bold text-lg text-primary">
          <Building2 className="size-5" />
          <span>KostFinder</span>
        </Link>

        <div className="flex items-center gap-3">
          {isAuthenticated && user ? (
            <div className="flex items-center gap-3">
              <div className="flex items-center gap-2 text-sm">
                <User className="size-4 text-muted-foreground" />
                <span className="font-medium">{user.fullName || user.email}</span>
                {user.roles?.map((role) => (
                  <Badge key={role} variant="secondary">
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

