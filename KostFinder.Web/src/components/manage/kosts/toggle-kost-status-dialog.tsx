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
import { Loader2 } from "lucide-react";
import type { ManagedKost } from "./types";

export interface ToggleKostStatusDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
  targetStatus: PublicationStatus;
  isPending?: boolean;
  onConfirm: () => void;
}

export function ToggleKostStatusDialog({
  open,
  onOpenChange,
  kost,
  targetStatus,
  isPending = false,
  onConfirm,
}: ToggleKostStatusDialogProps) {
  const isPublishing = targetStatus === "Public";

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
                Listing properti <strong>{kost?.name ?? "kost ini"}</strong> akan
                ditayangkan ke publik dan dapat dicari serta dilihat oleh calon
                penyewa kost.
              </>
            ) : (
              <>
                Listing properti <strong>{kost?.name ?? "kost ini"}</strong> akan
                disembunyikan dari katalog pencarian publik dan hanya dapat diakses
                oleh Anda atau pengelola kost.
              </>
            )}
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={isPending}>Batal</AlertDialogCancel>
          <AlertDialogAction
            onClick={(e) => {
              e.preventDefault();
              onConfirm();
            }}
            disabled={isPending}
            variant={isPublishing ? "default" : "destructive"}
          >
            {isPending && <Loader2 className="size-4 animate-spin mr-2" />}
            {isPublishing ? "Ya, Publikasikan" : "Ya, Jadikan Privat"}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
