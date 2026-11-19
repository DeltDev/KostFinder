import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { useAuth } from "@/hooks";
import { accountMessages } from "@/i18n/messages/portal";
import { KeyRound, Pencil } from "lucide-react";
import { useState } from "react";
import { useIntl } from "react-intl";
import { ChangePasswordDialog } from "./change-password-dialog";
import { UpdateNameDialog } from "./update-name-dialog";

export function ProfileView() {
  const intl = useIntl();
  const { user } = useAuth();
  const roles = user?.roles ?? [];
  const [isNameDialogOpen, setIsNameDialogOpen] = useState(false);
  const [isPasswordDialogOpen, setIsPasswordDialogOpen] = useState(false);

  return (
    <div className="container mx-auto flex max-w-3xl flex-col gap-6 px-4 py-8 sm:px-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-foreground sm:text-3xl">
          {intl.formatMessage(accountMessages.profileTitle)}
        </h1>
        <p className="mt-1 text-sm text-muted-foreground">
          {intl.formatMessage(accountMessages.profileSubtitle)}
        </p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>
            {intl.formatMessage(accountMessages.accountInfoTitle)}
          </CardTitle>
          <CardDescription>
            {intl.formatMessage(accountMessages.accountInfoDescription)}
          </CardDescription>
          <CardAction>
            <Button
              variant="outline"
              size="sm"
              onClick={() => setIsNameDialogOpen(true)}
            >
              <Pencil />
              <span>{intl.formatMessage(accountMessages.changeName)}</span>
            </Button>
          </CardAction>
        </CardHeader>
        <CardContent className="flex flex-col gap-4 text-sm">
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">
              {intl.formatMessage(accountMessages.fullNameLabel)}
            </span>
            <span className="truncate font-medium text-foreground">
              {user?.fullName || "-"}
            </span>
          </div>
          <Separator />
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">
              {intl.formatMessage(accountMessages.emailLabel)}
            </span>
            <span className="truncate font-medium text-foreground">
              {user?.email || "-"}
            </span>
          </div>
          <Separator />
          <div className="flex items-center justify-between gap-4">
            <span className="text-muted-foreground">
              {intl.formatMessage(accountMessages.rolesLabel)}
            </span>
            <div className="flex flex-wrap justify-end gap-1">
              {roles.length > 0 ? (
                roles.map((role) => (
                  <Badge key={role} variant="secondary">
                    {role}
                  </Badge>
                ))
              ) : (
                <span className="text-muted-foreground">-</span>
              )}
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>
            {intl.formatMessage(accountMessages.securityTitle)}
          </CardTitle>
          <CardDescription>
            {intl.formatMessage(accountMessages.securityDescription)}
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div className="flex flex-col gap-0.5">
              <span className="text-sm font-medium text-foreground">
                {intl.formatMessage(accountMessages.passwordLabel)}
              </span>
              <span className="text-xs text-muted-foreground">
                {intl.formatMessage(accountMessages.passwordHint)}
              </span>
            </div>
            <Button
              variant="outline"
              size="sm"
              onClick={() => setIsPasswordDialogOpen(true)}
            >
              <KeyRound />
              <span>{intl.formatMessage(accountMessages.changePassword)}</span>
            </Button>
          </div>
        </CardContent>
      </Card>

      <UpdateNameDialog
        open={isNameDialogOpen}
        onOpenChange={setIsNameDialogOpen}
      />
      <ChangePasswordDialog
        open={isPasswordDialogOpen}
        onOpenChange={setIsPasswordDialogOpen}
      />
    </div>
  );
}
