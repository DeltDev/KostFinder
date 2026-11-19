import { getApiUsersSummaryOptions } from "@/api/@tanstack/react-query.gen";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { adminUserMessages } from "@/i18n/messages/admin-users";
import { useQuery } from "@tanstack/react-query";
import { useIntl } from "react-intl";

export interface UserMetricsProps {
  className?: string;
}

export function UserMetrics({ className }: UserMetricsProps = {}) {
  const intl = useIntl();
  const { data: summary, isLoading } = useQuery({
    ...getApiUsersSummaryOptions(),
  });

  const total = summary?.totalUsers ?? 0;
  const user = summary?.userCount ?? 0;
  const owner = summary?.kostOwnerCount ?? 0;
  const hr = summary?.humanResourcesCount ?? 0;
  const admin = summary?.adminCount ?? 0;

  return (
    <div
      className={`grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 ${className ?? ""}`}
    >
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminUserMessages.metricsTotal)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {total}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminUserMessages.roleUser)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {user}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminUserMessages.roleKostOwner)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {owner}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminUserMessages.roleHr)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {hr}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4 col-span-2 sm:col-span-1">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminUserMessages.roleAdmin)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {admin}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
