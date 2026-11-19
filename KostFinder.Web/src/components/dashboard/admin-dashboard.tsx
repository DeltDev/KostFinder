import { getApiDashboardAdminOptions } from "@/api/@tanstack/react-query.gen";
import type { UserRole } from "@/api/types.gen";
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
  Building2,
  LockKeyhole,
  MapPin,
  Settings,
  Star,
  Users,
} from "lucide-react";
import { useIntl } from "react-intl";
import { DashboardActionList } from "./dashboard-action-list";
import { adminQuickActions } from "./dashboard-data";
import type {
  DashboardActionItem,
  DashboardRoleShare,
  DashboardUser,
  DashboardUserRole,
} from "./dashboard-data";
import { DashboardHeader } from "./dashboard-header";
import { DashboardQuickActions } from "./dashboard-quick-actions";
import { DashboardRoleDistribution } from "./dashboard-role-distribution";
import { DashboardStatCard } from "./dashboard-stat-card";
import { DashboardUserList } from "./dashboard-user-list";

const apiRoleToDashboardRole: Record<UserRole, DashboardUserRole> = {
  Admin: "admin",
  HumanResources: "hr",
  KostOwner: "owner",
  User: "user",
};

export function AdminDashboard() {
  const intl = useIntl();
  const { user } = useAuth();
  const { data, isLoading, isError, refetch } = useQuery({
    ...getApiDashboardAdminOptions(),
  });

  const displayName =
    user?.fullName?.trim() ||
    user?.email ||
    intl.formatMessage(dashboardMessages.unknownUser);

  const users = data?.users;
  const kosts = data?.kosts;
  const offices = data?.offices;
  const facilities = data?.facilities;
  const reviews = data?.reviews;

  const healthItems: DashboardActionItem[] = [
    {
      id: "unassigned",
      title: dashboardMessages.adminHealthUnassignedTitle,
      description: dashboardMessages.adminHealthUnassignedDescription,
      count: kosts?.unassignedCount ?? 0,
      href: "/manage/kosts",
      icon: Building2,
    },
    {
      id: "private",
      title: dashboardMessages.adminHealthPrivateTitle,
      description: dashboardMessages.adminHealthPrivateDescription,
      count: kosts?.privateCount ?? 0,
      href: "/manage/kosts",
      icon: LockKeyhole,
    },
    {
      id: "reviews",
      title: dashboardMessages.adminHealthReviewsTitle,
      description: dashboardMessages.adminHealthReviewsDescription,
      count: reviews?.lowRatingLast30Days ?? 0,
      href: "/manage/reviews",
      icon: Star,
    },
    {
      id: "offices",
      title: dashboardMessages.adminHealthOfficesTitle,
      description: dashboardMessages.adminHealthOfficesDescription,
      count: offices?.inactiveOffices ?? 0,
      href: "/admin/office",
      icon: MapPin,
    },
  ];

  const roleDistribution: DashboardRoleShare[] = [
    { role: "user", count: users?.userCount ?? 0 },
    { role: "owner", count: users?.kostOwnerCount ?? 0 },
    { role: "hr", count: users?.humanResourcesCount ?? 0 },
    { role: "admin", count: users?.adminCount ?? 0 },
  ];

  const recentUsers: DashboardUser[] = (data?.recentUsers ?? []).map(
    (recentUser) => ({
      id: recentUser.id ?? "",
      fullName:
        recentUser.fullName ??
        intl.formatMessage(dashboardMessages.unknownUser),
      email: recentUser.email ?? "",
      role: recentUser.role ? apiRoleToDashboardRole[recentUser.role] : "user",
      joinedAt: recentUser.createdAt ?? "",
    }),
  );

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

      {isError ? (
        <Card className="p-4">
          <CardContent className="flex flex-col items-start justify-between gap-3 p-0 sm:flex-row sm:items-center">
            <p className="text-sm text-muted-foreground">
              {intl.formatMessage(dashboardMessages.adminLoadError)}
            </p>
            <Button
              variant="outline"
              size="sm"
              onClick={() => refetch()}
              className="cursor-pointer"
            >
              {intl.formatMessage(dashboardMessages.adminRetry)}
            </Button>
          </CardContent>
        </Card>
      ) : isLoading ? (
        <div className="flex flex-col gap-6" role="status" aria-busy="true">
          <span className="sr-only">
            {intl.formatMessage(dashboardMessages.adminLoading)}
          </span>

          <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
            {Array.from({ length: 4 }).map((_, index) => (
              <Card key={index} className="p-4">
                <CardContent className="flex flex-col gap-2 p-0">
                  <Skeleton className="h-3 w-24" />
                  <Skeleton className="h-8 w-16" />
                  <Skeleton className="h-3 w-20" />
                </CardContent>
              </Card>
            ))}
          </div>

          <div className="grid gap-6 lg:grid-cols-3">
            <Skeleton className="h-72 rounded-xl lg:col-span-2" />
            <Skeleton className="h-72 rounded-xl" />
          </div>

          <div className="grid gap-6 lg:grid-cols-3">
            <Skeleton className="h-72 rounded-xl lg:col-span-2" />
            <Skeleton className="h-72 rounded-xl" />
          </div>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.kpiTotalUsers)}
              value={intl.formatNumber(users?.totalUsers ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.adminKpiUsersHint,
                {
                  count: users?.newUsersThisMonth ?? 0,
                },
              )}
              icon={Users}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.kpiTotalKosts)}
              value={intl.formatNumber(kosts?.totalKosts ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.kostPublicPrivate,
                {
                  publicCount: kosts?.publicCount ?? 0,
                  privateCount: kosts?.privateCount ?? 0,
                },
              )}
              icon={Building2}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.adminKpiOffices)}
              value={intl.formatNumber(offices?.activeOffices ?? 0)}
              hint={intl.formatMessage(
                dashboardValueMessages.adminKpiOfficesHint,
                {
                  count: offices?.totalCities ?? 0,
                },
              )}
              icon={MapPin}
            />
            <DashboardStatCard
              label={intl.formatMessage(dashboardMessages.adminKpiFacilities)}
              value={intl.formatNumber(facilities?.totalFacilities ?? 0)}
              hint={intl.formatMessage(
                dashboardMessages.adminKpiFacilitiesHint,
              )}
              icon={Settings}
            />
          </div>

          <div className="grid gap-6 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <DashboardActionList
                items={healthItems}
                title={intl.formatMessage(dashboardMessages.adminHealthTitle)}
                description={intl.formatMessage(
                  dashboardMessages.adminHealthDescription,
                )}
              />
            </div>

            <DashboardRoleDistribution
              roles={roleDistribution}
              title={intl.formatMessage(
                dashboardMessages.adminDistributionTitle,
              )}
              description={intl.formatMessage(
                dashboardMessages.adminDistributionDescription,
              )}
            />
          </div>

          <div className="grid gap-6 lg:grid-cols-3">
            <div className="lg:col-span-2">
              <DashboardUserList
                users={recentUsers}
                title={intl.formatMessage(dashboardMessages.adminUsersTitle)}
                description={intl.formatMessage(
                  dashboardMessages.adminUsersDescription,
                )}
              />
            </div>

            <DashboardQuickActions actions={adminQuickActions} />
          </div>
        </>
      )}
    </div>
  );
}
