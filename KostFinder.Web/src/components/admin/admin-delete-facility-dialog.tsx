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
import { Loader2 } from "lucide-react";
import { useState } from "react";
import type { AdminFacility } from "./types";

export interface AdminDeleteFacilityDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  facility: AdminFacility | null;
  onConfirm: (id: number) => Promise<void>;
}

export function AdminDeleteFacilityDialog({
  open,
  onOpenChange,
  facility,
  onConfirm,
}: AdminDeleteFacilityDialogProps) {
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
          <AlertDialogTitle>Hapus Fasilitas?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus fasilitas &quot;
            {facility?.name}&quot; dari master data? Tindakan ini tidak dapat
            dibatalkan.
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isDeleting}>Batal</AlertDialogCancel>
          <AlertDialogAction onClick={handleConfirm} disabled={isDeleting}>
            {isDeleting && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            Hapus
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
