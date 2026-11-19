import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  ChartContainer,
  ChartLegend,
  ChartLegendContent,
  ChartTooltip,
  ChartTooltipContent,
  type ChartConfig,
} from "@/components/ui/chart";
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import {
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/dashboard";
import { ChartPie } from "lucide-react";
import { useIntl } from "react-intl";
import { Cell, Pie, PieChart } from "recharts";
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

  const chartData = roles.map((role, index) => ({
    role: role.role,
    count: role.count,
    fill: `var(--chart-${index + 1})`,
  }));

  const chartConfig = roles.reduce<ChartConfig>((config, role) => {
    config[role.role] = {
      label: intl.formatMessage(roleLabelMessages[role.role]),
    };
    return config;
  }, {});

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
      </CardHeader>

      <CardContent>
        {total === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <ChartPie />
              </EmptyMedia>
              <EmptyTitle>
                {intl.formatMessage(dashboardMessages.emptyTitle)}
              </EmptyTitle>
              <EmptyDescription>
                {intl.formatMessage(dashboardMessages.emptyDescription)}
              </EmptyDescription>
            </EmptyHeader>
          </Empty>
        ) : (
          <ChartContainer
            config={chartConfig}
            className="mx-auto aspect-square max-h-64"
          >
            <PieChart>
              <ChartTooltip
                cursor={false}
                content={
                  <ChartTooltipContent
                    hideLabel
                    nameKey="role"
                    formatter={(value) =>
                      intl.formatMessage(
                        dashboardValueMessages.adminDistributionAccounts,
                        { count: Number(value) },
                      )
                    }
                  />
                }
              />
              <Pie
                data={chartData}
                dataKey="count"
                nameKey="role"
                stroke="var(--card)"
                strokeWidth={2}
              >
                {chartData.map((entry) => (
                  <Cell key={entry.role} fill={entry.fill} />
                ))}
              </Pie>
              <ChartLegend content={<ChartLegendContent nameKey="role" />} />
            </PieChart>
          </ChartContainer>
        )}
      </CardContent>
    </Card>
  );
}
