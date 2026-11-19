import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks";
import {
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/dashboard";
import { Link } from "@tanstack/react-router";
import { Building2, MapPin, Settings, Users } from "lucide-react";
import { useIntl } from "react-intl";
import { DashboardActionList } from "./dashboard-action-list";
import { DashboardHeader } from "./dashboard-header";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardRoleDistribution } from "./dashboard-role-distribution";
import { DashboardStatCard } from "./dashboard-stat-card";
import { DashboardUserList } from "./dashboard-user-list";
import {
  adminHealthItems,
  adminQuickActions,
  adminRecentUsers,
  adminRoleDistribution,
  adminSummary,
} from "./dashboard-data";

export function AdminDashboard() {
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
        roleLabel={intl.formatMessage(dashboardMessages.roleAdmin)}
        description={intl.formatMessage(dashboardMessages.adminDescription)}
        action={
          <Button render={<Link to="/admin/users" />}>
            <Users data-icon="inline-start" />
            {intl.formatMessage(dashboardMessages.adminManageUsers)}
          </Button>
        }
      />

      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiTotalUsers)}
          value={intl.formatNumber(adminSummary.totalUsers)}
          hint={intl.formatMessage(dashboardValueMessages.adminKpiUsersHint, {
            count: adminSummary.newUsersThisMonth,
          })}
          icon={Users}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.kpiTotalKosts)}
          value={intl.formatNumber(adminSummary.totalKosts)}
          hint={intl.formatMessage(dashboardValueMessages.kostPublicPrivate, {
            publicCount: adminSummary.publicCount,
            privateCount: adminSummary.privateCount,
          })}
          icon={Building2}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.adminKpiOffices)}
          value={intl.formatNumber(adminSummary.activeOffices)}
          hint={intl.formatMessage(dashboardValueMessages.adminKpiOfficesHint, {
            count: adminSummary.cityCount,
          })}
          icon={MapPin}
        />
        <DashboardStatCard
          label={intl.formatMessage(dashboardMessages.adminKpiFacilities)}
          value={intl.formatNumber(adminSummary.facilityCount)}
          hint={intl.formatMessage(
            dashboardMessages.adminKpiFacilitiesHint,
          )}
          icon={Settings}
        />
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <DashboardActionList
            items={adminHealthItems}
            title={intl.formatMessage(dashboardMessages.adminHealthTitle)}
            description={intl.formatMessage(
              dashboardMessages.adminHealthDescription,
            )}
          />
        </div>

        <DashboardRoleDistribution
          roles={adminRoleDistribution}
          title={intl.formatMessage(dashboardMessages.adminDistributionTitle)}
          description={intl.formatMessage(
            dashboardMessages.adminDistributionDescription,
          )}
        />
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <DashboardUserList
            users={adminRecentUsers}
            title={intl.formatMessage(dashboardMessages.adminUsersTitle)}
            description={intl.formatMessage(
              dashboardMessages.adminUsersDescription,
            )}
          />
        </div>

        <DashboardQuickActions actions={adminQuickActions} />
      </div>
    </div>
  );
}
