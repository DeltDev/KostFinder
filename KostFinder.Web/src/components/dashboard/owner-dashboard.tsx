import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import {
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/dashboard";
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
import { DashboardHeader } from "./dashboard-header";
import { DashboardKostList } from "./dashboard-kost-list";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardReviewList } from "./dashboard-review-list";
import { DashboardStatCard } from "./dashboard-stat-card";
import {
  ownerKosts,
  ownerQuickActions,
  ownerRecentReviews,
  ownerSummary,
} from "./dashboard-data";

export function OwnerDashboard() {
  const intl = useIntl();
  const { user } = useAuth();
  const displayName =
    user?.fullName?.trim() ||
    user?.email ||
    intl.formatMessage(dashboardMessages.unknownUser);

  const occupancy = intl.formatNumber(
    ownerSummary.occupiedRooms / ownerSummary.totalRooms,
    { style: "percent", maximumFractionDigits: 0 },
  );

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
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

      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiTotalKosts)}
          value={intl.formatNumber(ownerSummary.totalKosts)}
          hint={intl.formatMessage(dashboardValueMessages.kostPublicPrivate, {
            publicCount: ownerSummary.publicCount,
            privateCount: ownerSummary.privateCount,
          })}
          icon={Building2}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiAvailableRooms)}
          value={intl.formatNumber(ownerSummary.availableRooms)}
          hint={intl.formatMessage(dashboardValueMessages.kostRoomsOfTotal, {
            count: ownerSummary.totalRooms,
          })}
          icon={DoorOpen}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.ownerKpiOccupancy)}
          value={occupancy}
          hint={intl.formatMessage(
            dashboardValueMessages.ownerKpiOccupancyHint,
            {
              count: ownerSummary.occupiedRooms,
            },
          )}
          icon={TrendingUp}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.ownerKpiRating)}
          value={intl.formatNumber(ownerSummary.averageRating, {
            minimumFractionDigits: 1,
            maximumFractionDigits: 1,
          })}
          hint={intl.formatMessage(dashboardValueMessages.ownerKpiRatingHint, {
            count: ownerSummary.reviewCount,
          })}
          icon={Star}
        />
      </div>

      <DashboardKostList
        kosts={ownerKosts}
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

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <DashboardReviewList
            reviews={ownerRecentReviews}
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
    </div>
  );
}
