import {
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdStatusMutation,
} from "@/api/@tanstack/react-query.gen";
import type { PublicationStatus } from "@/api/types.gen";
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

export interface ToggleKostStatusDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
  targetStatus: PublicationStatus;
}

export function ToggleKostStatusDialog({
  open,
  onOpenChange,
  kost,
  targetStatus,
}: ToggleKostStatusDialogProps) {
  const queryClient = useQueryClient();
  const isPublishing = targetStatus === "Public";

  const toggleStatusMutation = useMutation({
    ...patchApiKostsByIdStatusMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      toast.add({
        title: "Status Listing Diubah",
        description: `Status listing berhasil diubah menjadi ${isPublishing ? "Publik" : "Privat"}.`,
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mengubah Status",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memperbarui status kost.",
        ),
        type: "error",
      });
    },
  });

  const handleConfirm = () => {
    if (!kost?.id) return;

    toggleStatusMutation.mutate({
      path: { id: kost.id },
      body: { status: targetStatus },
    });
  };

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>
            {isPublishing ? "Publikasikan Kost?" : "Jadikan Kost Privat?"}
          </AlertDialogTitle>
          <AlertDialogDescription>
            {isPublishing ? (
              <>
                Listing properti <strong>{kost?.name ?? "kost ini"}</strong>{" "}
                akan ditayangkan ke publik dan dapat dicari serta dilihat oleh
                calon penyewa kost.
              </>
            ) : (
              <>
                Listing properti <strong>{kost?.name ?? "kost ini"}</strong>{" "}
                akan disembunyikan dari katalog pencarian publik dan hanya dapat
                diakses oleh Anda atau pengelola kost.
              </>
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={toggleStatusMutation.isPending}>
            Batal
          </AlertDialogCancel>
          <AlertDialogAction
            onClick={(e) => {
              e.preventDefault();
              handleConfirm();
            }}
            disabled={toggleStatusMutation.isPending}
            variant={isPublishing ? "default" : "destructive"}
          >
            {toggleStatusMutation.isPending && (
              <Loader2 className="size-4 animate-spin mr-2" />
            )}
            {isPublishing ? "Ya, Publikasikan" : "Ya, Jadikan Privat"}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
