import {
  deleteApiOfficesByIdMutation,
  getApiKostsQueryKey,
  getApiOfficesManageQueryKey,
  getApiOfficesManageSummaryQueryKey,
  getApiOfficesQueryKey,
  postApiOfficesByIdRestoreMutation,
} from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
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
import { adminMessages, adminValueMessages } from "@/i18n/messages/admin";
import { commonMessages } from "@/i18n/messages/common";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useIntl } from "react-intl";

export interface DeleteOfficeDialogProps {
  open: boolean;
  office: OfficeResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteOfficeDialog({
  open,
  office,
  onOpenChange,
}: DeleteOfficeDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const invalidateOfficeQueries = () => {
    queryClient.invalidateQueries({ queryKey: getApiOfficesManageQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiOfficesManageSummaryQueryKey(),
    });
    queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
    queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
  };

  const restoreOfficeMutation = useMutation({
    ...postApiOfficesByIdRestoreMutation(),
    onSuccess: (restoredOffice) => {
      invalidateOfficeQueries();

      toast.add({
        title: intl.formatMessage(adminMessages.officesToastRestoreTitle),
        description: intl.formatMessage(
          adminValueMessages.officesToastRestoreDescription,
          {
            name:
              restoredOffice?.name ??
              intl.formatMessage(adminMessages.branchFallback),
          },
        ),
        type: "success",
      });
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminMessages.officesToastRestoreErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminMessages.officesToastRestoreErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const deleteOfficeMutation = useMutation({
    ...deleteApiOfficesByIdMutation(),
    onSuccess: (_data, variables) => {
      const deletedId = variables.path.id;
      const deletedName =
        office?.name ?? intl.formatMessage(adminMessages.branchFallback);

      invalidateOfficeQueries();

      const toastId = toast.add({
        title: intl.formatMessage(adminMessages.officesToastDeleteTitle),
        description: intl.formatMessage(
          adminValueMessages.officesToastDeleteDescription,
          { name: deletedName },
        ),
        type: "success",
        timeout: 8000,
        actionProps: {
          children: intl.formatMessage(adminMessages.undo),
          onClick: () => {
            toast.close(toastId);
            restoreOfficeMutation.mutate({
              path: { id: deletedId },
            });
          },
        },
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(adminMessages.officesToastDeleteErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(adminMessages.officesToastDeleteErrorFallback),
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!office?.id || deleteOfficeMutation.isPending) return;

    deleteOfficeMutation.mutate({
      path: { id: office.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteOfficeMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(adminMessages.officesDeleteDialogTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(
              adminMessages.officesDeleteDialogDescriptionPrefix,
            )}{" "}
            <span className="font-medium text-foreground">
              {office?.name || "-"}
            </span>
            {office?.city ? ` (${office.city})` : ""}
            {intl.formatMessage(
              adminMessages.officesDeleteDialogDescriptionSuffix,
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteOfficeMutation.isPending}>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteOfficeMutation.isPending}
          >
            {deleteOfficeMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            {intl.formatMessage(adminMessages.officesDeleteDialogConfirm)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
