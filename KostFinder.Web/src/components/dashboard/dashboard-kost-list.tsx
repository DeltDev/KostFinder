import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from "@/components/ui/empty";
import { Separator } from "@/components/ui/separator";
import {
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/dashboard";
import { useIntl } from "react-intl";
import { Building2 } from "lucide-react";
import { Fragment } from "react";
import type { ReactNode } from "react";
import type { DashboardKost } from "./dashboard-data";
import { Link } from "@tanstack/react-router";

export interface DashboardKostListProps {
  kosts: DashboardKost[];
  title: string;
  description: string;
  action?: ReactNode;
}

export function DashboardKostList({
  kosts,
  title,
  description,
  action,
}: DashboardKostListProps) {
  const intl = useIntl();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
        {action ? <CardAction>{action}</CardAction> : null}
      </CardHeader>

      <CardContent>
        {kosts.length === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <Building2 />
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
          <div className="flex flex-col">
            {kosts.map((kost, index) => (
              <Fragment key={kost.id}>
                {index > 0 ? <Separator /> : null}
                <div className="flex flex-col gap-3 py-4 sm:flex-row sm:items-center sm:justify-between">
                  <div className="flex min-w-0 items-start gap-3">
                    <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-muted text-muted-foreground">
                      <Building2 className="size-4" aria-hidden="true" />
                    </span>

                    <div className="min-w-0">
                      <div className="flex flex-wrap items-center gap-2">
                        <p className="truncate text-sm font-medium text-foreground">
                          {kost.name}
                        </p>
                        <Badge
                          variant={
                            kost.status === "public" ? "secondary" : "outline"
                          }
                        >
                          {intl.formatMessage(
                            kost.status === "public"
                              ? dashboardMessages.kostStatusPublic
                              : dashboardMessages.kostStatusPrivate,
                          )}
                        </Badge>
                      </div>
                      <p className="truncate text-xs text-muted-foreground">
                        {kost.address}
                      </p>
                      <p className="mt-1 text-xs text-muted-foreground">
                        {intl.formatMessage(
                          dashboardValueMessages.kostAvailability,
                          {
                            available: kost.availableRooms,
                            total: kost.totalRooms,
                          },
                        )}
                      </p>
                    </div>
                  </div>

                  <div className="flex items-center justify-between gap-4 pl-12 sm:justify-end sm:pl-0">
                    <div className="text-left sm:text-right">
                      <p className="text-sm font-medium text-foreground tabular-nums">
                        {intl.formatNumber(kost.monthlyPrice, {
                          style: "currency",
                          currency: "IDR",
                          maximumFractionDigits: 0,
                        })}
                      </p>
                      <p className="text-[11px] text-muted-foreground">
                        {intl.formatMessage(dashboardMessages.perMonth)}
                      </p>
                    </div>

                    <Button
                      variant="outline"
                      size="sm"
                      render={<Link to="/manage/kosts" />}
                      aria-label={intl.formatMessage(
                        dashboardValueMessages.manageKost,
                        { name: kost.name },
                      )}
                    >
                      {intl.formatMessage(dashboardMessages.manage)}
                    </Button>
                  </div>
                </div>
              </Fragment>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  );
}
