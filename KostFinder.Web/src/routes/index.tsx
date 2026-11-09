import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { useEffect } from "react";
import { User, ShieldCheck } from "lucide-react";
import { useAuth } from "@/lib/auth";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";

export const Route = createFileRoute("/")({ component: Home });

function Home() {
  const { user, isAuthenticated, isLoading } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      navigate({ to: "/auth/login" });
    }
  }, [isLoading, isAuthenticated, navigate]);

  if (isLoading || !isAuthenticated) {
    return (
      <div className="flex flex-1 items-center justify-center p-8">
        <p className="text-sm text-muted-foreground">Loading session...</p>
      </div>
    );
  }

  // Authenticated user dashboard
  return (
    <div className="container mx-auto flex flex-col gap-6 p-8">
      <div className="flex flex-col gap-1">
        <h1 className="text-3xl font-bold tracking-tight">
          Welcome back, {user?.fullName}!
        </h1>
        <p className="text-muted-foreground">
          Your session is active. Boarding house management and booking tools are available.
        </p>
      </div>

      <div className="grid gap-6 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Active User Profile</CardTitle>
            <CardDescription>
              Account identity and permissions details
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-3 text-sm">
            <div className="flex items-center justify-between border-b pb-2">
              <span className="text-muted-foreground">Full Name</span>
              <span className="font-medium">{user?.fullName}</span>
            </div>
            <div className="flex items-center justify-between border-b pb-2">
              <span className="text-muted-foreground">Email Address</span>
              <span className="font-medium">{user?.email}</span>
            </div>
            <div className="flex items-center justify-between border-b pb-2">
              <span className="text-muted-foreground">User ID</span>
              <span className="font-mono text-xs">{user?.id}</span>
            </div>
            <div className="flex items-center justify-between pt-1">
              <span className="text-muted-foreground">Assigned Roles</span>
              <div className="flex flex-wrap gap-1">
                {user?.roles?.map((role) => (
                  <Badge key={role} variant="secondary">
                    {role}
                  </Badge>
                ))}
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>System Security</CardTitle>
            <CardDescription>
              Token session and API authorization status
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-3 text-sm">
            <p className="text-muted-foreground">
              JWT Bearer tokens are stored securely in local storage and automatically attached to outgoing KostFinder API requests.
            </p>
            <div className="rounded-lg border bg-muted/20 p-3 text-xs text-muted-foreground">
              To terminate your session, click the <strong>Logout</strong> button in the navigation header.
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
