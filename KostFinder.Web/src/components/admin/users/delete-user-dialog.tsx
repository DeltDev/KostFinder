import {
  deleteApiUsersByIdMutation,
  getApiUsersQueryKey,
  getApiUsersSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { UserResponseDto } from "@/api/types.gen";
import { Alert, AlertDescription } from "@/components/ui/alert";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks/use-auth";
import {
  adminUserMessages,
  adminUserValueMessages,
} from "@/i18n/messages/admin-users";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";
import { useIntl } from "react-intl";

export interface DeleteUserDialogProps {
  open: boolean;
  user: UserResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteUserDialog({
  open,
  user,
  onOpenChange,
}: DeleteUserDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();
  const currentUser = useAuth((state) => state.user);

  const isSelf =
    !!user?.id && !!currentUser?.id && user.id === currentUser.id;

  const deleteUserMutation = useMutation({
    ...deleteApiUsersByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiUsersQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiUsersSummaryQueryKey() });

      toast.add({
        title: intl.formatMessage(adminUserMessages.deleteSuccessTitle),
        description: intl.formatMessage(
          adminUserValueMessages.deleteSuccessDescription,
          {
            name: user?.fullName || user?.email || "-",
          },
        ),
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminUserMessages.deleteErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminUserMessages.deleteErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!user?.id || isSelf || deleteUserMutation.isPending) return;

    deleteUserMutation.mutate({
      path: { id: user.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteUserMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(adminUserMessages.deleteTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(adminUserMessages.deleteConfirmPrefix)}{" "}
            <span className="font-medium text-foreground">
              {user?.fullName || user?.email || "-"}
            </span>
            {user?.email && user?.fullName ? ` (${user.email})` : ""}
            {intl.formatMessage(adminUserMessages.deleteConfirmSuffix)}
          </AlertDialogDescription>
        </AlertDialogHeader>

        {isSelf && (
          <Alert variant="destructive">
            <AlertTriangle />
            <AlertDescription>
              {intl.formatMessage(adminUserMessages.deleteSelfWarning)}
            </AlertDescription>
          </Alert>
        )}

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteUserMutation.isPending}>
            {intl.formatMessage(adminUserMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteUserMutation.isPending || isSelf}
          >
            {deleteUserMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            {intl.formatMessage(adminUserMessages.deleteSubmit)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
