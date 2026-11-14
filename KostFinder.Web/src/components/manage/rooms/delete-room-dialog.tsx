import {
  deleteApiRoomsByIdMutation,
  getApiKostsByIdQueryKey,
  getApiKostsQueryKey,
} from "@/api/@tanstack/react-query.gen";
import type { RoomDetailResponseDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { AlertTriangle, Loader2 } from "lucide-react";

export interface DeleteRoomDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  room: RoomDetailResponseDto | null;
  kostId: string;
  isLastRoom?: boolean;
}

export function DeleteRoomDialog({
  open,
  onOpenChange,
  room,
  kostId,
  isLastRoom = false,
}: DeleteRoomDialogProps) {
  const queryClient = useQueryClient();

  const deleteRoomMutation = useMutation({
    ...deleteApiRoomsByIdMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });
      toast.add({
        title: "Tipe Kamar Dihapus",
        description: `Tipe kamar "${room?.name ?? ""}" berhasil dihapus.`,
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menghapus Tipe Kamar",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menghapus tipe kamar."
        ),
        type: "error",
      });
    },
  });

  if (!room) return null;

  const handleDelete = () => {
    if (!room.id) return;
    deleteRoomMutation.mutate({
      path: { id: room.id },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-md">
        <DialogHeader>
          <div className="flex items-center gap-3">
            <div className="flex size-10 items-center justify-center rounded-full bg-destructive/10 text-destructive shrink-0">
              <AlertTriangle className="size-5" />
            </div>
            <div>
              <DialogTitle className="text-base font-semibold">
                Hapus Tipe Kamar
              </DialogTitle>
              <DialogDescription className="text-xs text-muted-foreground mt-0.5">
                Konfirmasi penghapusan unit tipe kamar
              </DialogDescription>
            </div>
          </div>
        </DialogHeader>

        <div className="flex flex-col gap-3 py-2 text-xs">
          <p className="text-foreground">
            Apakah Anda yakin ingin menghapus tipe kamar{" "}
            <span className="font-semibold text-foreground">"{room.name}"</span>?
          </p>

          {isLastRoom ? (
            <div className="rounded-lg border border-amber-500/30 bg-amber-500/10 p-3 text-amber-700 dark:text-amber-300">
              <p className="font-semibold text-[11px] mb-1">
                ⚠️ Peringatan: Ini Adalah Tipe Kamar Terakhir
              </p>
              <p className="text-[11px] leading-relaxed">
                Menghapus tipe kamar terakhir akan mereset tarif termurah kost menjadi Rp 0, dan otomatis mengembalikan status tayang kost menjadi <strong>Draft</strong>.
              </p>
            </div>
          ) : (
            <p className="text-muted-foreground leading-relaxed">
              Harga termurah kost (<span className="italic">Base Price Monthly</span>) akan otomatis dikalkulasi ulang berdasarkan sisa tipe kamar yang masih aktif.
            </p>
          )}
        </div>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={() => onOpenChange(false)}
            disabled={deleteRoomMutation.isPending}
          >
            Batal
          </Button>
          <Button
            type="button"
            variant="destructive"
            size="sm"
            onClick={handleDelete}
            disabled={deleteRoomMutation.isPending}
            className="gap-2"
          >
            {deleteRoomMutation.isPending ? (
              <>
                <Loader2 className="size-3.5 animate-spin" />
                <span>Menghapus...</span>
              </>
            ) : (
              "Ya, Hapus Kamar"
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
