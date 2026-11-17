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
import { Loader2 } from "lucide-react";
import { useState } from "react";

export interface DeleteKostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  reviewId?: string;
  kostName?: string;
  onConfirm?: (reviewId?: string) => Promise<void> | void;
}

export function DeleteKostReviewDialog({
  open,
  onOpenChange,
  reviewId,
  kostName,
  onConfirm,
}: DeleteKostReviewDialogProps) {
  const [isDeleting, setIsDeleting] = useState(false);

  const handleConfirm = async () => {
    try {
      setIsDeleting(true);
      await onConfirm?.(reviewId);
      toast.add({
        title: "Ulasan Dihapus",
        description: "Ulasan Anda berhasil dihapus.",
        type: "success",
      });
      onOpenChange(false);
    } catch {
      toast.add({
        title: "Gagal Menghapus Ulasan",
        description: "Terjadi kesalahan saat menghapus ulasan Anda.",
        type: "error",
      });
    } finally {
      setIsDeleting(false);
    }
  };

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Hapus Ulasan?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus ulasan Anda untuk{" "}
            <span className="font-medium text-foreground">
              {kostName || "kost ini"}
            </span>
            ? Tindakan ini akan menghapus penilaian dan foto yang telah Anda bagikan.
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isDeleting}>Batal</AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirm}
            disabled={isDeleting}
            className="cursor-pointer"
          >
            {isDeleting && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            <span>Hapus Ulasan</span>
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
