import {
  ManageKostCard,
  MOCK_MANAGED_KOSTS,
} from "@/components/manage";
import type { ManagedKost, ManageListingStatus } from "@/components/manage";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { createFileRoute, Link } from "@tanstack/react-router";
import {
  Building2,
  CheckCircle2,
  Clock,
  DoorOpen,
  Plus,
  Search,
  SlidersHorizontal,
  Sparkles,
  X,
} from "lucide-react";
import { useMemo, useState } from "react";

export const Route = createFileRoute("/_authenticated/_manage/manage/kosts/")({
  component: ManageKostsPage,
});

function ManageKostsPage() {
  const { user } = useAuth();
  const [kosts, setKosts] = useState<ManagedKost[]>(MOCK_MANAGED_KOSTS);
  const [searchQuery, setSearchQuery] = useState("");
  const [statusFilter, setStatusFilter] = useState<
    ManageListingStatus | "All"
  >("All");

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

  const filteredKosts = useMemo(() => {
    return kosts.filter((k) => {
      const matchSearch =
        searchQuery === "" ||
        k.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        k.address.toLowerCase().includes(searchQuery.toLowerCase());
      const matchStatus =
        statusFilter === "All" || k.status === statusFilter;
      return matchSearch && matchStatus;
    });
  }, [kosts, searchQuery, statusFilter]);

  const totalAvailable = kosts.reduce((acc, k) => acc + k.availableRooms, 0);

  return (
    <div className="container mx-auto flex flex-col gap-8 p-4 py-8 md:p-8">
      {/* Header Bar */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-6">
        <div>
          <div className="flex items-center gap-2">
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-foreground">
              Kelola Properti Kost
            </h1>
            <Badge variant="outline" className="text-xs">
              {user?.roles?.[0] || "Kost-Owner"}
            </Badge>
          </div>
          <p className="text-xs sm:text-sm text-muted-foreground mt-1">
            Kelola daftar kamar kost Anda, perbarui ketersediaan unit kosong secara
            instan, dan pastikan info selalu mutakhir.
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
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Properti Terdaftar</span>
            <div className="text-2xl font-bold">{kosts.length} Kost</div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            <Building2 className="size-5" />
          </div>
        </div>

        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Kamar Kosong Siap Huni</span>
            <div className="text-2xl font-bold text-emerald-600">
              {totalAvailable} Kamar
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-emerald-500/10 text-emerald-600">
            <DoorOpen className="size-5" />
          </div>
        </div>

        <div className="rounded-xl border bg-card p-4 flex items-center justify-between">
          <div>
            <span className="text-xs text-muted-foreground">Status Tayang</span>
            <div className="text-2xl font-bold text-primary">
              {kosts.filter((k) => k.status === "Published").length} Published
            </div>
          </div>
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            <CheckCircle2 className="size-5" />
          </div>
        </div>
      </div>

      {/* Filter and Search Bar */}
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3 rounded-xl border bg-card p-4">
        <div className="relative flex-1">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
          <Input
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            placeholder="Cari properti saya berdasarkan nama atau alamat..."
            className="pl-9 pr-8 text-xs h-9 bg-background"
          />
          {searchQuery && (
            <button
              onClick={() => setSearchQuery("")}
              className="absolute right-2.5 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
            >
              <X className="size-3.5" />
            </button>
          )}
        </div>

        <div className="flex items-center gap-1.5 rounded-lg border bg-muted/40 p-1 text-xs self-start sm:self-auto">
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
      </div>

      {/* Kost Cards Grid */}
      {filteredKosts.length === 0 ? (
        <div className="flex flex-col items-center justify-center rounded-2xl border border-dashed p-12 text-center bg-card">
          <Building2 className="size-8 text-muted-foreground mb-3" />
          <h3 className="text-base font-semibold text-foreground">
            Belum ada kost ditemukan
          </h3>
          <p className="text-xs text-muted-foreground max-w-sm mt-1">
            Mulai tambahkan listing kamar kost Anda agar dapat langsung dicari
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
            />
          ))}
        </div>
      )}
    </div>
  );
}

