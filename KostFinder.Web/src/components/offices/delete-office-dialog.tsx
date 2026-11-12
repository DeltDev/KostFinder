import {
  deleteApiOfficesByIdMutation,
  getApiKostsQueryKey,
  getApiOfficesQueryKey,
  getApiOfficesSummaryQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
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

export interface DeleteOfficeDialogProps {
  open: boolean;
  office: OfficeResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function DeleteOfficeDialog({
  open,
  office,
  onOpenChange,
}: DeleteOfficeDialogProps) {
  const queryClient = useQueryClient();

  const deleteOfficeMutation = useMutation({
    ...deleteApiOfficesByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiOfficesSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });

      toast.add({
        title: "Cabang Dihapus",
        description: `Lokasi kantor ${office?.name || "cabang"} berhasil dihapus.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menghapus Cabang",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menghapus lokasi kantor.",
        ),
        type: "error",
      });
    },
  });

  const handleConfirmDelete = () => {
    if (!office?.id || deleteOfficeMutation.isPending) return;

    deleteOfficeMutation.mutate({
      path: { id: office.id },
    });
  };

  return (
    <AlertDialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!deleteOfficeMutation.isPending) {
          onOpenChange(nextOpen);
        }
      }}
    >
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Hapus Lokasi Kantor?</AlertDialogTitle>
          <AlertDialogDescription>
            Apakah Anda yakin ingin menghapus lokasi kantor{" "}
            <span className="font-medium text-foreground">
              {office?.name || "-"}
            </span>
            {office?.city ? ` (${office.city})` : ""}? Kantor yang dihapus
            tidak akan muncul lagi di daftar kantor maupun filter jarak kost.
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel disabled={deleteOfficeMutation.isPending}>
            Batal
          </AlertDialogCancel>
          <AlertDialogAction
            variant="destructive"
            onClick={handleConfirmDelete}
            disabled={deleteOfficeMutation.isPending}
          >
            {deleteOfficeMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            Hapus Cabang
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
