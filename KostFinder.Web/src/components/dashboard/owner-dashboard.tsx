import { getApiDashboardOwnerOptions } from "@/api/@tanstack/react-query.gen";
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
  DoorOpen,
  Plus,
  Star,
  TrendingUp,
} from "lucide-react";
import { useIntl } from "react-intl";
import { ownerQuickActions } from "./dashboard-data";
import type { DashboardKost, DashboardReview } from "./dashboard-data";
import { DashboardHeader } from "./dashboard-header";
import { DashboardKostList } from "./dashboard-kost-list";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardReviewList } from "./dashboard-review-list";
import { DashboardStatCard } from "./dashboard-stat-card";

export function OwnerDashboard() {
  const intl = useIntl();
  const { user } = useAuth();
  const { data, isLoading, isError, refetch } = useQuery({
    ...getApiDashboardOwnerOptions(),
  });

  const displayName =
    user?.fullName?.trim() ||
    user?.email ||
    intl.formatMessage(dashboardMessages.unknownUser);

  const summary = data?.summary;
  const totalRooms = summary?.totalRooms ?? 0;
  const occupiedRooms = summary?.occupiedRooms ?? 0;

  const occupancy = intl.formatNumber(
    totalRooms > 0 ? occupiedRooms / totalRooms : 0,
    { style: "percent", maximumFractionDigits: 0 },
  );

  const kosts: DashboardKost[] = (data?.kosts ?? []).map((kost) => ({
    id: kost.id ?? "",
    name: kost.name ?? "",
    address: kost.address ?? "",
    status: kost.status === "Public" ? "public" : "private",
    availableRooms: kost.availableRooms ?? 0,
    totalRooms: kost.totalRooms ?? 0,
    monthlyPrice: kost.monthlyPrice ?? 0,
  }));

  const recentReviews: DashboardReview[] = (data?.recentReviews ?? []).map(
    (review) => ({
      id: review.id ?? "",
      reviewerName:
        review.reviewerName ??
        intl.formatMessage(dashboardMessages.unknownUser),
      kostName: review.kostName ?? "",
      rating: review.rating ?? 0,
      comment: review.comment ?? "",
      createdAt: review.createdAt ?? "",
    }),
  );

  return (
    <div className="container mx-auto flex flex-col gap-3 p-4 py-6 md:p-8">
      <DashboardHeader
        name={displayName}
        roleLabel={intl.formatMessage(dashboardMessages.roleOwner)}
        description={intl.formatMessage(dashboardMessages.ownerDescription)}
        action={
          <Button render={<Link to="/manage/kosts/create" />}>
            <Plus data-icon="inline-start" />
            {intl.formatMessage(dashboardMessages.ownerAddKost)}
          </Button>
        }
      />

      {isError ? (
        <Card>
          <CardContent className="flex flex-col items-start justify-between gap-3 sm:flex-row sm:items-center">
            <p className="text-sm text-muted-foreground">
              {intl.formatMessage(dashboardMessages.ownerLoadError)}
            </p>
            <Button
              variant="outline"
              size="sm"
              onClick={() => refetch()}
              className="cursor-pointer"
            >
              {intl.formatMessage(dashboardMessages.ownerRetry)}
            </Button>
          </CardContent>
        </Card>
      ) : isLoading ? (
        <div className="flex flex-col gap-3" role="status" aria-busy="true">
          <span className="sr-only">
            {intl.formatMessage(dashboardMessages.ownerLoading)}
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

          <Skeleton className="h-72 rounded-xl" />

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
              label={intl.formatMessage(dashboardMessages.kpiAvailableRooms)}
              value={intl.formatNumber(summary?.availableRooms ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.kostRoomsOfTotal,
                {
                  count: totalRooms,
                },
              )}
              icon={DoorOpen}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.ownerKpiOccupancy)}
              value={occupancy}
              hint={intl.formatMessage(
                dashboardValueMessages.ownerKpiOccupancyHint,
                {
                  count: occupiedRooms,
                },
              )}
              icon={TrendingUp}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.ownerKpiRating)}
              value={intl.formatNumber(summary?.averageRating ?? 0, {
                minimumFractionDigits: 1,
                maximumFractionDigits: 1,
              })}
              hint={intl.formatMessage(
                dashboardValueMessages.ownerKpiRatingHint,
                {
                  count: summary?.reviewCount ?? 0,
                },
              )}
              icon={Star}
            />
          </div>

          <DashboardKostList
            kosts={kosts}
            title={intl.formatMessage(dashboardMessages.ownerKostsTitle)}
            description={intl.formatMessage(
              dashboardMessages.ownerKostsDescription,
            )}
            action={
              <Button
                variant="outline"
                size="sm"
                render={<Link to="/manage/kosts" />}
              >
                {intl.formatMessage(dashboardMessages.viewAll)}
                <ArrowRight data-icon="inline-end" />
              </Button>
            }
          />

          <div className="grid gap-3 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <DashboardReviewList
                reviews={recentReviews}
                title={intl.formatMessage(dashboardMessages.ownerReviewsTitle)}
                description={intl.formatMessage(
                  dashboardMessages.ownerReviewsDescription,
                )}
                action={
                  <Button
                    variant="ghost"
                    size="sm"
                    render={<Link to="/manage/reviews" />}
                  >
                    {intl.formatMessage(dashboardMessages.ownerReviewsViewAll)}
                    <ArrowRight data-icon="inline-end" />
                  </Button>
                }
              />
            </div>

            <DashboardQuickActions actions={ownerQuickActions} />
          </div>
        </>
      )}
    </div>
  );
}
