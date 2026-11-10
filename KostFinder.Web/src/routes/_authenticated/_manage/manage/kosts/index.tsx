import {
  ManageKostCard,
  MOCK_MANAGED_KOSTS,
} from "@/components/manage";
import type { ManagedKost, ManageListingStatus } from "@/components/manage";
import { MOCK_ADMIN_USERS } from "@/components/admin/mock-admin-data";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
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
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Field, FieldGroup, FieldLabel } from "@/components/ui/field";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/input-group";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { createFileRoute, Link } from "@tanstack/react-router";
import {
  Building2,
  CheckCircle2,
  ChevronDown,
  DoorOpen,
  Filter,
  Plus,
  Search,
  UserCheck,
  Users,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute("/_authenticated/_manage/manage/kosts/")({
  component: ManageKostsPage,
});

function ManageKostsPage() {
  const { user } = useAuth();
  const roles = user?.roles?.map((r) => r.toLowerCase()) ?? [];
  const isAdmin = roles.includes("admin") || roles.length === 0;
  const isHr = roles.includes("humanresources") || roles.includes("hr");
  const canAssignOwner = isAdmin || isHr;

  const [kosts, setKosts] = useState<ManagedKost[]>(MOCK_MANAGED_KOSTS);
  const [searchQuery, setSearchQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState<
    ManageListingStatus | "All"
  >("All");
  const [assignmentFilter, setAssignmentFilter] = useState<
    "All" | "Assigned" | "Unassigned"
  >("All");

  // Owner delegation dialog state
  const [assignDialogState, setAssignDialogState] = useState<{
    isOpen: boolean;
    kost: ManagedKost | null;
    selectedOwnerId: string;
  }>({
    isOpen: false,
    kost: null,
    selectedOwnerId: "",
  });

  const availableOwners = useMemo(() => {
    return MOCK_ADMIN_USERS.filter((u) => u.role === "KostOwner");
  }, []);

  const handleUpdateRooms = (id: string, delta: number) => {
    setKosts((prev) =>
      prev.map((k) => {
        if (k.id === id) {
          const nextAvailable = Math.max(
            0,
            Math.min(k.totalRooms, k.availableRooms + delta)
          );
          toast.add({
            title: "Ketersediaan Diperbarui",
            description: `${k.name}: sekarang ${nextAvailable} dari ${k.totalRooms} kamar tersedia.`,
            type: "success",
          });
          return { ...k, availableRooms: nextAvailable };
        }
        return k;
      })
    );
  };

  const handleToggleStatus = (id: string) => {
    setKosts((prev) =>
      prev.map((k) => {
        if (k.id === id) {
          const nextStatus: ManageListingStatus =
            k.status === "Published" ? "Draft" : "Published";
          toast.add({
            title: "Status Listing Diubah",
            description: `${k.name} sekarang berstatus ${nextStatus}.`,
            type: "success",
          });
          return { ...k, status: nextStatus };
        }
        return k;
      })
    );
  };

  const handleOpenAssign = (kost: ManagedKost) => {
    setAssignDialogState({
      isOpen: true,
      kost,
      selectedOwnerId: kost.ownerId ?? "",
    });
  };

  const handleSaveAssign = () => {
    if (!assignDialogState.kost) return;
    const targetOwner = availableOwners.find(
      (o) => o.id === assignDialogState.selectedOwnerId
    );

    setKosts((prev) =>
      prev.map((k) => {
        if (k.id === assignDialogState.kost?.id) {
          return {
            ...k,
            ownerId: targetOwner?.id,
            ownerName: targetOwner ? targetOwner.fullName : "Belum Ditautkan",
          };
        }
        return k;
      })
    );

    toast.add({
      title: "Kepemilikan Ditautkan",
      description: targetOwner
        ? `${assignDialogState.kost.name} berhasil ditautkan ke ${targetOwner.fullName}.`
        : `Tautan kepemilikan ${assignDialogState.kost.name} dicabut.`,
      type: "success",
    });

    setAssignDialogState({
      isOpen: false,
      kost: null,
      selectedOwnerId: "",
    });
  };

  const filteredKosts = useMemo(() => {
    return kosts.filter((k) => {
      // Role scoping: If plain KostOwner, only show owned kosts
      if (!isAdmin && !isHr) {
        if (k.ownerName !== user?.fullName && k.ownerId !== user?.id) {
          return false;
        }
      }

      const matchSearch =
        searchQuery === "" ||
        k.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        k.address.toLowerCase().includes(searchQuery.toLowerCase()) ||
        (k.ownerName && k.ownerName.toLowerCase().includes(searchQuery.toLowerCase()));

      const matchStatus =
        statusFilter === "All" || k.status === statusFilter;

      const matchAssignment =
        assignmentFilter === "All" ||
        (assignmentFilter === "Assigned" && Boolean(k.ownerId)) ||
        (assignmentFilter === "Unassigned" && !k.ownerId);

      return matchSearch && matchStatus && matchAssignment;
    });
  }, [kosts, searchQuery, statusFilter, assignmentFilter, isAdmin, isHr, user]);

  const totalAvailable = filteredKosts.reduce((acc, k) => acc + k.availableRooms, 0);
  const unassignedCount = kosts.filter((k) => !k.ownerId).length;

  return (
    <div className="container mx-auto flex flex-col gap-8 p-4 py-8 md:p-8">
      {/* Header Bar */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-6">
        <div>
          <div className="flex items-center gap-2">
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
              {isAdmin || isHr ? "Kelola & Delegasi Kost" : "Kelola Properti Kost"}
            </h1>
            <Badge variant="outline" className="text-xs">
              {user?.roles?.[0] || (isAdmin ? "Administrator" : "Kost-Owner")}
            </Badge>
          </div>
          <p className="text-xs sm:text-sm text-muted-foreground mt-1">
            {isAdmin || isHr
              ? "Kelola semua properti kost, tambah listing baru atas nama mitra, dan assign delegasi ke akun Kost Owner."
              : "Kelola daftar kamar kost Anda, perbarui ketersediaan unit kosong secara instan, dan pastikan info selalu mutakhir."}
          </p>
        </div>

        <Button
          render={<Link to="/manage/kosts/create" />}
          className="gap-2 shadow-xs"
        >
          <Plus className="size-4" />
          <span>Tambah Kost Baru</span>
        </Button>
      </div>

      {/* KPI Highlights */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Properti Terdaftar</span>
            <div className="text-2xl font-bold">{filteredKosts.length} Kost</div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            <Building2 className="size-5" />
          </div>
        </div>

        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Kamar Kosong Siap Huni</span>
            <div className="text-2xl font-bold text-foreground">
              {totalAvailable} Kamar
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-muted text-muted-foreground">
            <DoorOpen className="size-5" />
          </div>
        </div>

        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Status Tayang</span>
            <div className="text-2xl font-bold text-foreground">
              {filteredKosts.filter((k) => k.status === "Published").length} Published
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-muted text-muted-foreground">
            <CheckCircle2 className="size-5" />
          </div>
        </div>

        {(isAdmin || isHr) && (
          <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
            <div>
              <span className="text-xs text-muted-foreground">Belum Di-assign</span>
              <div className="text-2xl font-bold text-foreground">
                {unassignedCount} Kost
              </div>
            </div>
            <div className="flex size-9 items-center justify-center rounded-xl bg-muted text-muted-foreground">
              <Users className="size-5" />
            </div>
          </div>
        )}
      </div>

      {/* Filter and Search Bar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3 rounded-xl border bg-card p-4">
        <div className="flex-1 max-w-md">
          <InputGroup>
            <InputGroupAddon>
              <Search className="size-4 text-muted-foreground" />
            </InputGroupAddon>
            <InputGroupInput
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari properti berdasarkan nama, alamat, atau owner..."
            />
            {searchQuery && (
              <InputGroupAddon align="inline-end">
                <button
                  type="button"
                  onClick={() => setSearchQuery("")}
                  className="text-muted-foreground hover:text-foreground"
                >
                  <X className="size-3.5" />
                </button>
              </InputGroupAddon>
            )}
          </InputGroup>
        </div>

        <div className="flex items-center gap-2">
          {/* Status Filter */}
          <div className="flex items-center gap-1 rounded-lg border bg-muted/40 p-1 text-xs">
            {(
              [
                { label: "Semua", value: "All" },
                { label: "Published", value: "Published" },
                { label: "Draft", value: "Draft" },
              ] as const
            ).map((s) => (
              <button
                key={s.value}
                type="button"
                onClick={() => setStatusFilter(s.value)}
                className={`rounded-md px-3 py-1 font-medium transition-all ${
                  statusFilter === s.value
                    ? "bg-background text-foreground shadow-2xs font-semibold"
                    : "text-muted-foreground hover:text-foreground"
                }`}
              >
                {s.label}
              </button>
            ))}
          </div>

          {/* Assignment Filter for Admin/HR */}
          {canAssignOwner && (
            <DropdownMenu>
              <DropdownMenuTrigger asChild>
                <Button variant="outline" size="sm" className="h-8 gap-1.5 text-xs">
                  <Filter className="size-3.5 text-muted-foreground" />
                  <span>
                    Owner: {assignmentFilter === "All" ? "Semua" : assignmentFilter === "Assigned" ? "Terhubung" : "Belum Di-assign"}
                  </span>
                  <ChevronDown className="size-3 text-muted-foreground" />
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end" className="w-48">
                <DropdownMenuLabel className="text-xs">Filter Delegasi Owner</DropdownMenuLabel>
                <DropdownMenuSeparator />
                <DropdownMenuRadioGroup
                  value={assignmentFilter}
                  onValueChange={(v) =>
                    setAssignmentFilter(v as "All" | "Assigned" | "Unassigned")
                  }
                >
                  <DropdownMenuRadioItem value="All">Semua Kost</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Assigned">Sudah Ditautkan</DropdownMenuRadioItem>
                  <DropdownMenuRadioItem value="Unassigned">Belum Di-assign</DropdownMenuRadioItem>
                </DropdownMenuRadioGroup>
              </DropdownMenuContent>
            </DropdownMenu>
          )}
        </div>
      </div>

      {/* Kost Cards Grid */}
      {filteredKosts.length === 0 ? (
        <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
          <Building2 className="size-8 text-muted-foreground mb-3" />
          <h3 className="text-base font-semibold text-foreground">
            Belum ada kost ditemukan
          </h3>
          <p className="text-xs text-muted-foreground max-w-sm mt-1">
            Mulai tambahkan listing kamar kost agar dapat langsung dicari
            oleh keluarga besar Formulatrix.
          </p>
          <Button
            render={<Link to="/manage/kosts/create" />}
            size="sm"
            className="mt-4 gap-1.5"
          >
            <Plus className="size-4" />
            Tambah Kost Sekarang
          </Button>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {filteredKosts.map((kost) => (
            <ManageKostCard
              key={kost.id}
              kost={kost}
              onUpdateRooms={handleUpdateRooms}
              onToggleStatus={handleToggleStatus}
              canAssignOwner={canAssignOwner}
              onAssignOwner={handleOpenAssign}
            />
          ))}
        </div>
      )}

      {/* Assign Owner Dialog */}
      <Dialog
        open={assignDialogState.isOpen}
        onOpenChange={(open) =>
          setAssignDialogState((prev) => ({ ...prev, isOpen: open }))
        }
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Tautkan Pemilik Kost (Delegasi)</DialogTitle>
            <DialogDescription>
              Tautkan properti <strong>{assignDialogState.kost?.name}</strong> ke
              akun Kost Owner terdaftar agar pemilik dapat mengelola kamar secara
              mandiri.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="py-2">
            <Field>
              <FieldLabel>Pilih Kost Owner</FieldLabel>
              <Select
                value={assignDialogState.selectedOwnerId}
                onValueChange={(val) =>
                  setAssignDialogState((prev) => ({
                    ...prev,
                    selectedOwnerId: val,
                  }))
                }
              >
                <SelectTrigger>
                  <SelectValue placeholder="Pilih akun Kost Owner..." />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="unassigned">-- Belum Ada Pemilik (Unassigned) --</SelectItem>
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
            <Button
              variant="outline"
              onClick={() =>
                setAssignDialogState({
                  isOpen: false,
                  kost: null,
                  selectedOwnerId: "",
                })
              }
            >
              Batal
            </Button>
            <Button onClick={handleSaveAssign}>Simpan Delegasi</Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
