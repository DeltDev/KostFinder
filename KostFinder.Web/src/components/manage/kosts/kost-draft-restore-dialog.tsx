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
import { manageKostMessages } from "@/i18n/messages/manage-kosts";
import { useIntl } from "react-intl";

export interface KostDraftRestoreDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onConfirm: () => void;
  onDiscard: () => void;
}

export function KostDraftRestoreDialog({
  open,
  onOpenChange,
  onConfirm,
  onDiscard,
}: KostDraftRestoreDialogProps) {
  const intl = useIntl();

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(manageKostMessages.draftTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(manageKostMessages.draftDescription)}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel onClick={onDiscard}>
            {intl.formatMessage(manageKostMessages.draftStartNew)}
          </AlertDialogCancel>
          <AlertDialogAction
            type="button"
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
            }}
          >
            {intl.formatMessage(manageKostMessages.draftContinue)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
