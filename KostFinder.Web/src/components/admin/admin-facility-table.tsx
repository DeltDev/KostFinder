import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import {
  Bath,
  Bike,
  Car,
  Clock,
  Plus,
  ShieldAlert,
  Sparkles,
  Trash2,
  Utensils,
  Video,
  Wifi,
  Wind,
} from "lucide-react";
import { useState } from "react";
import type { AdminFacility } from "./types";

export interface AdminFacilityTableProps {
  facilities: AdminFacility[];
  onUpdateFacilities: (updated: AdminFacility[]) => void;
  className?: string;
}

export function AdminFacilityTable({
  facilities,
  onUpdateFacilities,
  className,
}: AdminFacilityTableProps) {
  const [newFacilityName, setNewFacilityName] = useState("");
  const [newCategory, setNewCategory] = useState<AdminFacility["category"]>("Room");

  const handleAddFacility = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newFacilityName.trim()) return;

    const newFacility: AdminFacility = {
      id: Date.now(),
      name: newFacilityName.trim(),
      category: newCategory,
      iconName: "Sparkles",
      kostCount: 0,
    };

    onUpdateFacilities([...facilities, newFacility]);
    setNewFacilityName("");
    toast.add({
      title: "Fasilitas Ditambahkan",
      description: `Fasilitas "${newFacility.name}" berhasil ditambahkan ke master data.`,
      type: "success",
    });
  };

  const handleDeleteFacility = (id: number, name: string) => {
    if (confirm(`Hapus fasilitas "${name}" dari master data?`)) {
      onUpdateFacilities(facilities.filter((f) => f.id !== id));
      toast.add({
        title: "Fasilitas Dihapus",
        description: `Fasilitas "${name}" telah dihapus.`,
        type: "success",
      });
    }
  };

  const getCategoryBadge = (cat: AdminFacility["category"]) => {
    switch (cat) {
      case "Room":
        return <Badge variant="outline" className="text-xs">Kamar (Pribadi)</Badge>;
      case "Shared":
        return <Badge variant="outline" className="text-xs border-sky-500/40 text-sky-700 bg-sky-500/10">Fasilitas Bersama</Badge>;
      case "Policy":
        return <Badge variant="outline" className="text-xs border-purple-500/40 text-purple-700 bg-purple-500/10">Aturan & Akses</Badge>;
      case "Environment":
      default:
        return <Badge variant="outline" className="text-xs border-emerald-500/40 text-emerald-700 bg-emerald-500/10">Keamanan & Sekitar</Badge>;
    }
  };

  const getIcon = (name: string) => {
    switch (name) {
      case "Bath": return <Bath className="size-3.5" />;
      case "Wind": return <Wind className="size-3.5" />;
      case "Wifi": return <Wifi className="size-3.5" />;
      case "Car": return <Car className="size-3.5" />;
      case "Bike": return <Bike className="size-3.5" />;
      case "Utensils": return <Utensils className="size-3.5" />;
      case "Clock": return <Clock className="size-3.5" />;
      case "ShieldAlert": return <ShieldAlert className="size-3.5" />;
      case "Video": return <Video className="size-3.5" />;
      default: return <Sparkles className="size-3.5" />;
    }
  };

  return (
    <div className={`grid grid-cols-1 lg:grid-cols-3 gap-6 ${className ?? ""}`}>
      {/* Table list */}
      <Card className="lg:col-span-2 overflow-hidden">
        <CardHeader className="border-b bg-card">
          <CardTitle className="text-lg font-bold">
            Master Data Fasilitas Kost
          </CardTitle>
          <CardDescription className="text-xs">
            Daftar fasilitas yang dapat dipilih oleh pemilik kost dan digunakan
            sebagai filter pencarian
          </CardDescription>
        </CardHeader>

        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-xs">
              <thead className="border-b bg-muted/50 text-[11px] font-semibold uppercase tracking-wider text-muted-foreground">
                <tr>
                  <th className="px-4 py-3">Nama Fasilitas</th>
                  <th className="px-4 py-3">Kategori</th>
                  <th className="px-4 py-3">Digunakan Pada</th>
                  <th className="px-4 py-3 text-right">Aksi</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border/60">
                {facilities.map((fac) => (
                  <tr key={fac.id} className="hover:bg-muted/30 transition-colors">
                    <td className="px-4 py-3">
                      <span className="font-semibold text-foreground flex items-center gap-2">
                        <span className="flex size-6 items-center justify-center rounded-md bg-muted text-foreground">
                          {getIcon(fac.iconName)}
                        </span>
                        {fac.name}
                      </span>
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap">
                      {getCategoryBadge(fac.category)}
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap text-muted-foreground">
                      {fac.kostCount} kost
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">
                      <Button
                        size="icon"
                        variant="ghost"
                        onClick={() => handleDeleteFacility(fac.id, fac.name)}
                        className="size-7 text-muted-foreground hover:text-destructive"
                      >
                        <Trash2 className="size-3.5" />
                      </Button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>

      {/* Add new facility card */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            Tambah Fasilitas Baru
          </CardTitle>
          <CardDescription className="text-xs">
            Menambahkan opsi fasilitas baru ke dalam sistem
          </CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleAddFacility} className="flex flex-col gap-4">
            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-medium text-foreground">
                Nama Fasilitas
              </label>
              <Input
                value={newFacilityName}
                onChange={(e) => setNewFacilityName(e.target.value)}
                placeholder="Contoh: Mesin Cuci Bersama"
                className="text-xs h-9 bg-background"
                required
              />
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-medium text-foreground">
                Kategori
              </label>
              <select
                value={newCategory}
                onChange={(e) =>
                  setNewCategory(e.target.value as AdminFacility["category"])
                }
                className="h-9 w-full rounded-md border border-input bg-background px-3 py-1 text-xs shadow-2xs focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring"
              >
                <option value="Room">Kamar (Room)</option>
                <option value="Shared">Fasilitas Bersama (Shared)</option>
                <option value="Policy">Kebijakan & Akses (Policy)</option>
                <option value="Environment">Keamanan & Sekitar (Environment)</option>
              </select>
            </div>

            <Button type="submit" size="sm" className="mt-2 w-full gap-1.5">
              <Plus className="size-4" />
              Simpan Fasilitas
            </Button>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}

