import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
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
import { Users } from "lucide-react";
import { Fragment } from "react";
import {
  roleLabelMessages,
  type DashboardUser,
} from "./dashboard-data";
import { getInitials } from "./dashboard-utils";

export interface DashboardUserListProps {
  users: DashboardUser[];
  title: string;
  description: string;
}

export function DashboardUserList({
  users,
  title,
  description,
}: DashboardUserListProps) {
  const intl = useIntl();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
      </CardHeader>

      <CardContent>
        {users.length === 0 ? (
          <Empty className="border">
            <EmptyHeader>
              <EmptyMedia variant="icon">
                <Users />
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
            {users.map((user, index) => (
              <Fragment key={user.id}>
                {index > 0 ? <Separator /> : null}
                <div className="flex flex-col gap-2 py-4 sm:flex-row sm:items-center sm:justify-between">
                  <div className="flex min-w-0 items-center gap-3">
                    <Avatar>
                      <AvatarFallback>
                        {getInitials(user.fullName)}
                      </AvatarFallback>
                    </Avatar>

                    <div className="min-w-0">
                      <p className="truncate text-sm font-medium text-foreground">
                        {user.fullName}
                      </p>
                      <p className="truncate text-xs text-muted-foreground">
                        {user.email}
                      </p>
                    </div>
                  </div>

                  <div className="flex shrink-0 items-center gap-2 pl-11 sm:flex-col sm:items-end sm:gap-1 sm:pl-0">
                    <Badge variant="outline">
                      {intl.formatMessage(roleLabelMessages[user.role])}
                    </Badge>
                    {user.joinedAt ? (
                      <span className="text-[11px] text-muted-foreground">
                        {intl.formatMessage(dashboardValueMessages.joined, {
                          date: intl.formatDate(user.joinedAt, {
                            day: "numeric",
                            month: "short",
                          }),
                        })}
                      </span>
                    ) : null}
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
