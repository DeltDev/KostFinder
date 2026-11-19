import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { useAuth } from "@/hooks";
import {
  accountMessages,
  dashboardMessages,
  dashboardValueMessages,
} from "@/i18n/messages/portal";
import { createFileRoute, Link, redirect } from "@tanstack/react-router";
import { ArrowRight, Building2, Plus, Shield, Sparkles } from "lucide-react";
import { useIntl } from "react-intl";

export const Route = createFileRoute("/_authenticated/dashboard/")({
  beforeLoad: () => {
    const { isAuthenticated, user } = useAuth.getState();
    if (!isAuthenticated) {
      throw redirect({ to: "/auth/login" });
    }

    // Dashboard is limited to portal roles. Missing or empty roles are denied.
    const allowed = ["admin", "humanresources", "hr", "kostowner"];
    const canAccessDashboard =
      user?.roles?.some((role) => allowed.includes(role.toLowerCase())) ??
      false;

    if (!canAccessDashboard) {
      throw redirect({ to: "/" });
    }
  },
  component: Dashboard,
});

function Dashboard() {
  const intl = useIntl();
  const { user } = useAuth();

  return (
    <div className="container mx-auto flex flex-col gap-8 p-4 py-8 md:p-8">
      {/* Welcome Hero */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-6">
        <div>
          <div className="flex items-center gap-2">
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
              {intl.formatMessage(dashboardValueMessages.welcome, {
                name: user?.fullName || user?.email || "",
              })}
            </h1>
          </div>
          <p className="text-xs sm:text-sm text-muted-foreground mt-1">
            {intl.formatMessage(dashboardMessages.subtitle)}
          </p>
        </div>

        <div className="flex items-center gap-2 flex-wrap">
          {user?.roles?.map((role) => (
            <Badge key={role} variant="secondary" className="text-xs">
              {role}
            </Badge>
          ))}
        </div>
      </div>

      {/* Role Action Portals Grid */}
      <div>
        <h2 className="text-base font-bold text-foreground mb-4">
          {intl.formatMessage(dashboardMessages.quickAccess)}
        </h2>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {/* Kelola Kost (Owner, HR, Admin) */}
          <Card className="hover:border-primary/50 transition-all flex flex-col justify-between">
            <CardHeader>
              <div className="flex size-10 items-center justify-center rounded-xl bg-primary/10 text-primary mb-2">
                <Building2 className="size-5" />
              </div>
              <CardTitle className="text-base font-bold">
                {intl.formatMessage(dashboardMessages.kostsTitle)}
              </CardTitle>
              <CardDescription className="text-xs leading-relaxed">
                {intl.formatMessage(dashboardMessages.kostsDescription)}
              </CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <div className="flex flex-col gap-2">
                <Button
                  render={<Link to="/manage/kosts" />}
                  variant="default"
                  size="sm"
                  className="w-full justify-between gap-2"
                >
                  <span>{intl.formatMessage(dashboardMessages.kostsOpen)}</span>
                  <ArrowRight className="size-3.5" />
                </Button>
                <Button
                  render={<Link to="/manage/kosts/create" />}
                  variant="outline"
                  size="sm"
                  className="w-full justify-between gap-2 text-xs"
                >
                  <span>
                    {intl.formatMessage(dashboardMessages.kostsCreate)}
                  </span>
                  <Plus className="size-3.5" />
                </Button>
              </div>
            </CardContent>
          </Card>

          {/* HR Portal (HR, Admin) */}
          <Card className="hover:border-primary/50 transition-all flex flex-col justify-between">
            <CardHeader>
              <div className="flex size-10 items-center justify-center rounded-xl bg-sky-500/10 text-sky-600 mb-2">
                <Sparkles className="size-5" />
              </div>
              <CardTitle className="text-base font-bold">
                {intl.formatMessage(dashboardMessages.hrTitle)}
              </CardTitle>
              <CardDescription className="text-xs leading-relaxed">
                {intl.formatMessage(dashboardMessages.hrDescription)}
              </CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <Button
                render={<Link to="/hr/recommendations" />}
                variant="default"
                size="sm"
                className="w-full justify-between gap-2 bg-sky-600 hover:bg-sky-700"
              >
                <span>{intl.formatMessage(dashboardMessages.hrOpen)}</span>
                <ArrowRight className="size-3.5" />
              </Button>
            </CardContent>
          </Card>

          {/* Admin & GA Portal (Admin Only) */}
          <Card className="hover:border-primary/50 transition-all flex flex-col justify-between">
            <CardHeader>
              <div className="flex size-10 items-center justify-center rounded-xl bg-purple-500/10 text-purple-600 mb-2">
                <Shield className="size-5" />
              </div>
              <CardTitle className="text-base font-bold">
                {intl.formatMessage(dashboardMessages.adminTitle)}
              </CardTitle>
              <CardDescription className="text-xs leading-relaxed">
                {intl.formatMessage(dashboardMessages.adminDescription)}
              </CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <Button
                render={<Link to="/admin/users" />}
                variant="default"
                size="sm"
                className="w-full justify-between gap-2 bg-purple-600 hover:bg-purple-700"
              >
                <span>{intl.formatMessage(dashboardMessages.adminOpen)}</span>
                <ArrowRight className="size-3.5" />
              </Button>
            </CardContent>
          </Card>
        </div>
      </div>

      {/* Profile & Security Info */}
      <div className="grid gap-6 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-bold">
              {intl.formatMessage(dashboardMessages.accountTitle)}
            </CardTitle>
            <CardDescription className="text-xs">
              {intl.formatMessage(dashboardMessages.accountDescription)}
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-3 text-xs">
            <div className="flex items-center justify-between border-b pb-2">
              <span className="text-muted-foreground">
                {intl.formatMessage(accountMessages.fullNameLabel)}
              </span>
              <span className="font-medium text-foreground">{user?.fullName}</span>
            </div>
            <div className="flex items-center justify-between border-b pb-2">
              <span className="text-muted-foreground">
                {intl.formatMessage(accountMessages.emailLabel)}
              </span>
              <span className="font-medium text-foreground">{user?.email}</span>
            </div>
            <div className="flex items-center justify-between">
              <span className="text-muted-foreground">
                {intl.formatMessage(accountMessages.rolesLabel)}
              </span>
              <div className="flex flex-wrap gap-1">
                {user?.roles?.map((role) => (
                  <Badge key={role} variant="outline" className="text-[10px]">
                    {role}
                  </Badge>
                ))}
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-bold">
              {intl.formatMessage(dashboardMessages.securityTitle)}
            </CardTitle>
            <CardDescription className="text-xs">
              {intl.formatMessage(dashboardMessages.securityDescription)}
            </CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-2 text-xs text-muted-foreground">
            <p className="leading-relaxed">
              {intl.formatMessage(dashboardMessages.securityBody)}
            </p>
            <div className="rounded-lg border bg-muted/20 p-2.5 text-[11px] text-muted-foreground mt-1">
              💡 <em>{intl.formatMessage(dashboardMessages.securityTip)}</em>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
