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
import { Checkbox } from "@/components/ui/checkbox";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/toast";
import {
  Building2,
  CheckCircle2,
  Compass,
  Edit,
  ExternalLink,
  MapPin,
  Navigation,
  Phone,
  Plus,
  Radio,
  Save,
  Search,
  Sparkles,
  Star,
  Trash2,
  Users,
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
  const [showForm, setShowForm] = useState(false);
  const [editingBranchId, setEditingBranchId] = useState<string | null>(null);

  // Form State
  const initialFormData: Omit<OfficeBranch, "id" | "updatedAt" | "updatedBy"> = {
    name: "",
    code: "",
    city: "Salatiga",
    address: "",
    latitude: -7.3482,
    longitude: 110.5186,
    radiusKm: 5,
    isPrimary: false,
    phoneNumber: "0298-",
    employeeCount: 50,
    status: "Active",
  };

  const [formData, setFormData] = useState(initialFormData);

  const primaryBranch = branches.find((b) => b.isPrimary);
  const totalEmployees = branches.reduce(
    (acc, b) => acc + (b.employeeCount || 0),
    0
  );

  const filteredBranches = useMemo(() => {
    return branches.filter((b) => {
      const q = searchQuery.toLowerCase().trim();
      return (
        q === "" ||
        b.name.toLowerCase().includes(q) ||
        b.code.toLowerCase().includes(q) ||
        b.city.toLowerCase().includes(q) ||
        b.address.toLowerCase().includes(q)
      );
    });
  }, [branches, searchQuery]);

  const handleOpenCreate = () => {
    setEditingBranchId(null);
    setFormData(initialFormData);
    setShowForm(true);
  };

  const handleOpenEdit = (branch: OfficeBranch) => {
    setEditingBranchId(branch.id);
    setFormData({
      name: branch.name,
      code: branch.code,
      city: branch.city,
      address: branch.address,
      latitude: branch.latitude,
      longitude: branch.longitude,
      radiusKm: branch.radiusKm,
      isPrimary: branch.isPrimary,
      phoneNumber: branch.phoneNumber || "",
      employeeCount: branch.employeeCount || 0,
      status: branch.status,
    });
    setShowForm(true);
  };

  const handleSetPrimary = (id: string) => {
    const updated = branches.map((b) => ({
      ...b,
      isPrimary: b.id === id,
    }));
    onUpdateBranches(updated);
    const target = branches.find((b) => b.id === id);
    toast.add({
      title: "Kantor Pusat Acuan Diubah",
      description: `"${target?.name}" sekarang menjadi titik pusat acuan jarak default (0 km).`,
      type: "success",
    });
  };

  const handleDelete = (id: string, name: string, isPrimary: boolean) => {
    if (isPrimary) {
      toast.add({
        title: "Tidak Dapat Dihapus",
        description:
          "Kantor acuan utama tidak dapat dihapus. Tetapkan kantor lain sebagai pusat terlebih dahulu.",
        type: "error",
      });
      return;
    }

    if (confirm(`Apakah Anda yakin ingin menghapus cabang "${name}"?`)) {
      const updated = branches.filter((b) => b.id !== id);
      onUpdateBranches(updated);
      toast.add({
        title: "Cabang Kantor Dihapus",
        description: `Kantor cabang "${name}" berhasil dihapus.`,
        type: "success",
      });
    }
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.name.trim() || !formData.address.trim()) return;

    if (editingBranchId) {
      // Update existing
      const updated = branches.map((b) => {
        if (b.id === editingBranchId) {
          return {
            ...b,
            ...formData,
            updatedAt: "Baru saja",
            updatedBy: "Admin",
          };
        }
        // If this branch is set to primary, unset others
        if (formData.isPrimary && b.id !== editingBranchId) {
          return { ...b, isPrimary: false };
        }
        return b;
      });
      onUpdateBranches(updated);
      toast.add({
        title: "Data Kantor Diperbarui",
        description: `Informasi cabang "${formData.name}" berhasil disimpan.`,
        type: "success",
      });
    } else {
      // Create new
      const newBranch: OfficeBranch = {
        id: `branch-${Date.now()}`,
        ...formData,
        updatedAt: "Baru saja",
        updatedBy: "Admin",
      };

      let updated = [...branches, newBranch];
      if (formData.isPrimary) {
        updated = updated.map((b) => ({
          ...b,
          isPrimary: b.id === newBranch.id,
        }));
      }
      onUpdateBranches(updated);
      toast.add({
        title: "Cabang Baru Ditambahkan",
        description: `Kantor cabang "${formData.name}" berhasil didaftarkan.`,
        type: "success",
      });
    }

    setShowForm(false);
  };

  return (
    <div className={`flex flex-col gap-6 ${className ?? ""}`}>
      {/* KPI Highlight Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-4 gap-4">
        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Total Kantor & Site
              </span>
              <div className="text-xl font-bold">{branches.length} Lokasi</div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Building2 className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Kantor Pusat (Acuan)
              </span>
              <div className="text-base font-bold text-primary truncate max-w-[140px]">
                {primaryBranch?.city || "Salatiga"}
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Star className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Total Karyawan
              </span>
              <div className="text-xl font-bold text-emerald-600">
                ~ {totalEmployees} Orang
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-emerald-500/10 text-emerald-600">
              <Users className="size-4" />
            </div>
          </CardContent>
        </Card>

        <Card className="p-4">
          <CardContent className="p-0 flex items-center justify-between">
            <div>
              <span className="text-[11px] text-muted-foreground uppercase font-semibold">
                Sistem Jarak
              </span>
              <div className="text-xl font-bold text-sky-600 flex items-center gap-1.5">
                <span className="size-2 rounded-full bg-emerald-500 animate-pulse" />
                <span>Haversine</span>
              </div>
            </div>
            <div className="flex size-8 items-center justify-center rounded-lg bg-sky-500/10 text-sky-600">
              <Radio className="size-4" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Header & Actions */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 border-b pb-4">
        <div>
          <h2 className="text-lg font-bold text-foreground">
            Daftar Kantor Cabang PT Formulatrix Indonesia
          </h2>
          <p className="text-xs text-muted-foreground">
            Kelola lokasi kantor, pabrik, lab R&D, dan tentukan titik acuan utama
            kalkulasi jarak hunian bagi karyawan.
          </p>
        </div>

        <Button onClick={handleOpenCreate} size="sm" className="gap-1.5">
          <Plus className="size-4" />
          <span>Tambah Cabang Baru</span>
        </Button>
      </div>

      {/* Search Bar */}
      <div className="relative">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
        <Input
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
          placeholder="Cari berdasarkan nama kantor, kode cabang, kota, atau alamat..."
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

      {/* Branch Cards Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {filteredBranches.map((branch) => (
          <Card
            key={branch.id}
            className={`flex flex-col justify-between overflow-hidden transition-all ${
              branch.isPrimary
                ? "border-primary/60 shadow-sm ring-1 ring-primary/20"
                : ""
            }`}
          >
            <div>
              <CardHeader className="p-4 pb-2">
                <div className="flex items-start justify-between gap-2">
                  <div className="flex flex-col gap-1">
                    <span className="font-mono text-[10px] text-muted-foreground uppercase font-bold tracking-wider">
                      {branch.code}
                    </span>
                    <h3 className="font-bold text-base text-foreground leading-tight">
                      {branch.name}
                    </h3>
                  </div>

                  {branch.isPrimary ? (
                    <Badge className="bg-primary text-primary-foreground text-[10px] gap-1 shrink-0">
                      <Star className="size-3 fill-current" /> Pusat (Acuan)
                    </Badge>
                  ) : (
                    <Badge variant="outline" className="text-[10px] shrink-0">
                      Cabang
                    </Badge>
                  )}
                </div>

                <p className="flex items-start gap-1 text-xs text-muted-foreground mt-2 line-clamp-2">
                  <MapPin className="size-3 text-muted-foreground shrink-0 mt-0.5" />
                  <span>{branch.address}</span>
                </p>
              </CardHeader>

              <CardContent className="p-4 pt-1 pb-3 space-y-2 text-xs">
                <div className="flex items-center justify-between border-t pt-2 text-muted-foreground">
                  <span>Kota / Wilayah:</span>
                  <span className="font-semibold text-foreground">
                    {branch.city}
                  </span>
                </div>

                <div className="flex items-center justify-between text-muted-foreground">
                  <span className="flex items-center gap-1">
                    <Compass className="size-3 text-primary" /> Koordinat:
                  </span>
                  <span className="font-mono text-[11px] text-foreground">
                    {branch.latitude.toFixed(4)}, {branch.longitude.toFixed(4)}
                  </span>
                </div>

                <div className="flex items-center justify-between text-muted-foreground">
                  <span>Radius Rekomendasi:</span>
                  <span className="font-semibold text-foreground">
                    {branch.radiusKm} km
                  </span>
                </div>

                {branch.phoneNumber && (
                  <div className="flex items-center justify-between text-muted-foreground">
                    <span className="flex items-center gap-1">
                      <Phone className="size-3" /> Telepon:
                    </span>
                    <span className="text-foreground">{branch.phoneNumber}</span>
                  </div>
                )}
              </CardContent>
            </div>

            <CardFooter className="p-4 pt-2 border-t bg-muted/10 flex items-center justify-between gap-2">
              <div className="flex items-center gap-1">
                <a
                  href={`https://www.google.com/maps/search/?api=1&query=${branch.latitude},${branch.longitude}`}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="inline-flex items-center gap-1 text-[11px] text-muted-foreground hover:text-foreground font-medium transition-colors"
                >
                  <ExternalLink className="size-3" />
                  <span>Peta</span>
                </a>
              </div>

              <div className="flex items-center gap-1.5">
                {!branch.isPrimary && (
                  <Button
                    size="sm"
                    variant="ghost"
                    onClick={() => handleSetPrimary(branch.id)}
                    className="h-7 text-xs text-primary hover:bg-primary/10 gap-1"
                    title="Jadikan sebagai titik pusat acuan jarak 0 km"
                  >
                    <Star className="size-3" />
                    <span>Jadikan Pusat</span>
                  </Button>
                )}

                <Button
                  size="icon"
                  variant="outline"
                  onClick={() => handleOpenEdit(branch)}
                  className="size-7"
                  title="Edit Data Cabang"
                >
                  <Edit className="size-3.5" />
                </Button>

                {!branch.isPrimary && (
                  <Button
                    size="icon"
                    variant="ghost"
                    onClick={() =>
                      handleDelete(branch.id, branch.name, branch.isPrimary)
                    }
                    className="size-7 text-muted-foreground hover:text-destructive"
                    title="Hapus Cabang"
                  >
                    <Trash2 className="size-3.5" />
                  </Button>
                )}
              </div>
            </CardFooter>
          </Card>
        ))}
      </div>

      {/* Slide-over / Modal Form for Create & Edit */}
      {showForm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-xs p-4 animate-in fade-in-50 duration-200">
          <Card className="w-full max-w-xl max-h-[90vh] overflow-y-auto shadow-2xl">
            <CardHeader className="border-b">
              <div className="flex items-center justify-between">
                <div>
                  <CardTitle className="text-lg font-bold">
                    {editingBranchId ? "Edit Cabang Kantor" : "Tambah Cabang Baru"}
                  </CardTitle>
                  <CardDescription className="text-xs">
                    PT Formulatrix Indonesia Site Directory
                  </CardDescription>
                </div>
                <Button
                  size="icon"
                  variant="ghost"
                  onClick={() => setShowForm(false)}
                  className="size-8"
                >
                  <X className="size-4" />
                </Button>
              </div>
            </CardHeader>

            <form onSubmit={handleSubmit}>
              <CardContent className="p-6 space-y-4">
                <div className="space-y-1.5">
                  <Label className="text-xs">Nama Kantor / Fasilitas</Label>
                  <Input
                    value={formData.name}
                    onChange={(e) =>
                      setFormData({ ...formData, name: e.target.value })
                    }
                    placeholder="Contoh: Formulatrix Manufacturing Plant Salatiga"
                    className="text-xs h-9"
                    required
                  />
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                  <div className="space-y-1.5">
                    <Label className="text-xs">Kode Cabang</Label>
                    <Input
                      value={formData.code}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          code: e.target.value.toUpperCase(),
                        })
                      }
                      placeholder="Contoh: FMLX-SLT-02"
                      className="text-xs h-9 font-mono uppercase"
                      required
                    />
                  </div>

                  <div className="space-y-1.5">
                    <Label className="text-xs">Kota</Label>
                    <Input
                      value={formData.city}
                      onChange={(e) =>
                        setFormData({ ...formData, city: e.target.value })
                      }
                      placeholder="Salatiga / Semarang"
                      className="text-xs h-9"
                      required
                    />
                  </div>
                </div>

                <div className="space-y-1.5">
                  <Label className="text-xs">Alamat Lengkap</Label>
                  <Input
                    value={formData.address}
                    onChange={(e) =>
                      setFormData({ ...formData, address: e.target.value })
                    }
                    placeholder="Jl. Soekarno Hatta No..."
                    className="text-xs h-9"
                    required
                  />
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                  <div className="space-y-1.5">
                    <Label className="text-xs flex items-center gap-1">
                      <Compass className="size-3 text-primary" /> Latitude
                    </Label>
                    <Input
                      type="number"
                      step="0.000001"
                      value={formData.latitude}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          latitude: parseFloat(e.target.value) || 0,
                        })
                      }
                      className="text-xs h-9 font-mono"
                      required
                    />
                  </div>

                  <div className="space-y-1.5">
                    <Label className="text-xs flex items-center gap-1">
                      <Compass className="size-3 text-primary" /> Longitude
                    </Label>
                    <Input
                      type="number"
                      step="0.000001"
                      value={formData.longitude}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          longitude: parseFloat(e.target.value) || 0,
                        })
                      }
                      className="text-xs h-9 font-mono"
                      required
                    />
                  </div>
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                  <div className="space-y-1.5">
                    <Label className="text-xs">Radius Maksimal Rekomendasi (km)</Label>
                    <Input
                      type="number"
                      min="1"
                      max="30"
                      value={formData.radiusKm}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          radiusKm: parseInt(e.target.value, 10) || 1,
                        })
                      }
                      className="text-xs h-9"
                      required
                    />
                  </div>

                  <div className="space-y-1.5">
                    <Label className="text-xs">Estimasi Karyawan</Label>
                    <Input
                      type="number"
                      min="0"
                      value={formData.employeeCount}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          employeeCount: parseInt(e.target.value, 10) || 0,
                        })
                      }
                      className="text-xs h-9"
                    />
                  </div>
                </div>

                <div className="rounded-xl border bg-primary/5 p-3 flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <Star className="size-4 text-primary shrink-0" />
                    <div className="flex flex-col">
                      <span className="text-xs font-bold text-foreground">
                        Jadikan Kantor Pusat Acuan Utama Jarak (0 km)
                      </span>
                      <span className="text-[11px] text-muted-foreground">
                        Jika dicentang, jarak semua kost di beranda akan dihitung
                        ke titik kantor ini.
                      </span>
                    </div>
                  </div>
                  <Checkbox
                    checked={formData.isPrimary}
                    onCheckedChange={(checked) =>
                      setFormData({ ...formData, isPrimary: !!checked })
                    }
                  />
                </div>
              </CardContent>

              <CardFooter className="border-t p-4 flex items-center justify-end gap-2 bg-muted/20">
                <Button
                  type="button"
                  variant="outline"
                  onClick={() => setShowForm(false)}
                  size="sm"
                >
                  Batal
                </Button>
                <Button type="submit" size="sm" className="gap-1.5">
                  <Save className="size-3.5" />
                  <span>Simpan Cabang</span>
                </Button>
              </CardFooter>
            </form>
          </Card>
        </div>
      )}
    </div>
  );
}

