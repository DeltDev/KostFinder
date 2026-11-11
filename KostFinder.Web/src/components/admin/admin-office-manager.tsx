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
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { Switch } from "@/components/ui/switch";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import {
  Edit2,
  ExternalLink,
  MapPin,
  MoreVertical,
  Plus,
  Search,
  Trash2,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";
import type { OfficeBranch } from "./types";

export interface AdminOfficeManagerProps {
  branches: OfficeBranch[];
  onUpdateBranches: (updated: OfficeBranch[]) => void;
  className?: string;
}

export function AdminOfficeManager({
  branches,
  onUpdateBranches,
  className,
}: AdminOfficeManagerProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [editingBranchId, setEditingBranchId] = useState<string | null>(null);
  const [branchToDelete, setBranchToDelete] = useState<OfficeBranch | null>(
    null
  );

  const initialFormData: Omit<OfficeBranch, "id" | "createdAt" | "updatedAt"> =
    {
      name: "",
      address: "",
      city: "Salatiga",
      latitude: -7.3482,
      longitude: 110.5186,
      isActive: true,
    };

  const [formData, setFormData] = useState(initialFormData);

  const filteredBranches = useMemo(() => {
    return branches.filter((b) => {
      const q = searchQuery.toLowerCase().trim();
      return (
        q === "" ||
        b.name.toLowerCase().includes(q) ||
        b.city.toLowerCase().includes(q) ||
        b.address.toLowerCase().includes(q)
      );
    });
  }, [branches, searchQuery]);

  const handleOpenCreate = () => {
    setEditingBranchId(null);
    setFormData(initialFormData);
    setIsDialogOpen(true);
  };

  const handleOpenEdit = (branch: OfficeBranch) => {
    setEditingBranchId(branch.id);
    setFormData({
      name: branch.name,
      address: branch.address,
      city: branch.city,
      latitude: branch.latitude,
      longitude: branch.longitude,
      isActive: branch.isActive,
    });
    setIsDialogOpen(true);
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.name.trim() || !formData.address.trim()) {
      toast.add({
        title: "Validasi Gagal",
        description: "Nama dan alamat kantor wajib diisi.",
        type: "error",
      });
      return;
    }

    if (editingBranchId) {
      const updated = branches.map((b) => {
        if (b.id === editingBranchId) {
          return {
            ...b,
            name: formData.name.trim(),
            address: formData.address.trim(),
            city: formData.city.trim(),
            latitude: formData.latitude,
            longitude: formData.longitude,
            isActive: formData.isActive,
            updatedAt: new Date().toISOString(),
          };
        }
        return b;
      });
      onUpdateBranches(updated);
      toast.add({
        title: "Cabang Diperbarui",
        description: `Informasi "${formData.name}" berhasil disimpan.`,
        type: "success",
      });
    } else {
      const newBranch: OfficeBranch = {
        id: `branch-${Date.now()}`,
        name: formData.name.trim(),
        address: formData.address.trim(),
        city: formData.city.trim(),
        latitude: formData.latitude,
        longitude: formData.longitude,
        isActive: formData.isActive,
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString(),
      };
      onUpdateBranches([...branches, newBranch]);
      toast.add({
        title: "Cabang Ditambahkan",
        description: `Kantor "${formData.name}" telah ditambahkan.`,
        type: "success",
      });
    }

    setIsDialogOpen(false);
  };

  const confirmDelete = () => {
    if (!branchToDelete) return;
    const updated = branches.filter((b) => b.id !== branchToDelete.id);
    onUpdateBranches(updated);
    toast.add({
      title: "Cabang Dihapus",
      description: `Lokasi "${branchToDelete.name}" telah dihapus.`,
      type: "success",
    });
    setBranchToDelete(null);
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Search and Action Toolbar */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <InputGroup className="w-full sm:max-w-sm">
          <InputGroupAddon align="inline-start">
            <Search />
          </InputGroupAddon>
          <InputGroupInput
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            placeholder="Cari nama, kota, atau alamat..."
          />
          {searchQuery && (
            <InputGroupAddon align="inline-end">
              <InputGroupButton
                size="icon-xs"
                onClick={() => setSearchQuery("")}
              >
                <X />
                <span className="sr-only">Hapus pencarian</span>
              </InputGroupButton>
            </InputGroupAddon>
          )}
        </InputGroup>

        {/* Create Branch Button */}
        <Button onClick={handleOpenCreate}>
          <Plus />
          <span>Tambah Cabang</span>
        </Button>
      </div>

      {/* Branch Cards Grid */}
      {filteredBranches.length === 0 ? (
        <Card className="p-12 text-center text-xs text-muted-foreground">
          Tidak ada lokasi kantor yang cocok dengan pencarian.
        </Card>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredBranches.map((branch) => (
            <Card key={branch.id} className="justify-between">
              <CardHeader>
                <div className="flex items-center justify-between gap-2">
                  <Badge variant="outline">{branch.city}</Badge>
                  <Badge
                    variant={branch.isActive ? "default" : "secondary"}
                    className="text-[11px]"
                  >
                    {branch.isActive ? "Aktif" : "Nonaktif"}
                  </Badge>
                </div>
                <CardTitle className="pt-1">{branch.name}</CardTitle>
                <CardDescription className="flex items-start gap-1.5 pt-1">
                  <MapPin className="size-3.5 shrink-0 mt-0.5 text-foreground/70" />
                  <span className="line-clamp-2">{branch.address}</span>
                </CardDescription>
              </CardHeader>

              <CardContent className="flex flex-col gap-2 text-xs">
                <div className="flex flex-col gap-1.5 border-t pt-3 text-muted-foreground">
                  <div className="flex items-center justify-between">
                    <span>Kota:</span>
                    <span className="font-medium text-foreground">
                      {branch.city}
                    </span>
                  </div>

                  <div className="flex items-center justify-between">
                    <span>Koordinat:</span>
                    <span className="font-mono text-[11px] text-foreground">
                      {branch.latitude.toFixed(4)},{" "}
                      {branch.longitude.toFixed(4)}
                    </span>
                  </div>

                  <div className="flex items-center justify-between">
                    <span>Status:</span>
                    <span className="font-medium text-foreground">
                      {branch.isActive ? "Beroperasi" : "Tidak Aktif"}
                    </span>
                  </div>
                </div>
              </CardContent>

              <CardFooter className="justify-between">
                <Button
                  variant="outline"
                  size="sm"
                  render={
                    <a
                      href={`https://www.google.com/maps/search/?api=1&query=${branch.latitude},${branch.longitude}`}
                      target="_blank"
                      rel="noreferrer"
                    />
                  }
                >
                  <ExternalLink />
                  <span>Maps</span>
                </Button>

                <DropdownMenu>
                  <DropdownMenuTrigger
                    render={
                      <Button
                        variant="ghost"
                        size="icon"
                        className="size-8"
                      />
                    }
                  >
                    <MoreVertical />
                    <span className="sr-only">Menu Aksi</span>
                  </DropdownMenuTrigger>
                  <DropdownMenuContent align="end" className="w-40">
                    <DropdownMenuGroup>
                      <DropdownMenuLabel>Aksi Cabang</DropdownMenuLabel>
                      <DropdownMenuItem
                        onClick={() => handleOpenEdit(branch)}
                        className="cursor-pointer"
                      >
                        <Edit2 />
                        <span>Ubah Data</span>
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        variant="destructive"
                        onClick={() => setBranchToDelete(branch)}
                        className="cursor-pointer"
                      >
                        <Trash2 />
                        <span>Hapus Cabang</span>
                      </DropdownMenuItem>
                    </DropdownMenuGroup>
                  </DropdownMenuContent>
                </DropdownMenu>
              </CardFooter>
            </Card>
          ))}
        </div>
      )}

      {/* Create / Edit Dialog - Fully Vertical Layout */}
      <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
        <DialogContent className="sm:max-w-md">
          <form onSubmit={handleSubmit} className="flex flex-col gap-4">
            <DialogHeader>
              <DialogTitle>
                {editingBranchId ? "Ubah Lokasi Kantor" : "Tambah Cabang Baru"}
              </DialogTitle>
              <DialogDescription>
                Lengkapi rincian lokasi kantor atau site kerja untuk perhitungan
                jarak hunian.
              </DialogDescription>
            </DialogHeader>

            <FieldGroup className="flex flex-col gap-3">
              {/* 1. Nama Kantor */}
              <Field>
                <FieldLabel htmlFor="branch-name">
                  Nama Kantor / Site
                </FieldLabel>
                <Input
                  id="branch-name"
                  value={formData.name}
                  onChange={(e) =>
                    setFormData({ ...formData, name: e.target.value })
                  }
                  placeholder="Contoh: PT Formulatrix Indonesia - Plant Salatiga"
                  required
                />
              </Field>

              {/* 2. Kota */}
              <Field>
                <FieldLabel htmlFor="branch-city">Kota</FieldLabel>
                <Input
                  id="branch-city"
                  value={formData.city}
                  onChange={(e) =>
                    setFormData({ ...formData, city: e.target.value })
                  }
                  placeholder="Contoh: Salatiga"
                  required
                />
              </Field>

              {/* 3. Alamat Lengkap */}
              <Field>
                <FieldLabel htmlFor="branch-address">Alamat Lengkap</FieldLabel>
                <Textarea
                  id="branch-address"
                  value={formData.address}
                  onChange={(e) =>
                    setFormData({ ...formData, address: e.target.value })
                  }
                  placeholder="Jl. Soekarno Hatta No. 25, Noborejo, Argomulyo..."
                  rows={3}
                  required
                />
              </Field>

              {/* 4. Latitude */}
              <Field>
                <FieldLabel htmlFor="branch-lat">Latitude</FieldLabel>
                <Input
                  id="branch-lat"
                  type="number"
                  step="any"
                  value={formData.latitude}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      latitude: parseFloat(e.target.value) || 0,
                    })
                  }
                  placeholder="-7.3482"
                  required
                />
              </Field>

              {/* 5. Longitude */}
              <Field>
                <FieldLabel htmlFor="branch-long">Longitude</FieldLabel>
                <Input
                  id="branch-long"
                  type="number"
                  step="any"
                  value={formData.longitude}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      longitude: parseFloat(e.target.value) || 0,
                    })
                  }
                  placeholder="110.5186"
                  required
                />
              </Field>

              {/* 6. Status Aktif (is_active) */}
              <div className="flex items-center justify-between rounded-lg border p-3">
                <div className="flex flex-col gap-0.5">
                  <label
                    htmlFor="branch-status"
                    className="text-xs font-medium text-foreground cursor-pointer"
                  >
                    Status Kantor Aktif
                  </label>
                  <span className="text-[11px] text-muted-foreground">
                    Kantor aktif digunakan sebagai acuan jarak hunian kos.
                  </span>
                </div>
                <Switch
                  id="branch-status"
                  checked={formData.isActive}
                  onCheckedChange={(checked) =>
                    setFormData({ ...formData, isActive: checked })
                  }
                />
              </div>
            </FieldGroup>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setIsDialogOpen(false)}
              >
                Batal
              </Button>
              <Button type="submit">
                {editingBranchId ? "Simpan Perubahan" : "Tambah Cabang"}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Alert Dialog */}
      <AlertDialog
        open={!!branchToDelete}
        onOpenChange={(open) => !open && setBranchToDelete(null)}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Hapus Cabang Kantor?</AlertDialogTitle>
            <AlertDialogDescription>
              Apakah Anda yakin ingin menghapus kantor &quot;
              {branchToDelete?.name}&quot;? Tindakan ini tidak dapat
              dibatalkan.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Batal</AlertDialogCancel>
            <AlertDialogAction onClick={confirmDelete}>
              Hapus
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
