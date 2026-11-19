import { Badge } from "@/components/ui/badge";
import { dashboardValueMessages } from "@/i18n/messages/dashboard";
import { useIntl } from "react-intl";
import type { ReactNode } from "react";

export interface DashboardHeaderProps {
  name: string;
  roleLabel: string;
  description: string;
  action?: ReactNode;
}

export function DashboardHeader({
  name,
  roleLabel,
  description,
  action,
}: DashboardHeaderProps) {
  const intl = useIntl();
  const today = intl.formatDate(new Date(), {
    day: "numeric",
    month: "long",
    year: "numeric",
  });

  return (
    <header className="flex flex-col gap-4 border-b pb-6 md:flex-row md:items-end md:justify-between">
      <div className="flex flex-col gap-2">
        <div className="flex flex-wrap items-center gap-2">
          <Badge variant="secondary">{roleLabel}</Badge>
          <span className="text-xs text-muted-foreground">{today}</span>
        </div>

        <div className="flex flex-col gap-1">
          <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
            {intl.formatMessage(dashboardValueMessages.welcome, { name })}
          </h1>
          <p className="max-w-2xl text-sm text-muted-foreground">
            {description}
          </p>
        </div>
      </div>

      {action ? (
        <div className="flex shrink-0 flex-wrap items-center gap-2">
          {action}
        </div>
      ) : null}
    </header>
  );
}
