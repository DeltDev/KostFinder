import {
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  patchApiKostsByIdStatusMutation,
} from "@/api/@tanstack/react-query.gen";
import type { PublicationStatus } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import type { ManagedKost } from "./types";

export interface ToggleKostStatusDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
}

export function ToggleKostStatusDialog({
  open,
  onOpenChange,
  kost,
}: ToggleKostStatusDialogProps) {
  const queryClient = useQueryClient();
  const [selectedStatus, setSelectedStatus] =
    useState<PublicationStatus>("Private");

  useEffect(() => {
    if (kost) {
      setSelectedStatus((kost.status as PublicationStatus) || "Private");
    }
  }, [kost, open]);

  const updateStatusMutation = useMutation({
    ...patchApiKostsByIdStatusMutation(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      const isPublic = selectedStatus === "Public";
      toast.add({
        title: "Status Berhasil Diperbarui",
        description: `Status properti "${kost?.name ?? "Kost"}" kini menjadi ${
          isPublic ? "Publik" : "Privat"
        }.`,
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

  const handleSave = () => {
    if (!kost?.id) return;

    updateStatusMutation.mutate({
      path: { id: kost.id },
      body: { status: selectedStatus },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Ubah Status Publikasi</DialogTitle>
          <DialogDescription>
            Pilih status publikasi untuk properti{" "}
            <strong>{kost?.name ?? "kost"}</strong>.
          </DialogDescription>
        </DialogHeader>

        <FieldGroup className="py-2">
          <Field>
            <FieldLabel>Status Properti</FieldLabel>
            <Select
              value={selectedStatus}
              onValueChange={(val) => {
                if (val === "Public" || val === "Private") {
                  setSelectedStatus(val);
                }
              }}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Pilih status..." />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="Public">Publik</SelectItem>
                <SelectItem value="Private">Privat</SelectItem>
              </SelectContent>
            </Select>
          </Field>
        </FieldGroup>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button
            variant="outline"
            disabled={updateStatusMutation.isPending}
            onClick={() => onOpenChange(false)}
          >
            Batal
          </Button>
          <Button
            onClick={handleSave}
            disabled={updateStatusMutation.isPending}
          >
            {updateStatusMutation.isPending && (
              <Loader2 className="size-4 animate-spin mr-2" />
            )}
            Simpan Status
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
