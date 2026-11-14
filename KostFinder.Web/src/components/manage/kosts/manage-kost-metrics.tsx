import { getApiKostsManageSummaryOptions } from "@/api/@tanstack/react-query.gen";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/utils";
import { useQuery } from "@tanstack/react-query";

export interface ManageKostMetricsProps {
  canAssignOwner?: boolean;
  className?: string;
}

export function ManageKostMetrics({
  canAssignOwner = false,
  className,
}: ManageKostMetricsProps = {}) {
  const { data: summary, isLoading } = useQuery({
    ...getApiKostsManageSummaryOptions(),
  });

  const totalKosts = summary?.totalKosts ?? 0;
  const publicCount = summary?.publicCount ?? 0;
  const privateCount = summary?.privateCount ?? 0;
  const unassignedCount = summary?.unassignedCount ?? 0;
  const availableRooms = summary?.availableRooms ?? 0;

  return (
    <div className={cn("grid grid-cols-2 sm:grid-cols-4 gap-3", className)}>
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Total Properti
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalKosts}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Listing Publik
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {publicCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            Listing Privat
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {privateCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {canAssignOwner ? "Belum Di-assign" : "Kamar Tersedia"}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {canAssignOwner ? unassignedCount : `${availableRooms} Unit`}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
