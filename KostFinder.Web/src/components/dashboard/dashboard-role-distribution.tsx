import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Progress } from "@/components/ui/progress";
import { dashboardValueMessages } from "@/i18n/messages/dashboard";
import { useIntl } from "react-intl";
import { roleLabelMessages, type DashboardRoleShare } from "./dashboard-data";

export interface DashboardRoleDistributionProps {
  roles: DashboardRoleShare[];
  title: string;
  description: string;
}

export function DashboardRoleDistribution({
  roles,
  title,
  description,
}: DashboardRoleDistributionProps) {
  const intl = useIntl();
  const total = roles.reduce((sum, role) => sum + role.count, 0);

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
      </CardHeader>

      <CardContent className="flex flex-col gap-4">
        {roles.map((role) => {
          const percentage =
            total === 0 ? 0 : Math.round((role.count / total) * 100);
          const label = intl.formatMessage(roleLabelMessages[role.role]);

          return (
            <Progress
              key={role.role}
              value={percentage}
              aria-label={label}
              className="flex-col gap-1.5"
            >
              <div className="flex w-full items-center justify-between gap-2">
                <span className="text-xs font-medium text-foreground">
                  {label}
                </span>
                <span className="text-xs text-muted-foreground tabular-nums">
                  {intl.formatMessage(
                    dashboardValueMessages.adminDistributionAccounts,
                    { count: role.count },
                  )}
                  {" · "}
                  {percentage}%
                </span>
              </div>
            </Progress>
          );
        })}
      </CardContent>
    </Card>
  );
}
