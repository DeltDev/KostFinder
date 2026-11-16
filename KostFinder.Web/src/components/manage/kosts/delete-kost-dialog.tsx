import {
  deleteApiKostsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiKostsQueryKey,
} from "@/api/@tanstack/react-query.gen";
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
import type { ManagedKost } from "./types";

export interface DeleteKostDialogProps {
  open: boolean;
  kost: ManagedKost | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteKostDialog({
  open,
  kost,
  onOpenChange,
}: DeleteKostDialogProps) {
  const queryClient = useQueryClient();

  const deleteKostMutation = useMutation({
    ...deleteApiKostsByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
      if (kost?.id) {
        queryClient.invalidateQueries({
          queryKey: getApiKostsByIdQueryKey({ path: { id: kost.id } }),
        });
      }

      toast.add({
        title: "Kost Berhasil Dihapus",
        description: `Properti kost "${kost?.name || "kost"}" berhasil dihapus.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menghapus Kost",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menghapus properti kost.",
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!kost?.id || deleteKostMutation.isPending) return;

    deleteKostMutation.mutate({
      path: { id: kost.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteKostMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Hapus Properti Kost?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus properti kost{" "}
            <span className="font-medium text-foreground">
              {kost?.name || "ini"}
            </span>
            ? Properti kost beserta seluruh kamar dan fasilitasnya tidak akan
            lagi ditampilkan di katalog publik.
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteKostMutation.isPending}>
            Batal
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteKostMutation.isPending}
          >
            {deleteKostMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            Hapus Kost
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
