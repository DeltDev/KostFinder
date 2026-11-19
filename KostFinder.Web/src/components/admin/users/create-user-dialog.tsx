import { getErrorMessage } from "#/lib/error";
import {
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
  postApiUsersMutation,
} from "@/api/@tanstack/react-query.gen";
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
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import {
  adminUserMessages,
  adminUserValueMessages,
} from "@/i18n/messages/admin-users";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useForm } from "react-hook-form";
import { useIntl } from "react-intl";
import {
  createUserSchema,
  type CreateUserFormValues,
} from "./create-user-dialog.schema";

export interface CreateUserDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function CreateUserDialog({
  open,
  onOpenChange,
}: CreateUserDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const roleOptions: Record<string, string> = {
    User: intl.formatMessage(adminUserMessages.roleUser),
    KostOwner: intl.formatMessage(adminUserMessages.roleKostOwner),
    HumanResources: intl.formatMessage(adminUserMessages.roleHr),
    Admin: intl.formatMessage(adminUserMessages.roleAdmin),
  };
  const form = useForm<CreateUserFormValues>({
    resolver: zodResolver(createUserSchema),
    defaultValues: {
      fullName: "",
      email: "",
      password: "",
      role: "User",
    },
  });

  const createUserMutation = useMutation({
    ...postApiUsersMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      toast.add({
        title: intl.formatMessage(adminUserMessages.createSuccessTitle),
        description: intl.formatMessage(
          adminUserValueMessages.createSuccessDescription,
          {
            name: data.fullName ?? variables.body?.fullName ?? "",
          },
        ),
        type: "success",
      });

      form.reset();
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminUserMessages.createErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminUserMessages.createErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: CreateUserFormValues) => {
    createUserMutation.mutate({
      body: {
        fullName: values.fullName.trim(),
        email: values.email.trim(),
        password: values.password,
        role: values.role,
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!createUserMutation.isPending) {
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
                {intl.formatMessage(adminUserMessages.createTitle)}
              </DialogTitle>
              <DialogDescription>
                {intl.formatMessage(adminUserMessages.createDescription)}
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
                        disabled={createUserMutation.isPending}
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
                        disabled={createUserMutation.isPending}
                        autoComplete="email"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="password"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>
                      {intl.formatMessage(adminUserMessages.formPassword)}
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="password"
                        placeholder={intl.formatMessage(
                          adminUserMessages.formPasswordPlaceholder,
                        )}
                        disabled={createUserMutation.isPending}
                        autoComplete="new-password"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="role"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>
                      {intl.formatMessage(adminUserMessages.formRole)}
                    </FormLabel>
                    <Select
                      items={roleOptions}
                      value={field.value}
                      disabled={createUserMutation.isPending}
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
                              adminUserMessages.rolePlaceholder,
                            )}
                          >
                            {(value: string | null) =>
                              value
                                ? (roleOptions[value] ?? value)
                                : intl.formatMessage(
                                    adminUserMessages.rolePlaceholder,
                                  )
                            }
                          </SelectValue>
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectGroup>
                          <SelectItem value="User">
                            {roleOptions.User}
                          </SelectItem>
                          <SelectItem value="KostOwner">
                            {roleOptions.KostOwner}
                          </SelectItem>
                          <SelectItem value="HumanResources">
                            {roleOptions.HumanResources}
                          </SelectItem>
                          <SelectItem value="Admin">
                            {roleOptions.Admin}
                          </SelectItem>
                        </SelectGroup>
                      </SelectContent>
                    </Select>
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
                disabled={createUserMutation.isPending}
              >
                {intl.formatMessage(adminUserMessages.cancel)}
              </Button>
              <Button type="submit" disabled={createUserMutation.isPending}>
                {createUserMutation.isPending && (
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                )}
                {intl.formatMessage(adminUserMessages.createSubmit)}
              </Button>
            </DialogFooter>
          </form>
        </Form>
      </DialogContent>
    </Dialog>
  );
}
