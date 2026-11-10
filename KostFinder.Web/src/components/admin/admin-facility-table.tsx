import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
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
  DialogTrigger,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { toast } from "@/components/ui/toast";
import {
  Bath,
  Bike,
  Car,
  Clock,
  Plus,
  Search,
  ShieldAlert,
  Sparkles,
  Trash2,
  Utensils,
  Video,
  Wifi,
  Wind,
} from "lucide-react";
import { useMemo, useState } from "react";
import type { AdminFacility } from "./types";

export interface AdminFacilityTableProps {
  facilities: AdminFacility[];
  onUpdateFacilities: (updated: AdminFacility[]) => void;
  className?: string;
}

const AVAILABLE_ICONS = [
  { name: "Sparkles", label: "Fitur", icon: Sparkles },
  { name: "Bath", label: "K. Mandi", icon: Bath },
  { name: "Wind", label: "AC / Kipas", icon: Wind },
  { name: "Wifi", label: "WiFi", icon: Wifi },
  { name: "Car", label: "Mobil", icon: Car },
  { name: "Bike", label: "Motor", icon: Bike },
  { name: "Utensils", label: "Dapur", icon: Utensils },
  { name: "Clock", label: "24 Jam", icon: Clock },
  { name: "ShieldAlert", label: "Keamanan", icon: ShieldAlert },
  { name: "Video", label: "CCTV", icon: Video },
];

const FACILITY_CATEGORY_LABELS: Record<AdminFacility["category"], string> = {
  Room: "Kamar (Room) - Pribadi dalam kamar",
  Shared: "Fasilitas Bersama (Shared) - Digunakan bersama",
  Policy: "Kebijakan & Akses (Policy) - Jam malam, akses 24 jam",
  Environment: "Keamanan & Sekitar (Environment) - CCTV, portal",
};

const CATEGORY_FILTER_LABELS: Record<string, string> = {
  all: "Semua Kategori",
  Room: "Kamar Pribadi",
  Shared: "Fasilitas Bersama",
  Policy: "Aturan & Akses",
  Environment: "Keamanan & Sekitar",
};

export function AdminFacilityTable({
  facilities,
  onUpdateFacilities,
  className,
}: AdminFacilityTableProps) {
  const [isOpen, setIsOpen] = useState(false);
  const [newFacilityName, setNewFacilityName] = useState("");
  const [newCategory, setNewCategory] =
    useState<AdminFacility["category"]>("Room");
  const [newIcon, setNewIcon] = useState<string>("Sparkles");

  // Filtering states
  const [searchQuery, setSearchQuery] = useState("");
  const [categoryFilter, setCategoryFilter] = useState<string>("all");

  const filteredFacilities = useMemo(() => {
    return facilities.filter((f) => {
      const matchesSearch = f.name
        .toLowerCase()
        .includes(searchQuery.toLowerCase().trim());
      const matchesCategory =
        categoryFilter === "all" || f.category === categoryFilter;
      return matchesSearch && matchesCategory;
    });
  }, [facilities, searchQuery, categoryFilter]);

  const handleAddFacility = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newFacilityName.trim()) return;

    const newFacility: AdminFacility = {
      id: Date.now(),
      name: newFacilityName.trim(),
      category: newCategory,
      iconName: newIcon,
      kostCount: 0,
    };

    onUpdateFacilities([...facilities, newFacility]);
    setNewFacilityName("");
    setNewCategory("Room");
    setNewIcon("Sparkles");
    setIsOpen(false);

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
        return (
          <Badge variant="outline" className="text-xs">
            Kamar (Pribadi)
          </Badge>
        );
      case "Shared":
        return (
          <Badge
            variant="outline"
            className="text-xs border-sky-500/40 text-sky-700 bg-sky-500/10 dark:text-sky-400"
          >
            Fasilitas Bersama
          </Badge>
        );
      case "Policy":
        return (
          <Badge
            variant="outline"
            className="text-xs border-purple-500/40 text-purple-700 bg-purple-500/10 dark:text-purple-400"
          >
            Aturan & Akses
          </Badge>
        );
      case "Environment":
      default:
        return (
          <Badge
            variant="outline"
            className="text-xs border-emerald-500/40 text-emerald-700 bg-emerald-500/10 dark:text-emerald-400"
          >
            Keamanan & Sekitar
          </Badge>
        );
    }
  };

  const getIcon = (name: string) => {
    switch (name) {
      case "Bath":
        return <Bath className="size-3.5" />;
      case "Wind":
        return <Wind className="size-3.5" />;
      case "Wifi":
        return <Wifi className="size-3.5" />;
      case "Car":
        return <Car className="size-3.5" />;
      case "Bike":
        return <Bike className="size-3.5" />;
      case "Utensils":
        return <Utensils className="size-3.5" />;
      case "Clock":
        return <Clock className="size-3.5" />;
      case "ShieldAlert":
        return <ShieldAlert className="size-3.5" />;
      case "Video":
        return <Video className="size-3.5" />;
      default:
        return <Sparkles className="size-3.5" />;
    }
  };

  return (
    <div className={`flex flex-col gap-4 ${className ?? ""}`}>
      {/* Table Card (Full Width) */}
      <Card className="w-full overflow-hidden">
        <CardHeader className="border-b bg-card flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <div>
            <CardTitle className="text-lg font-bold">
              Master Data Fasilitas Kost
            </CardTitle>
            <CardDescription className="text-xs">
              Daftar fasilitas yang dapat dipilih oleh pemilik kost dan digunakan
              sebagai filter pencarian publik ({facilities.length} fasilitas)
            </CardDescription>
          </div>

          {/* Dialog Trigger to Create Facility */}
          <Dialog open={isOpen} onOpenChange={setIsOpen}>
            <DialogTrigger
              render={
                <Button size="sm" className="gap-1.5 self-start sm:self-auto" />
              }
            >
              <Plus className="size-4" />
              <span>Tambah Fasilitas</span>
            </DialogTrigger>

            <DialogContent className="sm:max-w-md">
              <DialogHeader>
                <DialogTitle>Tambah Fasilitas Baru</DialogTitle>
                <DialogDescription>
                  Tambahkan opsi fasilitas master yang dapat dipilih oleh pemilik
                  kost dan menjadi opsi filter pencarian.
                </DialogDescription>
              </DialogHeader>

              <form onSubmit={handleAddFacility} className="flex flex-col gap-4 py-2">
                <div className="flex flex-col gap-1.5">
                  <label
                    htmlFor="facility-name"
                    className="text-xs font-semibold text-foreground"
                  >
                    Nama Fasilitas <span className="text-destructive">*</span>
                  </label>
                  <Input
                    id="facility-name"
                    value={newFacilityName}
                    onChange={(e) => setNewFacilityName(e.target.value)}
                    placeholder="Contoh: Mesin Cuci Bersama, Water Heater, dll."
                    className="text-xs h-9 bg-background"
                    autoFocus
                    required
                  />
                </div>

                <div className="flex flex-col gap-1.5">
                  <label
                    className="text-xs font-semibold text-foreground"
                  >
                    Kategori Fasilitas <span className="text-destructive">*</span>
                  </label>
                  <Select
                    items={FACILITY_CATEGORY_LABELS}
                    value={newCategory}
                    onValueChange={(val) => {
                      if (val) {
                        setNewCategory(val as AdminFacility["category"]);
                      }
                    }}
                  >
                    <SelectTrigger className="w-full text-xs h-9 justify-between">
                      <SelectValue placeholder="Pilih kategori...">
                        {(value: string | null) =>
                          value
                            ? FACILITY_CATEGORY_LABELS[
                                value as AdminFacility["category"]
                              ]
                            : "Pilih kategori..."
                        }
                      </SelectValue>
                    </SelectTrigger>
                    <SelectContent>
                      <SelectGroup>
                        <SelectItem value="Room">
                          Kamar (Room) - Pribadi dalam kamar
                        </SelectItem>
                        <SelectItem value="Shared">
                          Fasilitas Bersama (Shared) - Digunakan bersama
                        </SelectItem>
                        <SelectItem value="Policy">
                          Kebijakan & Akses (Policy) - Jam malam, akses 24 jam
                        </SelectItem>
                        <SelectItem value="Environment">
                          Keamanan & Sekitar (Environment) - CCTV, portal
                        </SelectItem>
                      </SelectGroup>
                    </SelectContent>
                  </Select>
                </div>

                <div className="flex flex-col gap-1.5">
                  <label className="text-xs font-semibold text-foreground">
                    Pilih Ikon Representatif
                  </label>
                  <div className="grid grid-cols-5 gap-2">
                    {AVAILABLE_ICONS.map(
                      ({ name, label, icon: IconComponent }) => {
                        const isSelected = newIcon === name;
                        return (
                          <button
                            key={name}
                            type="button"
                            onClick={() => setNewIcon(name)}
                            title={label}
                            className={`flex flex-col items-center justify-center gap-1 p-2 rounded-lg border text-xs transition-all ${
                              isSelected
                                ? "border-primary bg-primary/10 text-primary font-semibold ring-1 ring-primary"
                                : "border-border/60 hover:bg-muted text-muted-foreground hover:text-foreground"
                            }`}
                          >
                            <IconComponent className="size-4" />
                            <span className="text-[10px] truncate max-w-full">
                              {label}
                            </span>
                          </button>
                        );
                      }
                    )}
                  </div>
                </div>

                <DialogFooter className="mt-4 pt-2">
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    onClick={() => setIsOpen(false)}
                  >
                    Batal
                  </Button>
                  <Button type="submit" size="sm" className="gap-1.5">
                    <Plus className="size-4" />
                    Simpan Fasilitas
                  </Button>
                </DialogFooter>
              </form>
            </DialogContent>
          </Dialog>
        </CardHeader>

        {/* Search & Filter Toolbar */}
        <div className="flex flex-col sm:flex-row items-center justify-between gap-3 border-b bg-muted/20 px-4 py-3">
          <div className="relative w-full sm:w-72">
            <Search className="absolute left-2.5 top-2.5 size-3.5 text-muted-foreground" />
            <Input
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Cari nama fasilitas..."
              className="pl-8 h-8 text-xs bg-background"
            />
          </div>

          <div className="flex items-center gap-2 w-full sm:w-auto">
            <span className="text-xs text-muted-foreground shrink-0 hidden sm:inline">
              Kategori:
            </span>
            <Select
              items={CATEGORY_FILTER_LABELS}
              value={categoryFilter}
              onValueChange={(val) => {
                if (val) setCategoryFilter(val);
              }}
            >
              <SelectTrigger className="w-full sm:w-48 text-xs h-8 justify-between">
                <SelectValue placeholder="Semua Kategori">
                  {(value: string | null) =>
                    value
                      ? CATEGORY_FILTER_LABELS[value] ?? value
                      : "Semua Kategori"
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectGroup>
                  <SelectItem value="all">Semua Kategori</SelectItem>
                  <SelectItem value="Room">Kamar Pribadi</SelectItem>
                  <SelectItem value="Shared">Fasilitas Bersama</SelectItem>
                  <SelectItem value="Policy">Aturan & Akses</SelectItem>
                  <SelectItem value="Environment">Keamanan & Sekitar</SelectItem>
                </SelectGroup>
              </SelectContent>
            </Select>
          </div>
        </div>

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
                {filteredFacilities.length === 0 ? (
                  <tr>
                    <td
                      colSpan={4}
                      className="px-4 py-8 text-center text-xs text-muted-foreground"
                    >
                      Tidak ada fasilitas yang cocok dengan pencarian / filter.
                    </td>
                  </tr>
                ) : (
                  filteredFacilities.map((fac) => (
                    <tr
                      key={fac.id}
                      className="hover:bg-muted/30 transition-colors"
                    >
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
                        {fac.kostCount} properti kost
                      </td>
                      <td className="px-4 py-3 text-right whitespace-nowrap">
                        <Button
                          size="icon"
                          variant="ghost"
                          onClick={() => handleDeleteFacility(fac.id, fac.name)}
                          className="size-7 text-muted-foreground hover:text-destructive"
                          title="Hapus Fasilitas"
                        >
                          <Trash2 className="size-3.5" />
                        </Button>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
