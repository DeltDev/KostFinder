import {
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiUsersKostOwnersOptions,
  patchApiKostsByIdOwnerMutation,
} from "@/api/@tanstack/react-query.gen";
import type { KostOwnerOptionDto } from "@/api/types.gen";
import {
  Alert,
  AlertAction,
  AlertDescription,
  AlertTitle,
} from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxInput,
  ComboboxItem,
  ComboboxList,
} from "@/components/ui/combobox";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Field,
  FieldDescription,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { AlertCircle, Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import type { ManagedKost } from "./types";

interface KostOwnerOption {
  id: string;
  fullName: string;
  email: string;
}

const UNASSIGNED_OWNER: KostOwnerOption = {
  id: "unassigned",
  fullName: "Belum Ada Pemilik",
  email: "",
};

export interface AssignOwnerDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
}

export function AssignOwnerDialog({
  open,
  onOpenChange,
  kost,
}: AssignOwnerDialogProps) {
  const queryClient = useQueryClient();
  const [selectedOwnerId, setSelectedOwnerId] = useState<string>("unassigned");

  useEffect(() => {
    if (kost) {
      setSelectedOwnerId(kost.ownerId ?? "unassigned");
    } else {
      setSelectedOwnerId("unassigned");
    }
  }, [kost, open]);

  const ownersQuery = useQuery({
    ...getApiUsersKostOwnersOptions(),
    enabled: open,
  });

  const ownerOptions: KostOwnerOption[] = (ownersQuery.data ?? [])
    .filter(
      (owner): owner is KostOwnerOptionDto & { id: string } =>
        Boolean(owner.id),
    )
    .map((owner) => ({
      id: owner.id,
      fullName: owner.fullName?.trim() || "Tanpa Nama",
      email: owner.email?.trim() || "",
    }));

  if (
    kost?.ownerId &&
    !ownerOptions.some((owner) => owner.id === kost.ownerId)
  ) {
    ownerOptions.unshift({
      id: kost.ownerId,
      fullName: kost.ownerName?.trim() || "Pemilik saat ini",
      email: "",
    });
  }

  const comboboxItems = [UNASSIGNED_OWNER, ...ownerOptions];

  const selectedOwner =
    comboboxItems.find((owner) => owner.id === selectedOwnerId) ?? null;

  const assignOwnerMutation = useMutation({
    ...patchApiKostsByIdOwnerMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });

      const isAssigned = Boolean(variables.body?.ownerId);
      toast.add({
        title: isAssigned ? "Kepemilikan Ditautkan" : "Kepemilikan Dicabut",
        description: isAssigned
          ? `${kost?.name ?? "Kost"} berhasil ditautkan ke ${data?.ownerName ?? "pemilik baru"}.`
          : `Tautan kepemilikan ${kost?.name ?? "kost"} dicabut.`,
        type: "success",
      });
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menyimpan Delegasi",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menyimpan delegasi kepemilikan.",
        ),
        type: "error",
      });
    },
  });

  const handleSave = () => {
    if (!kost?.id || assignOwnerMutation.isPending) return;

    const targetOwner = ownerOptions.find(
      (owner) => owner.id === selectedOwnerId,
    );

    assignOwnerMutation.mutate({
      path: { id: kost.id },
      body: { ownerId: targetOwner?.id ?? null },
    });
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Tautkan Pemilik Kost (Delegasi)</DialogTitle>
          <DialogDescription>
            Tautkan properti <strong>{kost?.name}</strong> ke akun Kost Owner
            terdaftar agar pemilik dapat mengelola kamar secara mandiri.
          </DialogDescription>
        </DialogHeader>

        <FieldGroup>
          <Field>
            <FieldLabel htmlFor="assign-owner-combobox">
              Pilih Kost Owner
            </FieldLabel>
            <Combobox
              items={comboboxItems}
              value={selectedOwner}
              onValueChange={(owner) =>
                setSelectedOwnerId(owner?.id ?? "unassigned")
              }
              itemToStringLabel={(owner) => owner?.fullName ?? ""}
              isItemEqualToValue={(a, b) => a?.id === b?.id}
              autoHighlight
            >
              <ComboboxInput
                id="assign-owner-combobox"
                placeholder={
                  ownersQuery.isLoading
                    ? "Memuat daftar Kost Owner..."
                    : "Cari atau pilih Kost Owner..."
                }
                disabled={ownersQuery.isLoading}
              />
              <ComboboxContent>
                <ComboboxEmpty>Kost Owner tidak ditemukan.</ComboboxEmpty>
                <ComboboxList>
                  {(owner: KostOwnerOption) => (
                    <ComboboxItem key={owner.id} value={owner}>
                      {owner.email
                        ? `${owner.fullName} (${owner.email})`
                        : owner.fullName}
                    </ComboboxItem>
                  )}
                </ComboboxList>
              </ComboboxContent>
            </Combobox>

            {ownersQuery.isError && (
              <Alert variant="destructive">
                <AlertCircle />
                <AlertTitle>Gagal memuat daftar Kost Owner</AlertTitle>
                <AlertDescription>
                  {getErrorMessage(
                    ownersQuery.error,
                    "Terjadi kesalahan saat memuat data.",
                  )}
                </AlertDescription>
                <AlertAction>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => ownersQuery.refetch()}
                    disabled={ownersQuery.isFetching}
                  >
                    Coba Lagi
                  </Button>
                </AlertAction>
              </Alert>
            )}

            {ownersQuery.isSuccess && ownerOptions.length === 0 && (
              <FieldDescription>
                Belum ada akun Kost Owner terdaftar.
              </FieldDescription>
            )}
          </Field>
        </FieldGroup>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={() => onOpenChange(false)}
            disabled={assignOwnerMutation.isPending}
          >
            Batal
          </Button>
          <Button
            onClick={handleSave}
            disabled={ownersQuery.isLoading || assignOwnerMutation.isPending}
          >
            {assignOwnerMutation.isPending && (
              <Loader2 className="animate-spin" data-icon="inline-start" />
            )}
            Simpan Delegasi
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
