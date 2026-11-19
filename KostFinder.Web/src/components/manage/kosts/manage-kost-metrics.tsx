import { getApiKostsManageSummaryOptions } from "@/api/@tanstack/react-query.gen";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { cn } from "@/lib/utils";
import { useQuery } from "@tanstack/react-query";
import { useIntl } from "react-intl";

export interface ManageKostMetricsProps {
  canAssignOwner?: boolean;
  className?: string;
}

export function ManageKostMetrics({
  canAssignOwner = false,
  className,
}: ManageKostMetricsProps = {}) {
  const intl = useIntl();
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
            {intl.formatMessage(manageKostMessages.metricsTotal)}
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
            {intl.formatMessage(manageKostMessages.metricsPublic)}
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
            {intl.formatMessage(manageKostMessages.metricsPrivate)}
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
            {canAssignOwner
              ? intl.formatMessage(manageKostMessages.notAssigned)
              : intl.formatMessage(manageKostMessages.metricsAvailableRooms)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {canAssignOwner
                ? unassignedCount
                : intl.formatMessage(manageKostValueMessages.availableUnits, {
                    count: availableRooms,
                  })}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
