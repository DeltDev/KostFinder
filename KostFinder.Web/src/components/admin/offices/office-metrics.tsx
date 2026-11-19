import { getApiOfficesManageSummaryOptions } from "@/api/@tanstack/react-query.gen";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { adminMessages, adminValueMessages } from "@/i18n/messages/admin";
import { cn } from "@/lib/utils";
import { useQuery } from "@tanstack/react-query";
import { useIntl } from "react-intl";

export interface OfficeMetricsProps {
  className?: string;
}

export function OfficeMetrics({ className }: OfficeMetricsProps = {}) {
  const intl = useIntl();
  const { data: summary, isLoading } = useQuery({
    ...getApiOfficesManageSummaryOptions(),
  });

  const totalCount = summary?.totalOffices ?? 0;
  const activeCount = summary?.activeOffices ?? 0;
  const totalCities = summary?.totalCities ?? 0;

  return (
    <div className={cn("grid grid-cols-1 sm:grid-cols-3 gap-3", className)}>
      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminMessages.officesMetricsTotal)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {totalCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminMessages.officesMetricsActive)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-16" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground">
              {activeCount}
            </div>
          )}
        </CardContent>
      </Card>

      <Card className="p-4">
        <CardContent className="p-0 flex flex-col gap-1">
          <span className="text-xs text-muted-foreground font-medium">
            {intl.formatMessage(adminMessages.officesMetricsCities)}
          </span>
          {isLoading ? (
            <Skeleton className="h-8 w-24" />
          ) : (
            <div className="text-2xl font-bold tracking-tight text-foreground truncate">
              {intl.formatMessage(adminValueMessages.officesMetricsCityCount, {
                count: totalCities,
              })}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
