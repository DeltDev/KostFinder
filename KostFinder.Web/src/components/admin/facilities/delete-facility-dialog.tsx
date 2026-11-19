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
import { commonMessages } from "@/i18n/messages";
import { adminMessages, adminValueMessages } from "@/i18n/messages/admin";
import { Loader2 } from "lucide-react";
import { useState } from "react";
import { useIntl } from "react-intl";
import type { AdminFacility } from "../types";

export interface DeleteFacilityDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  facility: AdminFacility | null;
  onConfirm: (id: number) => Promise<void>;
}

export function DeleteFacilityDialog({
  open,
  onOpenChange,
  facility,
  onConfirm,
}: DeleteFacilityDialogProps) {
  const intl = useIntl();
  const [isDeleting, setIsDeleting] = useState(false);

  const handleConfirm = async () => {
    if (!facility || isDeleting) return;

    try {
      setIsDeleting(true);
      await onConfirm(facility.id);
      onOpenChange(false);
    } catch {
      // Failure is reported by the page-level mutation toast; keep the dialog open.
    } finally {
      setIsDeleting(false);
    }
  };

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {intl.formatMessage(adminMessages.facilitiesDeleteDialogTitle)}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {intl.formatMessage(
              adminValueMessages.facilitiesDeleteDialogDescription,
              { name: facility?.name ?? "" },
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isDeleting}>
            {intl.formatMessage(commonMessages.cancel)}
          </AlertDialogCancel>
          <AlertDialogAction onClick={handleConfirm} disabled={isDeleting}>
            {isDeleting && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            {intl.formatMessage(adminMessages.facilitiesDeleteDialogConfirm)}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
