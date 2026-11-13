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
  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Pulihkan Draf Formulir?</AlertDialogTitle>
          <AlertDialogDescription>
            Kami menemukan draf pendaftaran kost yang belum selesai tersimpan di
            peramban Anda. Apakah Anda ingin melanjutkan pengisian dari draf ini
            atau memulai formulir baru?
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel onClick={onDiscard}>Mulai Baru</AlertDialogCancel>
          <AlertDialogAction
            type="button"
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
            }}
          >
            Lanjutkan Draf
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
