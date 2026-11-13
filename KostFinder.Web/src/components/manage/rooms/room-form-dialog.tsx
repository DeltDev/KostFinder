import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { ImagePlus, Trash2 } from "lucide-react";
import { useEffect, useState } from "react";
import { MASTER_ROOM_FACILITIES } from "./mock-rooms";
import type { RoomFacility, RoomFormData, RoomImageItem, RoomTier } from "./types";

export interface RoomFormDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  room?: RoomTier | null;
  availableFacilities?: RoomFacility[];
  isSubmitting?: boolean;
  onSubmit: (data: RoomFormData) => void;
}

export function RoomFormDialog({
  open,
  onOpenChange,
  room,
  availableFacilities = MASTER_ROOM_FACILITIES,
  isSubmitting = false,
  onSubmit,
}: RoomFormDialogProps) {
  const isEditing = Boolean(room);

  const [name, setName] = useState("");
  const [priceMonthly, setPriceMonthly] = useState<number>(1000000);
  const [availableRooms, setAvailableRooms] = useState<number>(1);
  const [length, setLength] = useState<string>("3.5");
  const [width, setWidth] = useState<string>("3.0");
  const [description, setDescription] = useState("");
  const [facilityIds, setFacilityIds] = useState<number[]>([]);
  const [images, setImages] = useState<RoomImageItem[]>([]);
  const [newImageUrl, setNewImageUrl] = useState("");
  const [newImageCaption, setNewImageCaption] = useState("");
  const [errors, setErrors] = useState<Record<string, string>>({});

  useEffect(() => {
    if (room && open) {
      setName(room.name);
      setPriceMonthly(room.priceMonthly);
      setAvailableRooms(room.availableRooms);
      setLength(room.length ? String(room.length) : "");
      setWidth(room.width ? String(room.width) : "");
      setDescription(room.description ?? "");
      setFacilityIds(room.facilities.map((f) => f.id));
      setImages(room.images ?? []);
      setErrors({});
    } else if (!room && open) {
      setName("");
      setPriceMonthly(1200000);
      setAvailableRooms(1);
      setLength("3.5");
      setWidth("3.0");
      setDescription("");
      setFacilityIds([1, 10]); // Default: Kamar Mandi Dalam & Kasur Springbed
      setImages([]);
      setErrors({});
    }
    setNewImageUrl("");
    setNewImageCaption("");
  }, [room, open]);

  const handleToggleFacility = (id: number) => {
    setFacilityIds((prev) =>
      prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id]
    );
  };

  const handleAddImage = () => {
    if (!newImageUrl.trim()) return;
    const newImg: RoomImageItem = {
      imagePath: newImageUrl.trim(),
      thumbnailPath: newImageUrl.trim(),
      caption: newImageCaption.trim() || `Foto Kamar ${images.length + 1}`,
      displayOrder: images.length,
    };
    setImages((prev) => [...prev, newImg]);
    setNewImageUrl("");
    setNewImageCaption("");
  };

  const handleRemoveImage = (index: number) => {
    setImages((prev) =>
      prev
        .filter((_, idx) => idx !== index)
        .map((img, idx) => ({ ...img, displayOrder: idx }))
    );
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const newErrors: Record<string, string> = {};

    if (!name.trim()) {
      newErrors.name = "Nama tipe kamar wajib diisi";
    }
    if (priceMonthly <= 0) {
      newErrors.priceMonthly = "Tarif sewa per bulan harus lebih dari 0";
    }
    if (availableRooms < 0) {
      newErrors.availableRooms = "Jumlah kamar tidak boleh negatif";
    }

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    const payload: RoomFormData = {
      name: name.trim(),
      priceMonthly,
      availableRooms,
      length: length ? parseFloat(length) : null,
      width: width ? parseFloat(width) : null,
      description: description.trim(),
      facilityIds,
      images,
    };

    onSubmit(payload);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
        <form onSubmit={handleSubmit} className="flex flex-col gap-5">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold">
              {isEditing ? "Ubah Tipe Kamar" : "Tambah Tipe Kamar Baru"}
            </DialogTitle>
            <DialogDescription className="text-xs text-muted-foreground">
              {isEditing
                ? "Perbarui rincian tipe kamar, fasilitas, dan galeri foto unit ini."
                : "Daftarkan tipe kamar baru beserta fasilitas dan ketersediaan unitnya."}
            </DialogDescription>
          </DialogHeader>

          <div className="flex flex-col gap-4 text-xs">
            {/* Section 1: Informasi Dasar */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div className="flex flex-col gap-1.5 sm:col-span-2">
                <Label htmlFor="room-name" className="text-xs font-semibold">
                  Nama Tipe Kamar <span className="text-destructive">*</span>
                </Label>
                <Input
                  id="room-name"
                  placeholder="Contoh: Deluxe AC, Standard Queen, VIP Suite"
                  value={name}
                  onChange={(e) => {
                    setName(e.target.value);
                    if (errors.name) setErrors((prev) => ({ ...prev, name: "" }));
                  }}
                  className={errors.name ? "border-destructive" : ""}
                />
                {errors.name && (
                  <span className="text-[11px] text-destructive">{errors.name}</span>
                )}
              </div>

              <div className="flex flex-col gap-1.5">
                <Label htmlFor="room-price" className="text-xs font-semibold">
                  Tarif Sewa Bulanan (IDR) <span className="text-destructive">*</span>
                </Label>
                <Input
                  id="room-price"
                  type="number"
                  min="0"
                  step="50000"
                  value={priceMonthly}
                  onChange={(e) => {
                    setPriceMonthly(parseInt(e.target.value, 10) || 0);
                    if (errors.priceMonthly)
                      setErrors((prev) => ({ ...prev, priceMonthly: "" }));
                  }}
                  className={errors.priceMonthly ? "border-destructive" : ""}
                />
                {errors.priceMonthly && (
                  <span className="text-[11px] text-destructive">
                    {errors.priceMonthly}
                  </span>
                )}
              </div>

              <div className="flex flex-col gap-1.5">
                <Label htmlFor="room-available" className="text-xs font-semibold">
                  Jumlah Kamar Tersedia (Siap Huni)
                </Label>
                <Input
                  id="room-available"
                  type="number"
                  min="0"
                  value={availableRooms}
                  onChange={(e) =>
                    setAvailableRooms(Math.max(0, parseInt(e.target.value, 10) || 0))
                  }
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <Label htmlFor="room-length" className="text-xs font-semibold">
                  Panjang Kamar (meter)
                </Label>
                <Input
                  id="room-length"
                  type="number"
                  step="0.1"
                  min="1"
                  placeholder="Contoh: 3.5"
                  value={length}
                  onChange={(e) => setLength(e.target.value)}
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <Label htmlFor="room-width" className="text-xs font-semibold">
                  Lebar Kamar (meter)
                </Label>
                <Input
                  id="room-width"
                  type="number"
                  step="0.1"
                  min="1"
                  placeholder="Contoh: 3.0"
                  value={width}
                  onChange={(e) => setWidth(e.target.value)}
                />
              </div>

              <div className="flex flex-col gap-1.5 sm:col-span-2">
                <Label htmlFor="room-description" className="text-xs font-semibold">
                  Deskripsi Singkat Tipe Kamar
                </Label>
                <Textarea
                  id="room-description"
                  rows={2}
                  placeholder="Jelaskan keunggulan tipe kamar ini, pencahayaan, tipe tempat tidur, atau fasilitas tambahan..."
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                />
              </div>
            </div>

            {/* Section 2: Fasilitas Kamar */}
            <div className="flex flex-col gap-2 rounded-lg border p-3 bg-muted/20">
              <div className="flex items-center justify-between">
                <Label className="text-xs font-semibold">
                  Fasilitas Kamar (Kategori: Room)
                </Label>
                <span className="text-[11px] text-muted-foreground">
                  {facilityIds.length} dipilih
                </span>
              </div>
              <p className="text-[11px] text-muted-foreground">
                Centang fasilitas khusus yang tersedia di dalam unit kamar ini.
              </p>

              <div className="grid grid-cols-2 sm:grid-cols-3 gap-2.5 pt-1">
                {availableFacilities.map((facility) => {
                  const isChecked = facilityIds.includes(facility.id);
                  return (
                    <label
                      key={facility.id}
                      className="flex items-center gap-2 cursor-pointer select-none rounded p-1 hover:bg-muted/50"
                    >
                      <Checkbox
                        checked={isChecked}
                        onCheckedChange={() => handleToggleFacility(facility.id)}
                      />
                      <span className="text-xs font-medium text-foreground">
                        {facility.name}
                      </span>
                    </label>
                  );
                })}
              </div>
            </div>

            {/* Section 3: Foto Kamar */}
            <div className="flex flex-col gap-2.5 rounded-lg border p-3 bg-muted/20">
              <div className="flex items-center justify-between">
                <Label className="text-xs font-semibold">
                  Galeri Foto Tipe Kamar
                </Label>
                <span className="text-[11px] text-muted-foreground">
                  {images.length} Foto
                </span>
              </div>

              {/* Add image row */}
              <div className="flex flex-col sm:flex-row gap-2">
                <Input
                  placeholder="URL Foto Kamar (https://...)"
                  value={newImageUrl}
                  onChange={(e) => setNewImageUrl(e.target.value)}
                  className="flex-1"
                />
                <Input
                  placeholder="Keterangan (misal: Kamar Mandi)"
                  value={newImageCaption}
                  onChange={(e) => setNewImageCaption(e.target.value)}
                  className="sm:w-44"
                />
                <Button
                  type="button"
                  variant="secondary"
                  size="sm"
                  onClick={handleAddImage}
                  disabled={!newImageUrl.trim()}
                  className="gap-1.5 shrink-0"
                >
                  <ImagePlus className="size-3.5" />
                  <span>Tambah Foto</span>
                </Button>
              </div>

              {/* Image previews */}
              {images.length > 0 && (
                <div className="grid grid-cols-2 sm:grid-cols-3 gap-2 pt-1">
                  {images.map((img, idx) => (
                    <div
                      key={idx}
                      className="group relative rounded-md border overflow-hidden bg-background aspect-video flex flex-col justify-end"
                    >
                      <img
                        src={img.imagePath}
                        alt={img.caption || `Foto ${idx + 1}`}
                        className="absolute inset-0 size-full object-cover"
                      />
                      <div className="absolute inset-0 bg-gradient-to-t from-black/70 via-transparent to-transparent" />
                      <div className="relative p-1.5 flex items-center justify-between text-white text-[10px]">
                        <span className="truncate pr-1">
                          {idx === 0 && (
                            <Badge variant="secondary" className="text-[9px] h-4 mr-1 px-1">
                              Cover
                            </Badge>
                          )}
                          {img.caption || `Foto #${idx + 1}`}
                        </span>
                        <Button
                          type="button"
                          variant="destructive"
                          size="icon"
                          className="size-5 rounded shrink-0 opacity-80 group-hover:opacity-100"
                          onClick={() => handleRemoveImage(idx)}
                        >
                          <Trash2 className="size-3" />
                        </Button>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>

          <DialogFooter className="gap-2 sm:gap-0 pt-2 border-t">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => onOpenChange(false)}
              disabled={isSubmitting}
            >
              Batal
            </Button>
            <Button type="submit" size="sm" disabled={isSubmitting}>
              {isSubmitting
                ? "Menyimpan..."
                : isEditing
                ? "Simpan Perubahan"
                : "Buat Tipe Kamar"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

