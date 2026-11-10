import { AVAILABLE_FACILITIES, OFFICE_COORDINATES } from "@/components/kosts";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { useAuth } from "@/hooks";
import { Link, useNavigate } from "@tanstack/react-router";
import {
  ArrowLeft,
  Building2,
  Check,
  Compass,
  MapPin,
  Phone,
  Save,
  Sparkles,
  Upload,
} from "lucide-react";
import { useState } from "react";
import type { KostFormData } from "./types";

export interface KostFormProps {
  initialData?: Partial<KostFormData>;
  isEditing?: boolean;
  onSubmit: (data: KostFormData) => void;
  className?: string;
}

export function KostForm({
  initialData,
  isEditing = false,
  onSubmit,
  className,
}: KostFormProps) {
  const navigate = useNavigate();
  const { user } = useAuth();

  // Check if current user is HR or Admin to show Official Partner checkbox
  const isHrOrAdmin =
    user?.roles?.some((r) =>
      ["admin", "humanresources", "hr"].includes(r.toLowerCase())
    ) ?? false;

  const [formData, setFormData] = useState<KostFormData>({
    name: initialData?.name ?? "",
    type: initialData?.type ?? "Mixed",
    address: initialData?.address ?? "",
    area: initialData?.area ?? "Argomulyo",
    description: initialData?.description ?? "",
    latitude: initialData?.latitude ?? -7.3475,
    longitude: initialData?.longitude ?? 110.5192,
    basePriceMonthly: initialData?.basePriceMonthly ?? 1000000,
    electricityIncluded: initialData?.electricityIncluded ?? false,
    waterIncluded: initialData?.waterIncluded ?? true,
    totalRooms: initialData?.totalRooms ?? 10,
    availableRooms: initialData?.availableRooms ?? 2,
    contactWhatsApp: initialData?.contactWhatsApp ?? "081234567890",
    facilities: initialData?.facilities ?? [
      "Kamar Mandi Dalam",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
    ],
    primaryImage:
      initialData?.primaryImage ??
      "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?auto=format&fit=crop&w=800&q=80",
    isOfficialPartner: initialData?.isOfficialPartner ?? false,
    status: initialData?.status ?? "Published",
  });

  const handleFacilityToggle = (facility: string) => {
    const exists = formData.facilities.includes(facility);
    const updated = exists
      ? formData.facilities.filter((f) => f !== facility)
      : [...formData.facilities, facility];
    setFormData({ ...formData, facilities: updated });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(formData);
  };

  return (
    <form
      onSubmit={handleSubmit}
      className={`flex flex-col gap-6 max-w-4xl mx-auto ${className ?? ""}`}
    >
      <div className="flex items-center justify-between border-b pb-4">
        <div className="flex items-center gap-3">
          <Button
            type="button"
            variant="ghost"
            size="icon"
            onClick={() => navigate({ to: "/manage/kosts" })}
          >
            <ArrowLeft className="size-4" />
          </Button>
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-foreground">
              {isEditing ? "Edit Data Kost" : "Daftarkan Kost Baru"}
            </h1>
            <p className="text-xs text-muted-foreground">
              {isEditing
                ? "Perbarui rincian tarif, ketersediaan kamar, fasilitas, dan kontak pemilik"
                : "Informasi kost akan langsung dapat ditemukan oleh calon karyawan Formulatrix"}
            </p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={() => navigate({ to: "/manage/kosts" })}
          >
            Batal
          </Button>
          <Button type="submit" size="sm" className="gap-1.5">
            <Save className="size-3.5" />
            {isEditing ? "Simpan Perubahan" : "Terbitkan Kost"}
          </Button>
        </div>
      </div>

      {/* Section 1: Informasi Properti */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            1. Informasi Dasar Kost
          </CardTitle>
          <CardDescription className="text-xs">
            Nama properti, tipe penghuni, dan deskripsi singkat
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div className="sm:col-span-2 space-y-1.5">
              <Label className="text-xs">Nama Kost</Label>
              <Input
                value={formData.name}
                onChange={(e) =>
                  setFormData({ ...formData, name: e.target.value })
                }
                placeholder="Contoh: Kost Griya Asri Noborejo"
                className="text-xs h-9"
                required
              />
            </div>

            <div className="space-y-1.5">
              <Label className="text-xs">Tipe Kost</Label>
              <select
                value={formData.type}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    type: e.target.value as KostFormData["type"],
                  })
                }
                className="h-9 w-full rounded-md border border-input bg-background px-3 py-1 text-xs"
              >
                <option value="Male">Putra (Khusus Pria)</option>
                <option value="Female">Putri (Khusus Wanita)</option>
                <option value="Mixed">Campur (Pria & Wanita)</option>
              </select>
            </div>
          </div>

          <div className="space-y-1.5">
            <Label className="text-xs">Deskripsi Kost & Lingkungan</Label>
            <Textarea
              value={formData.description}
              onChange={(e) =>
                setFormData({ ...formData, description: e.target.value })
              }
              placeholder="Ceritakan kelebihan kost, suasana lingkungan, jarak ke warung makan, dsb..."
              rows={3}
              className="text-xs"
            />
          </div>

          {/* Official Partner Toggle for HR / Admin */}
          {isHrOrAdmin && (
            <div className="rounded-xl border border-primary/30 bg-primary/5 p-3 flex items-center justify-between gap-3">
              <div className="flex items-center gap-2">
                <Sparkles className="size-4 text-primary shrink-0" />
                <div className="flex flex-col">
                  <span className="text-xs font-bold text-foreground">
                    Tandai sebagai Kost Mitra Rekanan Formulatrix
                  </span>
                  <span className="text-[11px] text-muted-foreground">
                    Kost mitra akan mendapatkan badge verifikasi HR dan muncul di
                    paket onboarding new hires.
                  </span>
                </div>
              </div>
              <Checkbox
                checked={formData.isOfficialPartner}
                onCheckedChange={(checked) =>
                  setFormData({ ...formData, isOfficialPartner: !!checked })
                }
              />
            </div>
          )}
        </CardContent>
      </Card>

      {/* Section 2: Lokasi & Alamat */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            2. Lokasi & Jarak ke Formulatrix
          </CardTitle>
          <CardDescription className="text-xs">
            Alamat jelas agar calon penyewa mudah menemukan properti
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div className="sm:col-span-2 space-y-1.5">
              <Label className="text-xs">Alamat Lengkap</Label>
              <Input
                value={formData.address}
                onChange={(e) =>
                  setFormData({ ...formData, address: e.target.value })
                }
                placeholder="Jl. Soekarno Hatta Gang Melati No. 12"
                className="text-xs h-9"
                required
              />
            </div>

            <div className="space-y-1.5">
              <Label className="text-xs">Kawasan / Kelurahan</Label>
              <select
                value={formData.area}
                onChange={(e) =>
                  setFormData({ ...formData, area: e.target.value })
                }
                className="h-9 w-full rounded-md border border-input bg-background px-3 py-1 text-xs"
              >
                <option value="Argomulyo">Argomulyo</option>
                <option value="Noborejo">Noborejo</option>
                <option value="Cebongan">Cebongan</option>
                <option value="Sidorejo">Sidorejo</option>
                <option value="Blotongan">Blotongan</option>
                <option value="Tingkir">Tingkir</option>
              </select>
            </div>
          </div>

          <div className="rounded-lg bg-muted/30 p-3 border text-xs text-muted-foreground flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Compass className="size-4 text-primary" />
              <span>Titik Acuan: PT Formulatrix Indonesia, Jl. Soekarno Hatta Salatiga</span>
            </div>
            <span className="font-semibold text-primary">~ 650 m</span>
          </div>
        </CardContent>
      </Card>

      {/* Section 3: Tarif & Kapasitas Kamar */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            3. Tarif Sewa & Ketersediaan Kamar
          </CardTitle>
          <CardDescription className="text-xs">
            Rincian harga per bulan serta status ketersediaan unit kamar
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div className="space-y-1.5">
              <Label className="text-xs">Tarif Bulanan (IDR)</Label>
              <Input
                type="number"
                step="50000"
                value={formData.basePriceMonthly}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    basePriceMonthly: parseInt(e.target.value, 10) || 0,
                  })
                }
                className="text-xs h-9 font-medium"
                required
              />
            </div>

            <div className="space-y-1.5">
              <Label className="text-xs">Total Kamar</Label>
              <Input
                type="number"
                min="1"
                value={formData.totalRooms}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    totalRooms: parseInt(e.target.value, 10) || 1,
                  })
                }
                className="text-xs h-9"
                required
              />
            </div>

            <div className="space-y-1.5">
              <Label className="text-xs">Kamar Kosong Saat Ini</Label>
              <Input
                type="number"
                min="0"
                max={formData.totalRooms}
                value={formData.availableRooms}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    availableRooms: parseInt(e.target.value, 10) || 0,
                  })
                }
                className="text-xs h-9 font-bold text-primary"
                required
              />
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-6 border-t pt-3">
            <label className="flex items-center gap-2 text-xs font-medium cursor-pointer">
              <Checkbox
                checked={formData.electricityIncluded}
                onCheckedChange={(checked) =>
                  setFormData({
                    ...formData,
                    electricityIncluded: !!checked,
                  })
                }
              />
              <span>Sudah Termasuk Listrik (Bukan Token Mandiri)</span>
            </label>

            <label className="flex items-center gap-2 text-xs font-medium cursor-pointer">
              <Checkbox
                checked={formData.waterIncluded}
                onCheckedChange={(checked) =>
                  setFormData({ ...formData, waterIncluded: !!checked })
                }
              />
              <span>Sudah Termasuk Iuran Air Bersih</span>
            </label>
          </div>
        </CardContent>
      </Card>

      {/* Section 4: Fasilitas */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            4. Fasilitas yang Tersedia
          </CardTitle>
          <CardDescription className="text-xs">
            Centang fasilitas kamar maupun fasilitas bersama yang disediakan
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-2 sm:grid-cols-3 gap-2.5">
            {AVAILABLE_FACILITIES.map((facility) => {
              const isChecked = formData.facilities.includes(facility);
              return (
                <button
                  key={facility}
                  type="button"
                  onClick={() => handleFacilityToggle(facility)}
                  className={`flex items-center gap-2 rounded-lg border p-2.5 text-xs text-left transition-all ${
                    isChecked
                      ? "border-primary bg-primary/10 text-primary font-semibold"
                      : "border-border text-muted-foreground hover:bg-muted"
                  }`}
                >
                  <div
                    className={`flex size-4 items-center justify-center rounded border ${
                      isChecked
                        ? "bg-primary border-primary text-primary-foreground"
                        : "border-muted-foreground/40"
                    }`}
                  >
                    {isChecked && <Check className="size-3" />}
                  </div>
                  <span className="truncate">{facility}</span>
                </button>
              );
            })}
          </div>
        </CardContent>
      </Card>

      {/* Section 5: Kontak & Foto */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            5. Kontak Pemilik & Foto Utama
          </CardTitle>
          <CardDescription className="text-xs">
            Nomor WhatsApp aktif untuk menerima pertanyaan calon penyewa
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div className="space-y-1.5">
              <Label className="text-xs flex items-center gap-1">
                <Phone className="size-3 text-emerald-600" /> Nomor WhatsApp Aktif
              </Label>
              <Input
                value={formData.contactWhatsApp}
                onChange={(e) =>
                  setFormData({ ...formData, contactWhatsApp: e.target.value })
                }
                placeholder="Contoh: 081234567890"
                className="text-xs h-9"
                required
              />
              <span className="text-[11px] text-muted-foreground">
                Tombol chat WhatsApp di kartu kost akan langsung membuka obrolan ke nomor ini.
              </span>
            </div>

            <div className="space-y-1.5">
              <Label className="text-xs">URL Foto Utama</Label>
              <Input
                value={formData.primaryImage}
                onChange={(e) =>
                  setFormData({ ...formData, primaryImage: e.target.value })
                }
                placeholder="https://..."
                className="text-xs h-9"
                required
              />
              <span className="text-[11px] text-muted-foreground">
                Foto kamar atau fasad depan kost beresolusi baik.
              </span>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Submit footer */}
      <div className="flex items-center justify-end gap-3 pt-2">
        <Button
          type="button"
          variant="outline"
          onClick={() => navigate({ to: "/manage/kosts" })}
        >
          Batal
        </Button>
        <Button type="submit" size="default" className="gap-2">
          <Save className="size-4" />
          {isEditing ? "Simpan Perubahan Kost" : "Terbitkan Kost Sekarang"}
        </Button>
      </div>
    </form>
  );
}

