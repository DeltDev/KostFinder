import type { PublicReviewDto } from "@/api/types.gen";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  KostReviewForm,
  type CreateKostReviewFormValues,
} from "./kost-review-form";

export interface KostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kostId: string;
  kostName?: string;
  review?: PublicReviewDto | null;
  onSuccess?: (values: CreateKostReviewFormValues) => void;
}

export function KostReviewDialog({
  open,
  onOpenChange,
  kostId,
  kostName,
  review,
  onSuccess,
}: KostReviewDialogProps) {
  const isEdit = !!review;

  const handleSuccess = (values: CreateKostReviewFormValues) => {
    onSuccess?.(values);
    onOpenChange(false);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{isEdit ? "Edit Ulasan" : "Tulis Ulasan"}</DialogTitle>
          <DialogDescription>
            {isEdit
              ? `Perbarui ulasan dan penilaian Anda untuk ${kostName || "kost ini"}.`
              : `Bagikan pengalaman Anda tinggal atau berkunjung di ${kostName || "kost ini"}.`}
          </DialogDescription>
        </DialogHeader>

        <KostReviewForm
          kostId={kostId}
          initialData={review}
          onSuccess={handleSuccess}
          onCancel={() => onOpenChange(false)}
        />
      </DialogContent>
    </Dialog>
  );
}
