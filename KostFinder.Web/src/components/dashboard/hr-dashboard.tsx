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
  CircleAlert,
  DoorOpen,
  Star,
} from "lucide-react";
import { useIntl } from "react-intl";
import { DashboardActionList } from "./dashboard-action-list";
import { DashboardHeader } from "./dashboard-header";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardRecommendationList } from "./dashboard-recommendation-list";
import { DashboardReviewList } from "./dashboard-review-list";
import { DashboardStatCard } from "./dashboard-stat-card";
import {
  hrActionItems,
  hrLowRatingReviews,
  hrQuickActions,
  hrRecommendations,
  hrSummary,
} from "./dashboard-data";

export function HrDashboard() {
  const intl = useIntl();
  const { user } = useAuth();
  const displayName =
    user?.fullName?.trim() ||
    user?.email ||
    intl.formatMessage(dashboardMessages.unknownUser);

  return (
    <div className="container mx-auto flex flex-col gap-6 p-4 py-6 md:p-8">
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

      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiTotalKosts)}
          value={intl.formatNumber(hrSummary.totalKosts)}
          hint={intl.formatMessage(dashboardValueMessages.kostPublicPrivate, {
            publicCount: hrSummary.publicCount,
            privateCount: hrSummary.privateCount,
          })}
          icon={Building2}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.hrKpiUnassigned)}
          value={intl.formatNumber(hrSummary.unassignedCount)}
          hint={intl.formatMessage(dashboardMessages.hrKpiUnassignedHint)}
          icon={CircleAlert}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiAvailableRooms)}
          value={intl.formatNumber(hrSummary.availableRooms)}
          hint={intl.formatMessage(dashboardValueMessages.kostRoomsOfTotal, {
            count: hrSummary.totalRooms,
          })}
          icon={DoorOpen}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.hrKpiLowReviews)}
          value={intl.formatNumber(hrSummary.lowReviewCount)}
          hint={intl.formatMessage(dashboardMessages.hrKpiLowReviewsHint)}
          icon={Star}
        />
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <DashboardActionList
            items={hrActionItems}
            title={intl.formatMessage(dashboardMessages.hrActionsTitle)}
            description={intl.formatMessage(
              dashboardMessages.hrActionsDescription,
            )}
          />
        </div>

        <DashboardRecommendationList
          recommendations={hrRecommendations}
          title={intl.formatMessage(dashboardMessages.hrRecommendationsTitle)}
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

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <DashboardReviewList
            reviews={hrLowRatingReviews}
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
    </div>
  );
}
