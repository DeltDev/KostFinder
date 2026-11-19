import { putApiAuthMePassword } from "@/api/sdk.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { commonMessages } from "@/i18n/messages";
import { accountMessages } from "@/i18n/messages/portal";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { Eye, EyeOff, Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  changePasswordSchema,
  type ChangePasswordFormValues,
} from "./change-password-dialog.schema";

export interface ChangePasswordDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function ChangePasswordDialog({
  open,
  onOpenChange,
}: ChangePasswordDialogProps) {
  const intl = useIntl();
  const navigate = useNavigate();
  const { logout } = useAuth();

  const form = useForm<ChangePasswordFormValues>({
    resolver: zodResolver(changePasswordSchema),
    defaultValues: {
      currentPassword: "",
      newPassword: "",
      confirmPassword: "",
    },
  });

  const { errors } = form.formState;
  const [showCurrentPassword, setShowCurrentPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);

  useEffect(() => {
    if (!open) {
      form.reset();
      setShowCurrentPassword(false);
      setShowNewPassword(false);
      setShowConfirmPassword(false);
    }
  }, [open, form]);

  const changePasswordMutation = useMutation({
    mutationFn: (values: ChangePasswordFormValues) =>
      putApiAuthMePassword({
        body: {
          currentPassword: values.currentPassword,
          newPassword: values.newPassword,
        },
        throwOnError: true,
      }),
    onSuccess: async () => {
      onOpenChange(false);
      form.reset();

      toast.add({
        title: intl.formatMessage(accountMessages.passwordChangedTitle),
        description: intl.formatMessage(
          accountMessages.passwordChangedDescription,
        ),
        type: "success",
      });

      await logout();
      await navigate({ to: "/auth/login" });
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(accountMessages.passwordChangeFailedTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(accountMessages.passwordChangeFailedFallback),
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: ChangePasswordFormValues) => {
    changePasswordMutation.mutate(values);
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (changePasswordMutation.isPending) return;

        onOpenChange(nextOpen);
        if (!nextOpen) {
          form.reset();
        }
      }}
    >
      <DialogContent>
        <form
          onSubmit={form.handleSubmit(onSubmit)}
          noValidate
          className="flex flex-col gap-4"
        >
          <DialogHeader>
            <DialogTitle>
              {intl.formatMessage(accountMessages.passwordDialogTitle)}
            </DialogTitle>
            <DialogDescription>
              {intl.formatMessage(accountMessages.passwordDialogDescription)}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field data-invalid={!!errors.currentPassword}>
              <FieldLabel htmlFor="current-password">
                {intl.formatMessage(accountMessages.currentPasswordLabel)}
              </FieldLabel>
              <InputGroup>
                <InputGroupInput
                  id="current-password"
                  type={showCurrentPassword ? "text" : "password"}
                  placeholder={intl.formatMessage(
                    accountMessages.currentPasswordPlaceholder,
                  )}
                  disabled={changePasswordMutation.isPending}
                  aria-invalid={!!errors.currentPassword}
                  autoComplete="current-password"
                  autoFocus
                  {...form.register("currentPassword")}
                />
                <InputGroupAddon align="inline-end">
                  <InputGroupButton
                    size="icon-xs"
                    aria-label={intl.formatMessage(
                      showCurrentPassword
                        ? accountMessages.hideCurrentPassword
                        : accountMessages.showCurrentPassword,
                    )}
                    aria-pressed={showCurrentPassword}
                    disabled={changePasswordMutation.isPending}
                    onClick={() =>
                      setShowCurrentPassword((visible) => !visible)
                    }
                  >
                    {showCurrentPassword ? <EyeOff /> : <Eye />}
                  </InputGroupButton>
                </InputGroupAddon>
              </InputGroup>
              {errors.currentPassword?.message && (
                <FieldError
                  errors={[{ message: errors.currentPassword.message }]}
                />
              )}
            </Field>

            <Field data-invalid={!!errors.newPassword}>
              <FieldLabel htmlFor="new-password">
                {intl.formatMessage(accountMessages.newPasswordLabel)}
              </FieldLabel>
              <InputGroup>
                <InputGroupInput
                  id="new-password"
                  type={showNewPassword ? "text" : "password"}
                  placeholder={intl.formatMessage(
                    accountMessages.newPasswordPlaceholder,
                  )}
                  disabled={changePasswordMutation.isPending}
                  aria-invalid={!!errors.newPassword}
                  autoComplete="new-password"
                  {...form.register("newPassword")}
                />
                <InputGroupAddon align="inline-end">
                  <InputGroupButton
                    size="icon-xs"
                    aria-label={intl.formatMessage(
                      showNewPassword
                        ? accountMessages.hideNewPassword
                        : accountMessages.showNewPassword,
                    )}
                    aria-pressed={showNewPassword}
                    disabled={changePasswordMutation.isPending}
                    onClick={() => setShowNewPassword((visible) => !visible)}
                  >
                    {showNewPassword ? <EyeOff /> : <Eye />}
                  </InputGroupButton>
                </InputGroupAddon>
              </InputGroup>
              {errors.newPassword?.message && (
                <FieldError errors={[{ message: errors.newPassword.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.confirmPassword}>
              <FieldLabel htmlFor="confirm-password">
                {intl.formatMessage(accountMessages.confirmPasswordLabel)}
              </FieldLabel>
              <InputGroup>
                <InputGroupInput
                  id="confirm-password"
                  type={showConfirmPassword ? "text" : "password"}
                  placeholder={intl.formatMessage(
                    accountMessages.confirmPasswordPlaceholder,
                  )}
                  disabled={changePasswordMutation.isPending}
                  aria-invalid={!!errors.confirmPassword}
                  autoComplete="new-password"
                  {...form.register("confirmPassword")}
                />
                <InputGroupAddon align="inline-end">
                  <InputGroupButton
                    size="icon-xs"
                    aria-label={intl.formatMessage(
                      showConfirmPassword
                        ? accountMessages.hideConfirmPassword
                        : accountMessages.showConfirmPassword,
                    )}
                    aria-pressed={showConfirmPassword}
                    disabled={changePasswordMutation.isPending}
                    onClick={() =>
                      setShowConfirmPassword((visible) => !visible)
                    }
                  >
                    {showConfirmPassword ? <EyeOff /> : <Eye />}
                  </InputGroupButton>
                </InputGroupAddon>
              </InputGroup>
              {errors.confirmPassword?.message && (
                <FieldError
                  errors={[{ message: errors.confirmPassword.message }]}
                />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={changePasswordMutation.isPending}
            >
              {intl.formatMessage(commonMessages.cancel)}
            </Button>
            <Button type="submit" disabled={changePasswordMutation.isPending}>
              {changePasswordMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {intl.formatMessage(accountMessages.passwordSubmit)}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
