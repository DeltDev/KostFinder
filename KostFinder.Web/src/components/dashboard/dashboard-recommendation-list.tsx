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
import { Sparkles } from "lucide-react";
import { Fragment } from "react";
import type { ReactNode } from "react";
import type { DashboardRecommendedKost } from "./dashboard-data";
import { StarRating } from "./dashboard-star-rating";

export interface DashboardRecommendationListProps {
  recommendations: DashboardRecommendedKost[];
  title: string;
  description: string;
  action?: ReactNode;
}

export function DashboardRecommendationList({
  recommendations,
  title,
  description,
  action,
}: DashboardRecommendationListProps) {
  const intl = useIntl();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
        {action ? <CardAction>{action}</CardAction> : null}
      </CardHeader>

      <CardContent>
        {recommendations.length === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <Sparkles />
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
            {recommendations.map((recommendation, index) => (
              <Fragment key={recommendation.id}>
                {index > 0 ? <Separator /> : null}
                <div className="flex flex-col gap-3 py-4 sm:flex-row sm:items-start sm:justify-between">
                  <div className="min-w-0">
                    <p className="text-sm font-medium text-foreground">
                      {recommendation.name}
                    </p>
                    <p className="text-xs text-muted-foreground">
                      {recommendation.area}
                    </p>
                    <p className="mt-1 text-xs text-muted-foreground">
                      {intl.formatMessage(
                        dashboardValueMessages.hrRecommendationsDistance,
                        {
                          distance: `${intl.formatNumber(
                            recommendation.distanceKm,
                            { maximumFractionDigits: 1 },
                          )} km`,
                        },
                      )}
                      {" · "}
                      {intl.formatMessage(
                        dashboardValueMessages.hrRecommendationsRooms,
                        { count: recommendation.availableRooms },
                      )}
                    </p>
                  </div>

                  <div className="flex items-end justify-between gap-4 sm:flex-col sm:items-end sm:gap-1">
                    <div className="text-left sm:text-right">
                      <p className="text-sm font-medium text-foreground tabular-nums">
                        {intl.formatNumber(recommendation.monthlyPrice, {
                          style: "currency",
                          currency: "IDR",
                          maximumFractionDigits: 0,
                        })}
                      </p>
                      <p className="text-[11px] text-muted-foreground">
                        {intl.formatMessage(dashboardMessages.perMonth)}
                      </p>
                    </div>

                    <StarRating rating={recommendation.rating} />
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
