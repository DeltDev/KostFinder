import {
  deleteApiKostsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiKostsQueryKey,
  postApiKostsByIdRestoreMutation,
} from "@/api/@tanstack/react-query.gen";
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
import { commonMessages } from "@/i18n/messages/common";
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useIntl } from "react-intl";
import type { ManagedKost } from "./types";

export interface DeleteKostDialogProps {
  open: boolean;
  kost: ManagedKost | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteKostDialog({
  open,
  kost,
  onOpenChange,
}: DeleteKostDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const invalidateKostQueries = (kostId?: string) => {
    queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiKostsManageSummaryQueryKey(),
    });
    queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
    if (kostId) {
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
    }
  };

  const restoreKostMutation = useMutation({
    ...postApiKostsByIdRestoreMutation(),
    onSuccess: (restoredKost) => {
      invalidateKostQueries(restoredKost?.id);

      toast.add({
        title: intl.formatMessage(manageKostMessages.deleteRestoredTitle),
        description: intl.formatMessage(
          manageKostValueMessages.deleteRestoredDescription,
          {
            kostName:
              restoredKost?.name ||
              intl.formatMessage(manageKostMessages.deleteFallbackName),
          },
        ),
        type: "success",
      });
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageKostMessages.deleteRestoreErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageKostMessages.deleteRestoreErrorDescription),
        ),
        type: "error",
      });
    },
  });

  const deleteKostMutation = useMutation({
    ...deleteApiKostsByIdMutation(),
    onSuccess: (_data, variables) => {
      const deletedId = variables.path.id;
      const deletedName =
        kost?.name || intl.formatMessage(manageKostMessages.deleteFallbackName);

      invalidateKostQueries(deletedId);

      const toastId = toast.add({
        title: intl.formatMessage(manageKostMessages.deleteDeletedTitle),
        description: intl.formatMessage(
          manageKostValueMessages.deleteDeletedDescription,
          { kostName: deletedName },
        ),
        type: "success",
        timeout: 8000,
        actionProps: {
          children: intl.formatMessage(manageKostMessages.deleteUndo),
          onClick: () => {
            toast.close(toastId);
            restoreKostMutation.mutate({
              path: { id: deletedId },
            });
          },
        },
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageKostMessages.deleteDeleteErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageKostMessages.deleteDeleteErrorDescription),
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!kost?.id || deleteKostMutation.isPending) return;

    deleteKostMutation.mutate({
      path: { id: kost.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteKostMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(manageKostMessages.deleteTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(manageKostMessages.deleteDescriptionPrefix)}{" "}
            <span className="font-medium text-foreground">
              {kost?.name ||
                intl.formatMessage(manageKostMessages.deleteFallbackName)}
            </span>
            {intl.formatMessage(manageKostMessages.deleteDescriptionSuffix)}
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteKostMutation.isPending}>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteKostMutation.isPending}
          >
            {deleteKostMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            {intl.formatMessage(manageKostMessages.deleteKost)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
