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
import {
  manageKostMessages,
  manageKostValueMessages,
} from "@/i18n/messages/manage-kosts";
import { commonMessages } from "@/i18n/messages/common";
import { useIntl } from "react-intl";

export interface DeleteKostImageDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onConfirm: () => void;
  caption?: string;
}

export function DeleteKostImageDialog({
  open,
  onOpenChange,
  onConfirm,
  caption,
}: DeleteKostImageDialogProps) {
  const intl = useIntl();

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(manageKostMessages.formDeleteImageTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {caption
              ? intl.formatMessage(
                  manageKostValueMessages.formDeleteImageDescriptionWithCaption,
                  { caption },
                )
              : intl.formatMessage(
                  manageKostMessages.formDeleteImageDescription,
                )}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
              onOpenChange(false);
            }}
          >
            {intl.formatMessage(manageKostMessages.formGalleryDeletePhoto)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
