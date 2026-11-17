import type { CreateFacilityDto, UpdateFacilityDto } from "@/api/types.gen";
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
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Bath,
  Bike,
  Car,
  Clock,
  Loader2,
  ShieldAlert,
  Sparkles,
  Utensils,
  Video,
  Wifi,
  Wind,
} from "lucide-react";
import { useEffect, useState } from "react";
import type { AdminFacility } from "./types";

export interface AdminFacilityDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  facility: AdminFacility | null;
  onCreate: (input: CreateFacilityDto) => Promise<void>;
  onUpdate: (id: number, input: UpdateFacilityDto) => Promise<void>;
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

export function AdminFacilityDialog({
  open,
  onOpenChange,
  facility,
  onCreate,
  onUpdate,
}: AdminFacilityDialogProps) {
  const [facilityName, setFacilityName] = useState("");
  const [category, setCategory] = useState<AdminFacility["category"]>("Room");
  const [icon, setIcon] = useState<string>("Sparkles");
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (open) {
      if (facility) {
        setFacilityName(facility.name);
        setCategory(facility.category);
        setIcon(facility.iconName);
      } else {
        setFacilityName("");
        setCategory("Room");
        setIcon("Sparkles");
      }
    }
  }, [open, facility]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!facilityName.trim() || isSaving) return;

    try {
      setIsSaving(true);
      if (facility) {
        await onUpdate(facility.id, {
          name: facilityName.trim(),
          iconName: icon,
          facilityCategory: category,
        });
      } else {
        await onCreate({
          name: facilityName.trim(),
          iconName: icon,
          facilityCategory: category,
        });
      }
      onOpenChange(false);
    } catch {
      // Failure is reported by the page-level mutation toast; keep the dialog open.
    } finally {
      setIsSaving(false);
    }
  };

  const isEditing = facility !== null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <form onSubmit={handleSubmit} className="flex flex-col gap-4">
          <DialogHeader>
            <DialogTitle>
              {isEditing ? "Ubah Fasilitas" : "Tambah Fasilitas Baru"}
            </DialogTitle>
            <DialogDescription>
              {isEditing
                ? "Perbarui informasi fasilitas master yang digunakan pada filter dan profil kost."
                : "Tambahkan opsi fasilitas master yang dapat dipilih oleh pemilik kost dan menjadi opsi filter pencarian."}
            </DialogDescription>
          </DialogHeader>

          <FieldGroup>
            <Field>
              <FieldLabel htmlFor="facility-name">Nama Fasilitas</FieldLabel>
              <Input
                id="facility-name"
                value={facilityName}
                onChange={(e) => setFacilityName(e.target.value)}
                placeholder="Contoh: Mesin Cuci Bersama, Water Heater, dll."
                required
              />
            </Field>

            <Field>
              <FieldLabel htmlFor="facility-category">
                Kategori Fasilitas
              </FieldLabel>
              <Select
                items={FACILITY_CATEGORY_LABELS}
                value={category}
                onValueChange={(val) => {
                  if (val) {
                    setCategory(val as AdminFacility["category"]);
                  }
                }}
              >
                <SelectTrigger id="facility-category" className="w-full">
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
                    <SelectItem value="Environment">
                      Keamanan & Sekitar (Environment) - CCTV, portal
                    </SelectItem>
                    <SelectItem value="Policy">
                      Kebijakan & Akses (Policy) - Jam malam, akses 24 jam
                    </SelectItem>
                  </SelectGroup>
                </SelectContent>
              </Select>
            </Field>

            <Field>
              <FieldLabel>Pilih Ikon Representatif</FieldLabel>
              <div className="grid grid-cols-5 gap-2">
                {AVAILABLE_ICONS.map(({ name, label, icon: IconComponent }) => {
                  const isSelected = icon === name;
                  return (
                    <button
                      key={name}
                      type="button"
                      onClick={() => setIcon(name)}
                      title={label}
                      className={`flex flex-col items-center justify-center gap-1 p-2 rounded-lg border text-xs transition-colors ${
                        isSelected
                          ? "border-primary bg-primary text-primary-foreground font-medium"
                          : "border-border hover:bg-muted text-muted-foreground hover:text-foreground"
                      }`}
                    >
                      <IconComponent className="size-4" />
                      <span className="text-[10px] truncate max-w-full">
                        {label}
                      </span>
                    </button>
                  );
                })}
              </div>
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
            >
              Batal
            </Button>
            <Button type="submit" disabled={isSaving}>
              {isSaving && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              {isEditing ? "Simpan Perubahan" : "Simpan Fasilitas"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
