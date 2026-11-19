import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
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
import { ArrowRight, ClipboardCheck } from "lucide-react";
import { Fragment } from "react";
import { Link } from "@tanstack/react-router";
import type { DashboardActionItem } from "./dashboard-data";

export interface DashboardActionListProps {
  items: DashboardActionItem[];
  title: string;
  description: string;
}

export function DashboardActionList({
  items,
  title,
  description,
}: DashboardActionListProps) {
  const intl = useIntl();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
      </CardHeader>

      <CardContent>
        {items.length === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <ClipboardCheck />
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
            {items.map((item, index) => {
              const Icon = item.icon;
              const itemTitle = intl.formatMessage(item.title);

              return (
                <Fragment key={item.id}>
                  {index > 0 ? <Separator /> : null}
                  <div className="flex flex-col gap-3 py-4 sm:flex-row sm:items-center">
                    <div className="flex min-w-0 flex-1 items-start gap-3">
                      <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-muted text-muted-foreground">
                        <Icon className="size-4" aria-hidden="true" />
                      </span>

                      <div className="min-w-0">
                        <p className="text-sm font-medium text-foreground">
                          {itemTitle}
                        </p>
                        <p className="mt-0.5 text-xs text-muted-foreground">
                          {intl.formatMessage(item.description)}
                        </p>
                      </div>
                    </div>

                    <div className="flex shrink-0 items-center justify-end gap-2 pl-12 sm:pl-0">
                      <Badge
                        variant="secondary"
                        className="font-medium tabular-nums"
                      >
                        {intl.formatMessage(dashboardValueMessages.itemCount, {
                          count: item.count,
                        })}
                      </Badge>
                      <Button
                        variant="outline"
                        size="sm"
                        render={<Link to={item.href} />}
                        aria-label={intl.formatMessage(
                          dashboardValueMessages.reviewItem,
                          { item: itemTitle },
                        )}
                      >
                        {intl.formatMessage(dashboardMessages.review)}
                        <ArrowRight data-icon="inline-end" />
                      </Button>
                    </div>
                  </div>
                </Fragment>
              );
            })}
          </div>
        )}
      </CardContent>
    </Card>
  );
}
