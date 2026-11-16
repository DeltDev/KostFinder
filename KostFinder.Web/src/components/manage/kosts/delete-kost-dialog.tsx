import {
  deleteApiKostsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiKostsQueryKey,
  postApiKostsByIdRestoreMutation,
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

  const invalidateKostQueries = (kostId?: string) => {
    queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
    queryClient.invalidateQueries({
      queryKey: getApiKostsManageSummaryQueryKey(),
    });
    queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
    if (kostId) {
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
    }
  };

  const restoreKostMutation = useMutation({
    ...postApiKostsByIdRestoreMutation(),
    onSuccess: (restoredKost) => {
      invalidateKostQueries(restoredKost?.id);

      toast.add({
        title: "Kost Dipulihkan",
        description: `Properti kost "${restoredKost?.name || "kost"}" berhasil dipulihkan.`,
        type: "success",
      });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Memulihkan Kost",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memulihkan properti kost.",
        ),
        type: "error",
      });
    },
  });

  const deleteKostMutation = useMutation({
    ...deleteApiKostsByIdMutation(),
    onSuccess: (_data, variables) => {
      const deletedId = variables.path.id;
      const deletedName = kost?.name || "kost";

      invalidateKostQueries(deletedId);

      const toastId = toast.add({
        title: "Kost Dihapus",
        description: `Properti kost "${deletedName}" berhasil dihapus.`,
        type: "success",
        timeout: 8000,
        actionProps: {
          children: "Urungkan",
          onClick: () => {
            toast.close(toastId);
            restoreKostMutation.mutate({
              path: { id: deletedId },
            });
          },
        },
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
