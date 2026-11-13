import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { AlertTriangle } from "lucide-react";
import type { RoomTier } from "./types";

export interface DeleteRoomDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  room: RoomTier | null;
  isLastRoom?: boolean;
  isDeleting?: boolean;
  onConfirm: () => void;
}

export function DeleteRoomDialog({
  open,
  onOpenChange,
  room,
  isLastRoom = false,
  isDeleting = false,
  onConfirm,
}: DeleteRoomDialogProps) {
  if (!room) return null;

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
            disabled={isDeleting}
          >
            Batal
          </Button>
          <Button
            type="button"
            variant="destructive"
            size="sm"
            onClick={onConfirm}
            disabled={isDeleting}
          >
            {isDeleting ? "Menghapus..." : "Ya, Hapus Kamar"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

