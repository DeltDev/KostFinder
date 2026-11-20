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
import { manageRoomMessages } from "@/i18n/messages/manage-rooms";
import { useIntl } from "react-intl";

export interface RoomDraftRestoreDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onConfirm: () => void;
  onDiscard: () => void;
}

export function RoomDraftRestoreDialog({
  open,
  onOpenChange,
  onConfirm,
  onDiscard,
}: RoomDraftRestoreDialogProps) {
  const intl = useIntl();

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(manageRoomMessages.draftTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(manageRoomMessages.draftDescription)}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel onClick={onDiscard}>
            {intl.formatMessage(manageRoomMessages.draftStartNew)}
          </AlertDialogCancel>
          <AlertDialogAction
            type="button"
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
            }}
          >
            {intl.formatMessage(manageRoomMessages.draftContinue)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
