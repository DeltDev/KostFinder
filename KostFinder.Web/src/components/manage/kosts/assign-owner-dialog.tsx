import { MOCK_ADMIN_USERS } from "@/components/admin";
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
import { useEffect, useMemo, useState } from "react";
import type { ManagedKost } from "./types";

export interface AssignOwnerDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  kost: ManagedKost | null;
  onAssign: (kost: ManagedKost, targetOwner?: { id: string; fullName: string }) => void;
}

export function AssignOwnerDialog({
  open,
  onOpenChange,
  kost,
  onAssign,
}: AssignOwnerDialogProps) {
  const [selectedOwnerId, setSelectedOwnerId] = useState<string>("");

  useEffect(() => {
    if (kost) {
      setSelectedOwnerId(kost.ownerId ?? "unassigned");
    } else {
      setSelectedOwnerId("unassigned");
    }
  }, [kost, open]);

  const availableOwners = useMemo(() => {
    return MOCK_ADMIN_USERS.filter((u) => u.role === "KostOwner");
  }, []);

  const handleSave = () => {
    if (!kost) return;
    const targetOwner = availableOwners.find(
      (o) => o.id === selectedOwnerId && selectedOwnerId !== "unassigned"
    );

    onAssign(
      kost,
      targetOwner ? { id: targetOwner.id, fullName: targetOwner.fullName } : undefined
    );
    onOpenChange(false);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>Tautkan Pemilik Kost (Delegasi)</DialogTitle>
          <DialogDescription>
            Tautkan properti <strong>{kost?.name}</strong> ke akun Kost Owner
            terdaftar agar pemilik dapat mengelola kamar secara mandiri.
          </DialogDescription>
        </DialogHeader>

        <FieldGroup className="py-2">
          <Field>
            <FieldLabel>Pilih Kost Owner</FieldLabel>
            <Select
              value={selectedOwnerId}
              onValueChange={(val) => setSelectedOwnerId(val ?? "unassigned")}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Pilih akun Kost Owner..." />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="unassigned">
                  -- Belum Ada Pemilik (Unassigned) --
                </SelectItem>
                {availableOwners.map((owner) => (
                  <SelectItem key={owner.id} value={owner.id}>
                    {owner.fullName} ({owner.email})
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </Field>
        </FieldGroup>

        <DialogFooter className="gap-2 sm:gap-0">
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Batal
          </Button>
          <Button onClick={handleSave}>Simpan Delegasi</Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
