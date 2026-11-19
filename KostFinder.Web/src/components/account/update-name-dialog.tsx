import { putApiAuthMe } from "@/api/sdk.gen";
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
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { commonMessages } from "@/i18n/messages";
import {
  accountMessages,
  accountValueMessages,
} from "@/i18n/messages/portal";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  updateNameSchema,
  type UpdateNameFormValues,
} from "./update-name-dialog.schema";

export interface UpdateNameDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function UpdateNameDialog({
  open,
  onOpenChange,
}: UpdateNameDialogProps) {
  const intl = useIntl();
  const { user } = useAuth();

  const form = useForm<UpdateNameFormValues>({
    resolver: zodResolver(updateNameSchema),
    defaultValues: { fullName: "" },
  });

  const { errors } = form.formState;

  useEffect(() => {
    if (open) {
      form.reset({ fullName: user?.fullName ?? "" });
    }
  }, [open, user?.fullName, form]);

  const updateNameMutation = useMutation({
    mutationFn: async (values: UpdateNameFormValues) => {
      const { data } = await putApiAuthMe({
        body: { fullName: values.fullName.trim() },
        throwOnError: true,
      });

      return data;
    },
    onSuccess: (updatedUser, values) => {
      useAuth.setState({ user: updatedUser, isAuthenticated: true });

      toast.add({
        title: intl.formatMessage(accountMessages.nameUpdatedTitle),
        description: intl.formatMessage(
          accountValueMessages.nameUpdatedDescription,
          { name: values.fullName.trim() },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(accountMessages.nameUpdateFailedTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(accountMessages.nameUpdateFailedFallback),
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: UpdateNameFormValues) => {
    updateNameMutation.mutate(values);
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (updateNameMutation.isPending) return;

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
              {intl.formatMessage(accountMessages.nameDialogTitle)}
            </DialogTitle>
            <DialogDescription>
              {intl.formatMessage(accountMessages.nameDialogDescription)}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field data-invalid={!!errors.fullName}>
              <FieldLabel htmlFor="full-name">
                {intl.formatMessage(accountMessages.fullNameLabel)}
              </FieldLabel>
              <Input
                id="full-name"
                placeholder={intl.formatMessage(
                  accountMessages.namePlaceholder,
                )}
                disabled={updateNameMutation.isPending}
                aria-invalid={!!errors.fullName}
                autoComplete="name"
                autoFocus
                {...form.register("fullName")}
              />
              {errors.fullName?.message && (
                <FieldError errors={[{ message: errors.fullName.message }]} />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={updateNameMutation.isPending}
            >
              {intl.formatMessage(commonMessages.cancel)}
            </Button>
            <Button type="submit" disabled={updateNameMutation.isPending}>
              {updateNameMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {intl.formatMessage(accountMessages.nameSubmit)}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
