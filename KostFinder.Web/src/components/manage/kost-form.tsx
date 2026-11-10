import { OFFICE_COORDINATES } from "@/components/kosts";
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
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { useNavigate } from "@tanstack/react-router";
import {
  Building2,
  Check,
  Compass,
  ImagePlus,
  MapPin,
  Save,
  Trash2,
  UploadCloud,
} from "lucide-react";
import { useRef, useState } from "react";
import type { KostFormData, KostImageItem } from "./types";

function calculateDistanceMeters(
  lat1: number,
  lon1: number,
  lat2: number,
  lon2: number
): number {
  const R = 6371e3; // Earth radius in meters
  const phi1 = (lat1 * Math.PI) / 180;
  const phi2 = (lat2 * Math.PI) / 180;
  const deltaPhi = ((lat2 - lat1) * Math.PI) / 180;
  const deltaLambda = ((lon2 - lon1) * Math.PI) / 180;

  const a =
    Math.sin(deltaPhi / 2) * Math.sin(deltaPhi / 2) +
    Math.cos(phi1) *
      Math.cos(phi2) *
      Math.sin(deltaLambda / 2) *
      Math.sin(deltaLambda / 2);
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

  return Math.round(R * c);
}

function extractCoordsFromGmapsUrl(
  url: string
): { lat: number; lng: number } | null {
  if (!url) return null;
  const atMatch = url.match(/@(-?\d+\.\d+),(-?\d+\.\d+)/);
  if (atMatch) {
    return { lat: parseFloat(atMatch[1]), lng: parseFloat(atMatch[2]) };
  }
  const qMatch = url.match(/[?&](?:q|ll)=(-?\d+\.\d+),(-?\d+\.\d+)/);
  if (qMatch) {
    return { lat: parseFloat(qMatch[1]), lng: parseFloat(qMatch[2]) };
  }
  return null;
}

const KOST_TYPE_OPTIONS: Record<KostFormData["type"], string> = {
  Male: "Putra (Khusus Pria)",
  Female: "Putri (Khusus Wanita)",
  Mixed: "Campur (Pria & Wanita)",
};

const FACILITY_GROUPS = {
  room: {
    title: "Fasilitas Kamar (Pribadi)",
    subtitle: "Fasilitas yang disediakan di dalam setiap unit kamar",
    items: [
      "Kamar Mandi Dalam",
      "AC",
      "Kasur & Bantal",
      "Lemari Pakaian",
      "Meja Belajar",
      "Water Heater",
    ],
  },
  shared: {
    title: "Fasilitas Bersama",
    subtitle: "Sarana yang dapat dipakai bersama oleh seluruh penghuni kost",
    items: [
      "Wi-Fi Cepat",
      "Parkir Mobil",
      "Parkir Motor Luas",
      "Dapur Bersama",
      "Kulkas Bersama",
    ],
  },
  policy: {
    title: "Kebijakan & Tagihan (Termasuk Biaya)",
    subtitle: "Ketentuan sewa serta utilitas yang sudah tercakup dalam harga bulanan",
    items: ["Akses 24 Jam"],
  },
  environment: {
    title: "Keamanan & Sekitar",
    subtitle: "Proteksi keamanan lingkungan bagi kenyamanan penghuni",
    items: ["CCTV"],
  },
};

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

  const [formData, setFormData] = useState<KostFormData>({
    name: initialData?.name ?? "",
    type: initialData?.type ?? "Mixed",
    address: initialData?.address ?? "",
    area: initialData?.area ?? "Argomulyo",
    gmapsUrl: initialData?.gmapsUrl ?? "",
    description: initialData?.description ?? "",
    latitude: initialData?.latitude ?? -7.3475,
    longitude: initialData?.longitude ?? 110.5192,
    basePriceMonthly: initialData?.basePriceMonthly ?? 1000000,
    electricityIncluded: initialData?.electricityIncluded ?? false,
    waterIncluded: initialData?.waterIncluded ?? true,
    totalRooms: initialData?.totalRooms ?? 10,
    availableRooms: initialData?.availableRooms ?? 2,
    contactName: initialData?.contactName ?? "Bpk. Budi Santoso",
    contactNumber:
      initialData?.contactNumber ??
      initialData?.contactWhatsApp ??
      "081234567890",
    contactWhatsApp:
      initialData?.contactWhatsApp ??
      initialData?.contactNumber ??
      "081234567890",
    facilities: initialData?.facilities ?? [
      "Kamar Mandi Dalam",
      "Wi-Fi Cepat",
      "Kasur & Bantal",
    ],
    primaryImage:
      initialData?.primaryImage ??
      (initialData?.kostImages && initialData.kostImages.length > 0
        ? initialData.kostImages[0].url
        : initialData?.images && initialData.images.length > 0
        ? initialData.images[0]
        : ""),
    images:
      initialData?.images ??
      (initialData?.kostImages
        ? initialData.kostImages.map((i) => i.url)
        : initialData?.primaryImage
        ? [initialData.primaryImage]
        : []),
    kostImages:
      initialData?.kostImages ??
      (initialData?.images && initialData.images.length > 0
        ? initialData.images.map((url, idx) => ({
            id: `img-${idx}`,
            url,
            caption:
              idx === 0
                ? "Foto Utama / Fasad Depan"
                : `Foto Fasilitas Kost #${idx + 1}`,
            displayOrder: idx,
          }))
        : initialData?.primaryImage
        ? [
            {
              id: "img-0",
              url: initialData.primaryImage,
              caption: "Foto Utama / Fasad Depan",
              displayOrder: 0,
            },
          ]
        : []),
    isOfficialPartner: initialData?.isOfficialPartner ?? false,
    status: initialData?.status ?? "Published",
  });

  const distanceToOffice = calculateDistanceMeters(
    formData.latitude,
    formData.longitude,
    OFFICE_COORDINATES.latitude,
    OFFICE_COORDINATES.longitude
  );

  const handleFacilityToggle = (facility: string) => {
    const exists = formData.facilities.includes(facility);
    const updated = exists
      ? formData.facilities.filter((f) => f !== facility)
      : [...formData.facilities, facility];
    setFormData({ ...formData, facilities: updated });
  };

  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);

  const handleFiles = (files: FileList | File[]) => {
    const fileArray = Array.from(files);
    const validImageFiles = fileArray.filter((file) => {
      if (!file.type.startsWith("image/")) {
        toast.add({
          title: "Format Tidak Didukung",
          description: `File "${file.name}" dilewati karena bukan gambar (JPG, PNG, atau WEBP).`,
          type: "error",
        });
        return false;
      }

      if (file.size > 5 * 1024 * 1024) {
        toast.add({
          title: "Ukuran Terlalu Besar",
          description: `File "${file.name}" melebihi batas 5MB.`,
          type: "error",
        });
        return false;
      }
      return true;
    });

    if (validImageFiles.length === 0) return;

    let loadedCount = 0;
    const newItems: KostImageItem[] = [];

    validImageFiles.forEach((file, index) => {
      const reader = new FileReader();
      reader.onload = () => {
        if (typeof reader.result === "string") {
          newItems.push({
            id: `img-${Date.now()}-${index}-${Math.random().toString(36).slice(2, 6)}`,
            url: reader.result as string,
            caption: "",
            displayOrder: (formData.kostImages?.length ?? 0) + index,
          });
        }
        loadedCount++;
        if (loadedCount === validImageFiles.length) {
          setFormData((prev) => {
            const updatedKostImages = [
              ...(prev.kostImages ?? []),
              ...newItems,
            ];
            return {
              ...prev,
              kostImages: updatedKostImages,
              images: updatedKostImages.map((i) => i.url),
              primaryImage:
                prev.primaryImage || updatedKostImages[0]?.url || "",
            };
          });
          toast.add({
            title: "Foto Berhasil Ditambahkan",
            description: `${newItems.length} foto berhasil diunggah ke galeri kost.`,
            type: "success",
          });
        }
      };
      reader.readAsDataURL(file);
    });
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (files && files.length > 0) {
      handleFiles(files);
      // Reset input value so same files can be chosen again if needed
      e.target.value = "";
    }
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    const files = e.dataTransfer.files;
    if (files && files.length > 0) {
      handleFiles(files);
    }
  };

  const handleSetPrimaryImage = (index: number) => {
    setFormData((prev) => {
      const currentList = [...(prev.kostImages ?? [])];
      if (index <= 0 || index >= currentList.length) return prev;
      const [selected] = currentList.splice(index, 1);
      const reordered = [selected, ...currentList].map((item, idx) => ({
        ...item,
        displayOrder: idx,
      }));
      return {
        ...prev,
        kostImages: reordered,
        images: reordered.map((i) => i.url),
        primaryImage: reordered[0].url,
      };
    });
    toast.add({
      title: "Foto Utama Diperbarui",
      description: "Foto terpilih kini dijadikan foto utama (cover listing).",
      type: "success",
    });
  };

  const handleRemoveImage = (index: number) => {
    setFormData((prev) => {
      const currentList = (prev.kostImages ?? []).filter(
        (_, idx) => idx !== index
      );
      const reordered = currentList.map((item, idx) => ({
        ...item,
        displayOrder: idx,
      }));
      return {
        ...prev,
        kostImages: reordered,
        images: reordered.map((i) => i.url),
        primaryImage: reordered[0]?.url ?? "",
      };
    });
    toast.add({
      title: "Foto Dihapus",
      description: "Foto telah dikeluarkan dari galeri listing kost.",
      type: "success",
    });
  };

  const handleCaptionChange = (index: number, caption: string) => {
    setFormData((prev) => {
      const currentList = [...(prev.kostImages ?? [])];
      if (currentList[index]) {
        currentList[index] = { ...currentList[index], caption };
      }
      return {
        ...prev,
        kostImages: currentList,
      };
    });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.primaryImage && (!formData.kostImages || formData.kostImages.length === 0)) {
      toast.add({
        title: "Foto Diperlukan",
        description: "Harap unggah minimal 1 foto untuk properti kost Anda.",
        type: "error",
      });
      return;
    }
    onSubmit(formData);
  };

  return (
    <form
      onSubmit={handleSubmit}
      className={`flex flex-col gap-6 max-w-2xl mx-auto w-full ${className ?? ""}`}
    >
      {/* Page Title Header (Clean, Title & Subtitle Only) */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {isEditing ? "Edit Data Kost" : "Daftarkan Kost Baru"}
        </h1>
        <p className="text-xs text-muted-foreground">
          {isEditing
            ? "Perbarui rincian tarif, ketersediaan kamar, fasilitas, dan kontak pemilik."
            : "Lengkapi rincian properti kost Anda agar dapat langsung ditemukan oleh calon karyawan Formulatrix."}
        </p>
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
        <CardContent className="flex flex-col gap-4">
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">Nama Kost</Label>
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

          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Tipe Penghuni Kost
            </Label>
            <Select
              items={KOST_TYPE_OPTIONS}
              value={formData.type}
              onValueChange={(val) => {
                if (val) {
                  setFormData({
                    ...formData,
                    type: val as KostFormData["type"],
                  });
                }
              }}
            >
              <SelectTrigger className="w-full text-xs h-9 justify-between">
                <SelectValue placeholder="Pilih tipe penghuni...">
                  {(value: string | null) =>
                    value
                      ? KOST_TYPE_OPTIONS[value as KostFormData["type"]]
                      : "Pilih tipe penghuni..."
                  }
                </SelectValue>
              </SelectTrigger>
              <SelectContent>
                <SelectGroup>
                  <SelectItem value="Male">Putra (Khusus Pria)</SelectItem>
                  <SelectItem value="Female">Putri (Khusus Wanita)</SelectItem>
                  <SelectItem value="Mixed">Campur (Pria & Wanita)</SelectItem>
                </SelectGroup>
              </SelectContent>
            </Select>
          </div>

          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">Deskripsi Kost & Lingkungan</Label>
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
        </CardContent>
      </Card>

      {/* Section 2: Lokasi & Alamat (Sesuai ERD: address, latitude, longitude, gmaps_url, KostOfficeDistances) */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            2. Lokasi & Alamat Properti
          </CardTitle>
          <CardDescription className="text-xs">
            Alamat fisik lengkap, tautan Google Maps, serta koordinat GPS untuk menghitung jarak ke kantor Formulatrix
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          {/* Alamat Lengkap */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Alamat Lengkap
            </Label>
            <Textarea
              value={formData.address}
              onChange={(e) =>
                setFormData({ ...formData, address: e.target.value })
              }
              placeholder="Contoh: Jl. Soekarno Hatta Gang Melati No. 12, Kelurahan Noborejo, Kec. Argomulyo, Kota Salatiga"
              rows={2}
              className="text-xs"
              required
            />
            <span className="text-[11px] text-muted-foreground">
              Tuliskan nama jalan, nomor rumah, RT/RW, dan patokan sekitar agar mudah dijangkau.
            </span>
          </div>

          {/* Link Google Maps (gmaps_url) */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Tautan Google Maps (gmaps_url)
            </Label>
            <Input
              type="url"
              value={formData.gmapsUrl ?? ""}
              onChange={(e) => {
                const url = e.target.value;
                const coords = extractCoordsFromGmapsUrl(url);
                if (coords) {
                  setFormData((prev) => ({
                    ...prev,
                    gmapsUrl: url,
                    latitude: coords.lat,
                    longitude: coords.lng,
                  }));
                  toast.add({
                    title: "Koordinat Berhasil Diekstrak",
                    description: `Latitude (${coords.lat}) & Longitude (${coords.lng}) terisi otomatis dari URL Google Maps.`,
                    type: "success",
                  });
                } else {
                  setFormData((prev) => ({ ...prev, gmapsUrl: url }));
                }
              }}
              placeholder="https://maps.app.goo.gl/... atau https://www.google.com/maps/@..."
              className="text-xs h-9"
            />
            <span className="text-[11px] text-muted-foreground">
              Tempel tautan Google Maps kost Anda. Koordinat latitude & longitude akan diekstrak otomatis jika tersedia.
            </span>
          </div>

          {/* Latitude */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Latitude
            </Label>
            <Input
              type="number"
              step="any"
              value={formData.latitude}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  latitude: parseFloat(e.target.value) || 0,
                })
              }
              placeholder="-7.3475"
              className="text-xs h-9 font-mono"
              required
            />
          </div>

          {/* Longitude */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Longitude
            </Label>
            <Input
              type="number"
              step="any"
              value={formData.longitude}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  longitude: parseFloat(e.target.value) || 0,
                })
              }
              placeholder="110.5192"
              className="text-xs h-9 font-mono"
              required
            />
          </div>

          {/* Action to detect current GPS */}
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={() => {
              if (!navigator.geolocation) {
                toast.add({
                  title: "GPS Tidak Didukung",
                  description:
                    "Perangkat atau peramban Anda tidak mendukung sensor geolokasi.",
                  type: "error",
                });
                return;
              }
              navigator.geolocation.getCurrentPosition(
                (pos) => {
                  const lat = parseFloat(pos.coords.latitude.toFixed(6));
                  const lng = parseFloat(pos.coords.longitude.toFixed(6));
                  setFormData((prev) => ({
                    ...prev,
                    latitude: lat,
                    longitude: lng,
                    gmapsUrl:
                      prev.gmapsUrl ||
                      `https://www.google.com/maps?q=${lat},${lng}`,
                  }));
                  toast.add({
                    title: "Titik GPS Ditemukan",
                    description: `Koordinat berhasil diatur ke (${lat}, ${lng}).`,
                    type: "success",
                  });
                },
                (err) => {
                  toast.add({
                    title: "Gagal Mengakses GPS",
                    description: err.message,
                    type: "error",
                  });
                }
              );
            }}
            className="text-xs h-8 self-start gap-1.5"
          >
            <Compass className="size-3.5" />
            <span>Gunakan Titik GPS Perangkat Saat Ini</span>
          </Button>

          {/* KostOfficeDistances Calculation Card */}
          <div className="rounded-lg bg-muted/40 p-3.5 border flex flex-col gap-1.5 text-xs mt-1">
            <div className="flex items-center justify-between">
              <span className="font-semibold text-foreground">
                Jarak ke Kantor Formulatrix (KostOfficeDistances)
              </span>
              <span className="font-bold text-primary text-sm">
                {distanceToOffice >= 1000
                  ? `${(distanceToOffice / 1000).toFixed(1)} km`
                  : `${distanceToOffice} m`}
              </span>
            </div>
            <p className="text-[11px] text-muted-foreground leading-relaxed">
              Dihitung otomatis via rumus Haversine berdasarkan koordinat properti kost ke {OFFICE_COORDINATES.name} ({OFFICE_COORDINATES.address.split(",")[0]}).
            </p>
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
        <CardContent className="flex flex-col gap-4">
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">Tarif Bulanan (IDR)</Label>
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

          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">Total Kamar</Label>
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

          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">Kamar Kosong Saat Ini</Label>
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
        </CardContent>
      </Card>

      {/* Section 4: Fasilitas & Kebijakan (Grouped by Category) */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            4. Fasilitas & Kebijakan Kost
          </CardTitle>
          <CardDescription className="text-xs">
            Pilih fasilitas dan ketentuan sewa yang disediakan, dikelompokkan berdasarkan kategori
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-6">
          {/* Sub-Group 1: Fasilitas Kamar */}
          <div className="flex flex-col gap-2.5">
            <div className="flex flex-col">
              <span className="text-xs font-bold text-foreground">
                {FACILITY_GROUPS.room.title}
              </span>
              <span className="text-[11px] text-muted-foreground">
                {FACILITY_GROUPS.room.subtitle}
              </span>
            </div>
            <div className="flex flex-col gap-2">
              {FACILITY_GROUPS.room.items.map((facility) => {
                const isChecked = formData.facilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => handleFacilityToggle(facility)}
                    className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                      isChecked
                        ? "border-primary bg-primary/10 text-primary font-semibold"
                        : "border-border text-muted-foreground hover:bg-muted"
                    }`}
                  >
                    <div
                      className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                        isChecked
                          ? "bg-primary border-primary text-primary-foreground"
                          : "border-muted-foreground/40"
                      }`}
                    >
                      {isChecked && <Check className="size-3" />}
                    </div>
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Sub-Group 2: Fasilitas Bersama */}
          <div className="flex flex-col gap-2.5 border-t pt-4">
            <div className="flex flex-col">
              <span className="text-xs font-bold text-foreground">
                {FACILITY_GROUPS.shared.title}
              </span>
              <span className="text-[11px] text-muted-foreground">
                {FACILITY_GROUPS.shared.subtitle}
              </span>
            </div>
            <div className="flex flex-col gap-2">
              {FACILITY_GROUPS.shared.items.map((facility) => {
                const isChecked = formData.facilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => handleFacilityToggle(facility)}
                    className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                      isChecked
                        ? "border-primary bg-primary/10 text-primary font-semibold"
                        : "border-border text-muted-foreground hover:bg-muted"
                    }`}
                  >
                    <div
                      className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                        isChecked
                          ? "bg-primary border-primary text-primary-foreground"
                          : "border-muted-foreground/40"
                      }`}
                    >
                      {isChecked && <Check className="size-3" />}
                    </div>
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Sub-Group 3: Kebijakan & Tagihan (Termasuk Biaya) */}
          <div className="flex flex-col gap-2.5 border-t pt-4">
            <div className="flex flex-col">
              <span className="text-xs font-bold text-foreground">
                {FACILITY_GROUPS.policy.title}
              </span>
              <span className="text-[11px] text-muted-foreground">
                {FACILITY_GROUPS.policy.subtitle}
              </span>
            </div>
            <div className="flex flex-col gap-2">
              {/* Listrik */}
              <button
                type="button"
                onClick={() =>
                  setFormData((prev) => ({
                    ...prev,
                    electricityIncluded: !prev.electricityIncluded,
                  }))
                }
                className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                  formData.electricityIncluded
                    ? "border-primary bg-primary/10 text-primary font-semibold"
                    : "border-border text-muted-foreground hover:bg-muted"
                }`}
              >
                <div
                  className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                    formData.electricityIncluded
                      ? "bg-primary border-primary text-primary-foreground"
                      : "border-muted-foreground/40"
                  }`}
                >
                  {formData.electricityIncluded && <Check className="size-3" />}
                </div>
                <div className="flex flex-col">
                  <span className="font-medium text-foreground">Sudah Termasuk Listrik</span>
                  <span className="text-[11px] text-muted-foreground">
                    Bukan token listrik mandiri; tagihan listrik sudah mencakup dalam tarif bulanan
                  </span>
                </div>
              </button>

              {/* Air */}
              <button
                type="button"
                onClick={() =>
                  setFormData((prev) => ({
                    ...prev,
                    waterIncluded: !prev.waterIncluded,
                  }))
                }
                className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                  formData.waterIncluded
                    ? "border-primary bg-primary/10 text-primary font-semibold"
                    : "border-border text-muted-foreground hover:bg-muted"
                }`}
              >
                <div
                  className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                    formData.waterIncluded
                      ? "bg-primary border-primary text-primary-foreground"
                      : "border-muted-foreground/40"
                  }`}
                >
                  {formData.waterIncluded && <Check className="size-3" />}
                </div>
                <div className="flex flex-col">
                  <span className="font-medium text-foreground">Sudah Termasuk Iuran Air Bersih</span>
                  <span className="text-[11px] text-muted-foreground">
                    Iuran air PAM / sumur bersih gratis tanpa pungutan biaya tambahan
                  </span>
                </div>
              </button>

              {/* Policy items */}
              {FACILITY_GROUPS.policy.items.map((facility) => {
                const isChecked = formData.facilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => handleFacilityToggle(facility)}
                    className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                      isChecked
                        ? "border-primary bg-primary/10 text-primary font-semibold"
                        : "border-border text-muted-foreground hover:bg-muted"
                    }`}
                  >
                    <div
                      className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                        isChecked
                          ? "bg-primary border-primary text-primary-foreground"
                          : "border-muted-foreground/40"
                      }`}
                    >
                      {isChecked && <Check className="size-3" />}
                    </div>
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Sub-Group 4: Keamanan & Lingkungan */}
          <div className="flex flex-col gap-2.5 border-t pt-4">
            <div className="flex flex-col">
              <span className="text-xs font-bold text-foreground">
                {FACILITY_GROUPS.environment.title}
              </span>
              <span className="text-[11px] text-muted-foreground">
                {FACILITY_GROUPS.environment.subtitle}
              </span>
            </div>
            <div className="flex flex-col gap-2">
              {FACILITY_GROUPS.environment.items.map((facility) => {
                const isChecked = formData.facilities.includes(facility);
                return (
                  <button
                    key={facility}
                    type="button"
                    onClick={() => handleFacilityToggle(facility)}
                    className={`flex items-center gap-3 rounded-lg border p-2.5 text-xs text-left transition-all ${
                      isChecked
                        ? "border-primary bg-primary/10 text-primary font-semibold"
                        : "border-border text-muted-foreground hover:bg-muted"
                    }`}
                  >
                    <div
                      className={`flex size-4 items-center justify-center rounded border shrink-0 ${
                        isChecked
                          ? "bg-primary border-primary text-primary-foreground"
                          : "border-muted-foreground/40"
                      }`}
                    >
                      {isChecked && <Check className="size-3" />}
                    </div>
                    <span>{facility}</span>
                  </button>
                );
              })}
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Section 5: Kontak & Foto Galeri (Sesuai ERD: contact_name, contact_number, KostImages) */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base font-semibold">
            5. Kontak Pengelola & Galeri Foto Kost
          </CardTitle>
          <CardDescription className="text-xs">
            Narahubung pengelola serta galeri foto kamar dan fasilitas kost sesuai entitas KostImages
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          {/* Nama Kontak (contact_name) */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Nama Kontak Pengelola
            </Label>
            <Input
              value={formData.contactName}
              onChange={(e) =>
                setFormData({ ...formData, contactName: e.target.value })
              }
              placeholder="Contoh: Budi Santoso / Ibu Siti"
              className="text-xs h-9"
              required
            />
            <span className="text-[11px] text-muted-foreground">
              Nama pemilik atau penjaga kost yang bertindak sebagai narahubung calon penyewa.
            </span>
          </div>

          {/* Nomor WhatsApp / Kontak (contact_number) */}
          <div className="flex flex-col gap-1.5">
            <Label className="text-xs font-semibold text-foreground">
              Nomor WhatsApp / Kontak Aktif
            </Label>
            <Input
              type="tel"
              value={formData.contactNumber}
              onChange={(e) => {
                const val = e.target.value;
                setFormData({
                  ...formData,
                  contactNumber: val,
                  contactWhatsApp: val,
                });
              }}
              placeholder="Contoh: 081234567890"
              className="text-xs h-9"
              required
            />
            <span className="text-[11px] text-muted-foreground">
              Nomor WhatsApp aktif untuk menerima pesan obrolan langsung dari tombol WhatsApp di kartu kost.
            </span>
          </div>

          {/* Upload Galeri Foto Kost (KostImages) */}
          <div className="flex flex-col gap-2.5 pt-2 border-t">
            <div className="flex flex-col">
              <Label className="text-xs font-semibold text-foreground">
                Galeri Foto Properti Kost (KostImages) <span className="text-destructive">*</span>
              </Label>
              <span className="text-[11px] text-muted-foreground">
                Unggah beberapa foto kamar tidur, kamar mandi, fasad depan, dan fasilitas bersama. Foto pertama otomatis menjadi Cover utama.
              </span>
            </div>

            {/* Hidden native multiple file input */}
            <input
              ref={fileInputRef}
              type="file"
              accept="image/jpeg,image/png,image/webp,image/jpg"
              multiple
              onChange={handleFileChange}
              className="hidden"
            />

            {/* List of uploaded photos */}
            {formData.kostImages && formData.kostImages.length > 0 && (
              <div className="flex flex-col gap-3">
                {formData.kostImages.map((img, idx) => {
                  const isPrimary = idx === 0;
                  return (
                    <div
                      key={img.id ?? idx}
                      className={`flex flex-col gap-3 rounded-xl border p-3 transition-all ${
                        isPrimary
                          ? "border-primary/50 bg-primary/5"
                          : "border-border bg-card"
                      }`}
                    >
                      <div className="flex flex-col sm:flex-row gap-3">
                        {/* Thumbnail image */}
                        <div className="relative aspect-video sm:w-44 sm:h-28 rounded-lg overflow-hidden border shrink-0 bg-muted">
                          <img
                            src={img.url}
                            alt={img.caption || `Foto kost ${idx + 1}`}
                            className="w-full h-full object-cover"
                          />
                          {isPrimary && (
                            <div className="absolute top-1.5 left-1.5 bg-primary text-primary-foreground text-[10px] font-semibold px-2 py-0.5 rounded shadow-xs">
                              Foto Utama (Cover)
                            </div>
                          )}
                        </div>

                        {/* Details & Actions */}
                        <div className="flex flex-col justify-between gap-2.5 flex-1">
                          <div className="flex flex-col gap-1.5">
                            <Label className="text-xs font-semibold text-foreground">
                              Keterangan / Caption Foto #{idx + 1}
                            </Label>
                            <Input
                              value={img.caption ?? ""}
                              onChange={(e) =>
                                handleCaptionChange(idx, e.target.value)
                              }
                              placeholder="Contoh: Tampak Luar Fasad Depan, Kamar Tidur, Kamar Mandi..."
                              className="text-xs h-8 bg-background"
                            />
                          </div>

                          <div className="flex items-center gap-2 self-start">
                            {!isPrimary && (
                              <Button
                                type="button"
                                size="sm"
                                variant="outline"
                                onClick={() => handleSetPrimaryImage(idx)}
                                className="text-xs h-7"
                              >
                                Jadikan Foto Utama
                              </Button>
                            )}
                            <Button
                              type="button"
                              size="sm"
                              variant="ghost"
                              onClick={() => handleRemoveImage(idx)}
                              className="text-xs h-7 text-destructive hover:bg-destructive/10 hover:text-destructive gap-1"
                            >
                              <Trash2 className="size-3.5" />
                              <span>Hapus</span>
                            </Button>
                          </div>
                        </div>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}

            {/* Dropzone to add photos */}
            <div
              onClick={() => fileInputRef.current?.click()}
              onDragOver={(e) => {
                e.preventDefault();
                setIsDragging(true);
              }}
              onDragLeave={() => setIsDragging(false)}
              onDrop={handleDrop}
              className={`flex flex-col items-center justify-center gap-2.5 p-6 rounded-xl border-2 border-dashed cursor-pointer transition-all ${
                isDragging
                  ? "border-primary bg-primary/10 scale-[0.99]"
                  : "border-border hover:border-primary/50 hover:bg-muted/40"
              }`}
            >
              <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary">
                <ImagePlus className="size-5" />
              </div>
              <div className="flex flex-col items-center text-center gap-0.5">
                <span className="text-xs font-semibold text-foreground">
                  {formData.kostImages && formData.kostImages.length > 0
                    ? "Tambah Foto Kost Lainnya"
                    : "Pilih atau Seret Foto-Foto Kost ke Sini"}
                </span>
                <span className="text-[11px] text-muted-foreground">
                  Bisa memilih beberapa foto sekaligus (JPG, PNG, atau WEBP, maks 5MB per file)
                </span>
              </div>
              <Button
                type="button"
                variant="outline"
                size="sm"
                className="gap-1.5 pointer-events-none mt-1 text-xs h-8"
              >
                <UploadCloud className="size-3.5" />
                <span>Pilih File dari Komputer</span>
              </Button>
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
