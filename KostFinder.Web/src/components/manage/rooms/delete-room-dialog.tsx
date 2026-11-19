import {
  deleteApiRoomsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { toast } from "@/components/ui/toast";
import { commonMessages } from "@/i18n/messages/common";
import {
  manageRoomMessages,
  manageRoomValueMessages,
} from "@/i18n/messages/manage-rooms";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";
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
  isLastRoom = false,
}: DeleteRoomDialogProps) {
  const intl = useIntl();
  const queryClient = useQueryClient();

  const deleteRoomMutation = useMutation({
    ...deleteApiRoomsByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });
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
    if (!room.id) return;
    deleteRoomMutation.mutate({
      path: { id: room.id },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-md">
        <DialogHeader>
          <div className="flex items-center gap-3">
            <div className="flex size-10 items-center justify-center rounded-full bg-destructive/10 text-destructive shrink-0">
              <AlertTriangle className="size-5" />
            </div>
            <div>
              <DialogTitle className="text-base font-semibold">
                {intl.formatMessage(manageRoomMessages.deleteTitle)}
              </DialogTitle>
              <DialogDescription className="text-xs text-muted-foreground mt-0.5">
                {intl.formatMessage(manageRoomMessages.deleteSubtitle)}
              </DialogDescription>
            </div>
          </div>
        </DialogHeader>

        <div className="flex flex-col gap-3 py-2 text-xs">
          <p className="text-foreground">
            {intl.formatMessage(
              manageRoomValueMessages.deleteConfirmation,
              {
                roomName: room.name,
                strong: (chunks) => (
                  <strong className="font-semibold text-foreground">
                    {chunks}
                  </strong>
                ),
              },
            )}
          </p>

          {isLastRoom ? (
            <div className="rounded-lg border border-amber-500/30 bg-amber-500/10 p-3 text-amber-700 dark:text-amber-300">
              <p className="font-semibold text-[11px] mb-1">
                {intl.formatMessage(manageRoomMessages.deleteLastRoomTitle)}
              </p>
              <p className="text-[11px] leading-relaxed">
                {intl.formatMessage(
                  manageRoomValueMessages.deleteLastRoomDescription,
                  {
                    strong: (chunks) => <strong>{chunks}</strong>,
                  },
                )}
              </p>
            </div>
          ) : (
            <p className="text-muted-foreground leading-relaxed">
              {intl.formatMessage(
                manageRoomValueMessages.deleteRecalculateDescription,
                {
                  em: (chunks) => <em>{chunks}</em>,
                },
              )}
            </p>
          )}
        </div>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={() => onOpenChange(false)}
            disabled={deleteRoomMutation.isPending}
          >
            {intl.formatMessage(commonMessages.cancel)}
          </Button>
          <Button
            type="button"
            variant="destructive"
            size="sm"
            onClick={handleDelete}
            disabled={deleteRoomMutation.isPending}
            className="gap-2"
          >
            {deleteRoomMutation.isPending ? (
              <>
                <Loader2 className="size-3.5 animate-spin" />
                <span>
                  {intl.formatMessage(manageRoomMessages.deleting)}
                </span>
              </>
            ) : (
              intl.formatMessage(manageRoomMessages.confirmDelete)
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
