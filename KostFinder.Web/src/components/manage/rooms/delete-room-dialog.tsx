import {
  deleteApiRoomsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiKostsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { RoomDetailResponseDto } from "@/api/types.gen";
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
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useIntl } from "react-intl";

export interface DeleteRoomDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  room: RoomDetailResponseDto | null;
  kostId: string;
  isLastRoom?: boolean;
}

export function DeleteRoomDialog({
  open,
  onOpenChange,
  room,
  kostId,
}: DeleteRoomDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const invalidateKostQueries = (id: string) => {
    queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiKostsManageSummaryQueryKey(),
    });
    queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiKostsByIdQueryKey({ path: { id } }),
    });
  };

  const deleteRoomMutation = useMutation({
    ...deleteApiRoomsByIdMutation(),
    onSuccess: () => {
      invalidateKostQueries(kostId);
      toast.add({
        title: intl.formatMessage(manageRoomMessages.deleteSuccessTitle),
        description: intl.formatMessage(
          manageRoomValueMessages.deleteSuccessDescription,
          { roomName: room?.name ?? "" },
        ),
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: intl.formatMessage(manageRoomMessages.deleteErrorTitle),
        description: getErrorMessage(
          error,
          intl.formatMessage(manageRoomMessages.deleteErrorDescription),
        ),
        type: "error",
      });
    },
  });

  if (!room) return null;

  const handleDelete = () => {
    if (!room.id || deleteRoomMutation.isPending) return;
    deleteRoomMutation.mutate({
      path: { id: room.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteRoomMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(manageRoomMessages.deleteTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(
              manageRoomValueMessages.deleteDescriptionPrefix,
            )}
            <strong className="font-bold text-foreground">{room.name}</strong>
            {intl.formatMessage(
              manageRoomValueMessages.deleteDescriptionSuffix,
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteRoomMutation.isPending}>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleDelete}
            disabled={deleteRoomMutation.isPending}
          >
            {deleteRoomMutation.isPending ? (
              <>
                <Loader2 className="animate-spin" data-icon="inline-start" />
                {intl.formatMessage(manageRoomMessages.deleting)}
              </>
            ) : (
              intl.formatMessage(manageRoomMessages.confirmDelete)
            )}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
