import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { useMemo } from "react";
import type { ManagedUser } from "./types";

export interface UserMetricsProps {
  users: ManagedUser[];
  isLoading?: boolean;
}

export function UserMetrics({ users, isLoading }: UserMetricsProps) {
  const counts = useMemo(() => {
    return {
      total: users.length,
      user: users.filter((u) => u.role === "User").length,
      owner: users.filter((u) => u.role === "KostOwner").length,
      hr: users.filter((u) => u.role === "HumanResources").length,
      admin: users.filter((u) => u.role === "Admin").length,
    };
  }, [users]);

  return (
    <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3">
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Total Akun
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {counts.total}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            User
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {counts.user}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Kost Owner
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {counts.owner}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            HR Onboarding
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {counts.hr}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4 col-span-2 sm:col-span-1">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Administrator
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {counts.admin}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
