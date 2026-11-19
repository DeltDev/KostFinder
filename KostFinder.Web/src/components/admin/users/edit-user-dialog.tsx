import {
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
  putApiUsersByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { UserResponseDto } from "@/api/types.gen";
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
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import {
  adminUserMessages,
  adminUserValueMessages,
} from "@/i18n/messages/admin-users";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  editUserSchema,
  type EditUserFormValues,
} from "./edit-user-dialog.schema";

export interface EditUserDialogProps {
  open: boolean;
  user: UserResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function EditUserDialog({
  open,
  user,
  onOpenChange,
}: EditUserDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const form = useForm<EditUserFormValues>({
    resolver: zodResolver(editUserSchema),
    defaultValues: {
      fullName: "",
      email: "",
    },
  });

  useEffect(() => {
    if (open && user) {
      form.reset({
        fullName: user.fullName ?? "",
        email: user.email ?? "",
      });
    }
  }, [open, user, form]);

  const updateUserMutation = useMutation({
    ...putApiUsersByIdMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      toast.add({
        title: intl.formatMessage(adminUserMessages.editSuccessTitle),
        description: intl.formatMessage(
          adminUserValueMessages.editSuccessDescription,
          {
            name: data.fullName ?? variables.body?.fullName ?? "",
          },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminUserMessages.editErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminUserMessages.editErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: EditUserFormValues) => {
    if (!user?.id) return;

    updateUserMutation.mutate({
      path: { id: user.id },
      body: {
        fullName: values.fullName.trim(),
        email: values.email.trim(),
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateUserMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            form.reset();
          }
        }
      }}
    >
      <DialogContent>
        <Form {...form}>
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="flex flex-col gap-4"
          >
            <DialogHeader>
              <DialogTitle>
                {intl.formatMessage(adminUserMessages.editTitle)}
              </DialogTitle>
              <DialogDescription>
                {intl.formatMessage(adminUserMessages.editDescription)}
              </DialogDescription>
            </DialogHeader>

            <div className="flex flex-col gap-4">
              <FormField
                control={form.control}
                name="fullName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>
                      {intl.formatMessage(adminUserMessages.formFullName)}
                    </FormLabel>
                    <FormControl>
                      <Input
                        placeholder={intl.formatMessage(
                          adminUserMessages.formFullNamePlaceholder,
                        )}
                        disabled={updateUserMutation.isPending}
                        autoFocus
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>
                      {intl.formatMessage(adminUserMessages.formEmail)}
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="email"
                        placeholder={intl.formatMessage(
                          adminUserMessages.formEmailPlaceholder,
                        )}
                        disabled={updateUserMutation.isPending}
                        autoComplete="email"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </div>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => onOpenChange(false)}
                disabled={updateUserMutation.isPending}
              >
                {intl.formatMessage(adminUserMessages.cancel)}
              </Button>
              <Button type="submit" disabled={updateUserMutation.isPending}>
                {updateUserMutation.isPending && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                {intl.formatMessage(adminUserMessages.saveChanges)}
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
}
