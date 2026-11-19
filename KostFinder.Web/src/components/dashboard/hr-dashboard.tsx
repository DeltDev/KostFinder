import { getApiDashboardHrOptions } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";
import { useAuth } from "@/hooks";
import {
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/dashboard";
import { useQuery } from "@tanstack/react-query";
import { Link } from "@tanstack/react-router";
import {
  ArrowRight,
  Building2,
  CircleAlert,
  DoorOpen,
  LockKeyhole,
  Sparkles,
  Star,
} from "lucide-react";
import { useIntl } from "react-intl";
import { DashboardActionList } from "./dashboard-action-list";
import { hrQuickActions } from "./dashboard-data";
import type {
  DashboardActionItem,
  DashboardRecommendedKost,
  DashboardReview,
} from "./dashboard-data";
import { DashboardHeader } from "./dashboard-header";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardRecommendationList } from "./dashboard-recommendation-list";
import { DashboardReviewList } from "./dashboard-review-list";
import { DashboardStatCard } from "./dashboard-stat-card";

export function HrDashboard() {
  const intl = useIntl();
  const { user } = useAuth();
  const { data, isLoading, isError, refetch } = useQuery({
    ...getApiDashboardHrOptions(),
  });

  const displayName =
    user?.fullName?.trim() ||
    user?.email ||
    intl.formatMessage(dashboardMessages.unknownUser);

  const summary = data?.summary;

  const actionItems: DashboardActionItem[] = [
    {
      id: "unassigned",
      title: dashboardMessages.hrActionUnassignedTitle,
      description: dashboardMessages.hrActionUnassignedDescription,
      count: summary?.unassignedCount ?? 0,
      href: "/manage/kosts",
      icon: Building2,
    },
    {
      id: "private",
      title: dashboardMessages.hrActionPrivateTitle,
      description: dashboardMessages.hrActionPrivateDescription,
      count: summary?.privateCount ?? 0,
      href: "/manage/kosts",
      icon: LockKeyhole,
    },
    {
      id: "reviews",
      title: dashboardMessages.hrActionReviewsTitle,
      description: dashboardMessages.hrActionReviewsDescription,
      count: summary?.lowRatingLast30Days ?? 0,
      href: "/manage/reviews",
      icon: Star,
    },
    {
      id: "recommendations",
      title: dashboardMessages.hrActionRecommendationsTitle,
      description: dashboardMessages.hrActionRecommendationsDescription,
      count: summary?.recommendedCount ?? 0,
      href: "/hr/recommendations",
      icon: Sparkles,
    },
  ];

  const recommendations: DashboardRecommendedKost[] = (
    data?.recommendations ?? []
  ).map((recommendation) => ({
    id: recommendation.id ?? "",
    name: recommendation.name ?? "",
    area: recommendation.area ?? "",
    distanceKm: recommendation.distanceKm ?? 0,
    availableRooms: recommendation.availableRooms ?? 0,
    monthlyPrice: recommendation.monthlyPrice ?? 0,
    rating: recommendation.rating ?? 0,
  }));

  const lowRatingReviews: DashboardReview[] = (
    data?.lowRatingReviews ?? []
  ).map((review) => ({
    id: review.id ?? "",
    reviewerName:
      review.reviewerName ??
      intl.formatMessage(dashboardMessages.unknownUser),
    kostName: review.kostName ?? "",
    rating: review.rating ?? 0,
    comment: review.comment ?? "",
    createdAt: review.createdAt ?? "",
  }));

  return (
    <div className="container mx-auto flex flex-col gap-3 p-4 py-6 md:p-8">
      <DashboardHeader
        name={displayName}
        roleLabel={intl.formatMessage(dashboardMessages.roleHr)}
        description={intl.formatMessage(dashboardMessages.hrDescription)}
        action={
          <Button render={<Link to="/manage/kosts" />}>
            {intl.formatMessage(dashboardMessages.hrManageKosts)}
            <ArrowRight data-icon="inline-end" />
          </Button>
        }
      />

      {isError ? (
        <Card>
          <CardContent className="flex flex-col items-start justify-between gap-3 sm:flex-row sm:items-center">
            <p className="text-sm text-muted-foreground">
              {intl.formatMessage(dashboardMessages.hrLoadError)}
            </p>
            <Button
              variant="outline"
              size="sm"
              onClick={() => refetch()}
              className="cursor-pointer"
            >
              {intl.formatMessage(dashboardMessages.hrRetry)}
            </Button>
          </CardContent>
        </Card>
      ) : isLoading ? (
        <div className="flex flex-col gap-3" role="status" aria-busy="true">
          <span className="sr-only">
            {intl.formatMessage(dashboardMessages.hrLoading)}
          </span>

          <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
            {Array.from({ length: 4 }).map((_, index) => (
              <Card key={index}>
                <CardContent className="flex flex-col gap-2">
                  <Skeleton className="h-3 w-24" />
                  <Skeleton className="h-8 w-16" />
                  <Skeleton className="h-3 w-20" />
                </CardContent>
              </Card>
            ))}
          </div>

          <div className="grid gap-3 lg:grid-cols-3">
            <Skeleton className="h-72 rounded-xl lg:col-span-2" />
            <Skeleton className="h-72 rounded-xl" />
          </div>

          <div className="grid gap-3 lg:grid-cols-3">
            <Skeleton className="h-72 rounded-xl lg:col-span-2" />
            <Skeleton className="h-72 rounded-xl" />
          </div>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.kpiTotalKosts)}
              value={intl.formatNumber(summary?.totalKosts ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.kostPublicPrivate,
                {
                  publicCount: summary?.publicCount ?? 0,
                  privateCount: summary?.privateCount ?? 0,
                },
              )}
              icon={Building2}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.hrKpiUnassigned)}
              value={intl.formatNumber(summary?.unassignedCount ?? 0)}
              hint={intl.formatMessage(dashboardMessages.hrKpiUnassignedHint)}
              icon={CircleAlert}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.kpiAvailableRooms)}
              value={intl.formatNumber(summary?.availableRooms ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.kostRoomsOfTotal,
                {
                  count: summary?.totalRooms ?? 0,
                },
              )}
              icon={DoorOpen}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.hrKpiLowReviews)}
              value={intl.formatNumber(summary?.lowRatingLast30Days ?? 0)}
              hint={intl.formatMessage(dashboardMessages.hrKpiLowReviewsHint)}
              icon={Star}
            />
          </div>

          <div className="grid gap-3 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <DashboardActionList
                items={actionItems}
                title={intl.formatMessage(dashboardMessages.hrActionsTitle)}
                description={intl.formatMessage(
                  dashboardMessages.hrActionsDescription,
                )}
              />
            </div>

            <DashboardRecommendationList
              recommendations={recommendations}
              title={intl.formatMessage(
                dashboardMessages.hrRecommendationsTitle,
              )}
              description={intl.formatMessage(
                dashboardMessages.hrRecommendationsDescription,
              )}
              action={
                <Button
                  variant="ghost"
                  size="sm"
                  render={<Link to="/hr/recommendations" />}
                >
                  {intl.formatMessage(dashboardMessages.viewAll)}
                  <ArrowRight data-icon="inline-end" />
                </Button>
              }
            />
          </div>

          <div className="grid gap-3 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <DashboardReviewList
                reviews={lowRatingReviews}
                title={intl.formatMessage(dashboardMessages.hrReviewsTitle)}
                description={intl.formatMessage(
                  dashboardMessages.hrReviewsDescription,
                )}
                action={
                  <Button
                    variant="ghost"
                    size="sm"
                    render={<Link to="/manage/reviews" />}
                  >
                    {intl.formatMessage(dashboardMessages.viewAll)}
                    <ArrowRight data-icon="inline-end" />
                  </Button>
                }
              />
            </div>

            <DashboardQuickActions actions={hrQuickActions} />
          </div>
        </>
      )}
    </div>
  );
}
