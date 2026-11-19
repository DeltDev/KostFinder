import {
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
  patchApiUsersByIdRoleMutation,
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
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks/use-auth";
import {
  adminUserMessages,
  adminUserValueMessages,
} from "@/i18n/messages/admin-users";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  editUserRoleSchema,
  type EditUserRoleFormValues,
} from "./edit-user-role-dialog.schema";

const ROLE_VALUES = ["User", "KostOwner", "HumanResources", "Admin"] as const;

export interface EditUserRoleDialogProps {
  open: boolean;
  user: UserResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function EditUserRoleDialog({
  open,
  user,
  onOpenChange,
}: EditUserRoleDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const currentUser = useAuth((state) => state.user);

  const roleLabels: Record<string, string> = {
    User: intl.formatMessage(adminUserMessages.roleUser),
    KostOwner: intl.formatMessage(adminUserMessages.roleKostOwner),
    HumanResources: intl.formatMessage(adminUserMessages.roleHr),
    Admin: intl.formatMessage(adminUserMessages.roleAdmin),
  };

  const form = useForm<EditUserRoleFormValues>({
    resolver: zodResolver(editUserRoleSchema),
    defaultValues: {
      role: "User",
    },
  });

  useEffect(() => {
    if (open && user) {
      form.reset({
        role: user.role ?? "User",
      });
    }
  }, [open, user, form]);

  const watchedRole = form.watch("role");
  const isSelf = !!user?.id && !!currentUser?.id && user.id === currentUser.id;
  const isSelfDemotion =
    isSelf && user?.role === "Admin" && watchedRole !== "Admin";

  const updateRoleMutation = useMutation({
    ...patchApiUsersByIdRoleMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      const nextRole = data.role ?? variables.body?.role ?? "User";
      const roleLabel = roleLabels[nextRole] ?? nextRole;

      toast.add({
        title: intl.formatMessage(adminUserMessages.editRoleSuccessTitle),
        description: intl.formatMessage(
          adminUserValueMessages.editRoleSuccessDescription,
          {
            name: data.fullName ?? user?.fullName ?? "",
            role: roleLabel,
          },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminUserMessages.editRoleErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminUserMessages.editRoleErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: EditUserRoleFormValues) => {
    if (!user?.id || isSelfDemotion) return;

    updateRoleMutation.mutate({
      path: { id: user.id },
      body: {
        role: values.role,
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateRoleMutation.isPending) {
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
                {intl.formatMessage(adminUserMessages.editRoleTitle)}
              </DialogTitle>
              <DialogDescription>
                {intl.formatMessage(
                  adminUserMessages.editRoleDescriptionPrefix,
                )}{" "}
                <span className="font-medium text-foreground">
                  {user?.fullName || user?.email || "-"}
                </span>
                .
              </DialogDescription>
            </DialogHeader>

            <div className="flex flex-col gap-3">
              <FormField
                control={form.control}
                name="role"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>
                      {intl.formatMessage(adminUserMessages.editRoleNewRole)}
                    </FormLabel>
                    <Select
                      items={roleLabels}
                      value={field.value}
                      disabled={updateRoleMutation.isPending}
                      onValueChange={(val) => {
                        if (val) {
                          field.onChange(val);
                        }
                      }}
                    >
                      <FormControl>
                        <SelectTrigger className="w-full">
                          <SelectValue
                            placeholder={intl.formatMessage(
                              adminUserMessages.editRoleNewRole,
                            )}
                          >
                            {(value: string | null) =>
                              value
                                ? (roleLabels[value] ?? value)
                                : intl.formatMessage(
                                    adminUserMessages.editRoleNewRole,
                                  )
                            }
                          </SelectValue>
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectGroup>
                          {ROLE_VALUES.map((role) => (
                            <SelectItem key={role} value={role}>
                              {roleLabels[role]}
                            </SelectItem>
                          ))}
                        </SelectGroup>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              {isSelfDemotion && (
                <div className="flex items-start gap-2 rounded-md border border-amber-500/30 bg-amber-500/10 p-3 text-xs text-amber-700 dark:text-amber-400">
                  <AlertTriangle className="size-4 shrink-0 mt-0.5" />
                  <span>
                    {intl.formatMessage(adminUserMessages.editRoleSelfDemotion)}
                  </span>
                </div>
              )}
            </div>

            <DialogFooter>
              <Button
                variant="outline"
                type="button"
                onClick={() => onOpenChange(false)}
                disabled={updateRoleMutation.isPending}
              >
                {intl.formatMessage(adminUserMessages.cancel)}
              </Button>
              <Button
                type="submit"
                disabled={updateRoleMutation.isPending || isSelfDemotion}
              >
                {updateRoleMutation.isPending && (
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

