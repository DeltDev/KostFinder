import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { dashboardMessages } from "@/i18n/messages/dashboard";
import { useIntl } from "react-intl";
import { ArrowUpRight } from "lucide-react";
import { Fragment } from "react";
import { Link } from "@tanstack/react-router";
import type { DashboardQuickAction } from "./dashboard-data";

export interface DashboardQuickActionsProps {
  actions: DashboardQuickAction[];
}

export function DashboardQuickActions({
  actions,
}: DashboardQuickActionsProps) {
  const intl = useIntl();

  return (
    <Card className="self-start">
      <CardHeader>
        <CardTitle>
          {intl.formatMessage(dashboardMessages.quickActionsTitle)}
        </CardTitle>
      </CardHeader>

      <CardContent>
        <nav className="flex flex-col">
          {actions.map((action, index) => {
            const Icon = action.icon;

            return (
              <Fragment key={action.id}>
                {index > 0 ? <Separator /> : null}
                <Link
                  to={action.href}
                  className="group -mx-2 flex items-center gap-3 rounded-lg px-2 py-3 transition-colors hover:bg-muted/60 focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none"
                >
                  <span className="flex size-8 shrink-0 items-center justify-center rounded-lg border bg-background text-muted-foreground transition-colors group-hover:text-foreground">
                    <Icon className="size-4" aria-hidden="true" />
                  </span>

                  <span className="min-w-0 flex-1">
                    <span className="block text-sm font-medium text-foreground">
                      {intl.formatMessage(action.label)}
                    </span>
                    <span className="block truncate text-xs text-muted-foreground">
                      {intl.formatMessage(action.description)}
                    </span>
                  </span>

                  <ArrowUpRight
                    className="size-3.5 shrink-0 text-muted-foreground transition-transform group-hover:-translate-y-0.5 group-hover:translate-x-0.5"
                    aria-hidden="true"
                  />
                </Link>
              </Fragment>
            );
          })}
        </nav>
      </CardContent>
    </Card>
  );
}
