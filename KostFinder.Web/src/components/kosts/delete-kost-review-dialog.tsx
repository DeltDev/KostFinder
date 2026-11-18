import {
  getApiReviewsKostByKostIdQueryKey,
  getApiReviewsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import { deleteApiReviewsById } from "@/api/sdk.gen";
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
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { forgetAuthoredReview } from "./review-identity";

export interface DeleteKostReviewDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  reviewId?: string;
  kostId: string;
  kostName?: string | null;
  /** HR/Admin callers delete any review; an author currently gets 403 and is told why. */
  isStaff?: boolean;
}

/** Carries the HTTP status the generated client hides when `throwOnError` is on. */
class ReviewDeleteError extends Error {
  constructor(
    readonly status: number,
    message: string,
  ) {
    super(message);
    this.name = "ReviewDeleteError";
  }
}

export function DeleteKostReviewDialog({
  open,
  onOpenChange,
  reviewId,
  kostId,
  kostName,
  isStaff = false,
}: DeleteKostReviewDialogProps) {
  const queryClient = useQueryClient();

  const refreshReviews = () => {
    queryClient.invalidateQueries({
      queryKey: getApiReviewsKostByKostIdQueryKey({ path: { kostId } }),
    });
    queryClient.invalidateQueries({ queryKey: getApiReviewsQueryKey() });
  };

  const deleteMutation = useMutation({
    // Called through the raw SDK so the status code stays available: the API answers a non-staff author
    // with an empty 403 body, which `throwOnError` would turn into an object carrying no status.
    mutationFn: async (id: string) => {
      const { data, error, response } = await deleteApiReviewsById({
        path: { id },
        throwOnError: false,
      });

      if (!response || !response.ok || error) {
        throw new ReviewDeleteError(
          response?.status ?? 0,
          getErrorMessage(error, "Gagal menghapus ulasan."),
        );
      }

      return data;
    },
    onSuccess: () => {
      forgetAuthoredReview(kostId);
      refreshReviews();
      toast.add({
        title: "Ulasan Dihapus",
        description: "Ulasan berhasil dihapus.",
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      const status = error instanceof ReviewDeleteError ? error.status : 0;

      if (status === 403 && !isStaff) {
        toast.add({
          title: "Gagal Menghapus Ulasan",
          description:
            "Penghapusan ulasan oleh penulis belum didukung server. Silakan hubungi admin untuk menghapus ulasan ini.",
          type: "error",
        });
        return;
      }

      toast.add({
        title: "Gagal Menghapus Ulasan",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menghapus ulasan.",
        ),
        type: "error",
      });

      // The row is already gone: refresh so the stale card disappears.
      if (status === 404) refreshReviews();
    },
  });

  const handleConfirm = async () => {
    if (!reviewId) return;

    try {
      await deleteMutation.mutateAsync(reviewId);
    } catch {
      // The mutation already reported the failure and the dialog stays open.
    }
  };

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Hapus Ulasan?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus ulasan untuk{" "}
            <span className="font-medium text-foreground">
              {kostName || "kost ini"}
            </span>
            ? Tindakan ini akan menghapus penilaian dan foto yang telah
            dibagikan.
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteMutation.isPending}>
            Batal
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirm}
            disabled={!reviewId || deleteMutation.isPending}
            className="cursor-pointer"
          >
            {deleteMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            <span>Hapus Ulasan</span>
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
