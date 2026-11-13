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
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  ImagePlus,
  Save,
  Trash2,
  UploadCloud,
} from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { MASTER_ROOM_FACILITIES } from "./mock-rooms";
import type { RoomFacility, RoomFormData, RoomImageItem, RoomTier } from "./types";

const roomFormSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "Nama tipe kamar wajib diisi.")
    .max(100, "Nama tipe kamar maksimal 100 karakter."),
  priceMonthly: z
    .string()
    .trim()
    .min(1, "Tarif sewa bulanan wajib diisi.")
    .refine(
      (val) => Number.isFinite(Number(val)) && Number(val) > 0,
      "Tarif sewa per bulan harus berupa angka lebih dari 0."
    ),
  availableRooms: z
    .string()
    .trim()
    .min(1, "Jumlah kamar wajib diisi.")
    .refine(
      (val) => Number.isInteger(Number(val)) && Number(val) >= 0,
      "Jumlah kamar harus berupa bilangan bulat tidak negatif."
    ),
  length: z
    .string()
    .trim()
    .optional()
    .refine(
      (val) =>
        !val ||
        (Number.isFinite(Number(val)) &&
          Number(val) > 0 &&
          Number(val) <= 99.99),
      "Panjang kamar harus berupa angka valid (0 - 99.99 meter)."
    ),
  width: z
    .string()
    .trim()
    .optional()
    .refine(
      (val) =>
        !val ||
        (Number.isFinite(Number(val)) &&
          Number(val) > 0 &&
          Number(val) <= 99.99),
      "Lebar kamar harus berupa angka valid (0 - 99.99 meter)."
    ),
  description: z
    .string()
    .trim()
    .max(1000, "Deskripsi maksimal 1000 karakter.")
    .optional(),
});

type RoomFormValues = z.infer<typeof roomFormSchema>;

export interface RoomFormProps {
  isEditing?: boolean;
  initialData?: RoomTier | null;
  kostName?: string;
  availableFacilities?: RoomFacility[];
  isSubmitting?: boolean;
  onSubmit: (data: RoomFormData) => void;
  onCancel?: () => void;
}

export function RoomForm({
  isEditing = false,
  initialData,
  kostName,
  availableFacilities = MASTER_ROOM_FACILITIES,
  isSubmitting = false,
  onSubmit,
  onCancel,
}: RoomFormProps) {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);

  const [facilityIds, setFacilityIds] = useState<number[]>(
    initialData?.facilities ? initialData.facilities.map((f) => f.id) : [1, 10]
  );
  const [images, setImages] = useState<RoomImageItem[]>(
    initialData?.images ?? []
  );

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<RoomFormValues>({
    resolver: zodResolver(roomFormSchema),
    defaultValues: {
      name: initialData?.name ?? "",
      priceMonthly: initialData?.priceMonthly ? String(initialData.priceMonthly) : "1200000",
      availableRooms: initialData?.availableRooms !== undefined ? String(initialData.availableRooms) : "1",
      length: initialData?.length ? String(initialData.length) : "3.5",
      width: initialData?.width ? String(initialData.width) : "3.0",
      description: initialData?.description ?? "",
    },
  });

  useEffect(() => {
    if (initialData) {
      reset({
        name: initialData.name,
        priceMonthly: String(initialData.priceMonthly),
        availableRooms: String(initialData.availableRooms),
        length: initialData.length ? String(initialData.length) : "",
        width: initialData.width ? String(initialData.width) : "",
        description: initialData.description ?? "",
      });
      setFacilityIds(initialData.facilities.map((f) => f.id));
      setImages(initialData.images ?? []);
    }
  }, [initialData, reset]);

  const handleToggleFacility = (id: number) => {
    setFacilityIds((prev) =>
      prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id]
    );
  };

  // Image upload handling (mimicking Kost edit)
  const handleFiles = (fileList: FileList) => {
    const validFiles = Array.from(fileList).filter((file) =>
      ["image/jpeg", "image/png", "image/webp", "image/jpg"].includes(file.type)
    );

    if (validFiles.length === 0) {
      toast.add({
        title: "Format Tidak Didukung",
        description: "Gunakan format JPG, PNG, atau WEBP.",
        type: "error",
      });
      return;
    }

    const readPromises = validFiles.map((file) => {
      return new Promise<RoomImageItem>((resolve) => {
        const reader = new FileReader();
        reader.onload = () => {
          resolve({
            imagePath: reader.result as string,
            thumbnailPath: reader.result as string,
            caption: file.name.replace(/\.[^/.]+$/, ""),
            displayOrder: images.length,
          });
        };
        reader.readAsDataURL(file);
      });
    });

    Promise.all(readPromises).then((newItems) => {
      setImages((prev) => {
        const updated = [...prev, ...newItems].map((item, idx) => ({
          ...item,
          displayOrder: idx,
        }));
        return updated;
      });
      toast.add({
        title: "Foto Berhasil Ditambahkan",
        description: `${newItems.length} foto berhasil ditambahkan ke galeri kamar.`,
        type: "success",
      });
    });
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      handleFiles(e.target.files);
      e.target.value = "";
    }
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      handleFiles(e.dataTransfer.files);
    }
  };

  const handleCaptionChange = (index: number, newCaption: string) => {
    setImages((prev) =>
      prev.map((item, idx) =>
        idx === index ? { ...item, caption: newCaption } : item
      )
    );
  };

  const handleSetPrimaryImage = (index: number) => {
    if (index <= 0 || index >= images.length) return;
    setImages((prev) => {
      const list = [...prev];
      const [selected] = list.splice(index, 1);
      return [selected, ...list].map((item, idx) => ({
        ...item,
        displayOrder: idx,
      }));
    });
    toast.add({
      title: "Foto Utama Diperbarui",
      description: "Foto terpilih kini menjadi cover utama tipe kamar ini.",
      type: "success",
    });
  };

  const handleRemoveImage = (index: number) => {
    setImages((prev) =>
      prev
        .filter((_, idx) => idx !== index)
        .map((item, idx) => ({ ...item, displayOrder: idx }))
    );
  };

  const onFormSubmit = (values: RoomFormValues) => {
    const payload: RoomFormData = {
      name: values.name,
      priceMonthly: Number(values.priceMonthly),
      availableRooms: Number(values.availableRooms),
      length: values.length ? parseFloat(values.length) : null,
      width: values.width ? parseFloat(values.width) : null,
      description: values.description ?? "",
      facilityIds,
      images,
    };

    onSubmit(payload);
  };

  return (
    <form
      onSubmit={handleSubmit(onFormSubmit)}
      noValidate
      className="flex flex-col gap-6 max-w-2xl mx-auto w-full"
    >
      {/* Page Title Header (Clean, Title & Subtitle Only) */}
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold tracking-tight text-foreground">
          {isEditing ? "Ubah Tipe Kamar" : "Tambah Tipe Kamar Baru"}
        </h1>
        <p className="text-xs text-muted-foreground">
          {isEditing
            ? `Perbarui rincian tarif sewa, spesifikasi unit, fasilitas, dan foto untuk properti ${
                kostName ? `"${kostName}"` : "kost ini"
              }.`
            : "Lengkapi rincian tipe kamar baru yang siap dihuni oleh penyewa."}
        </p>
      </div>

      {/* Section 1: Informasi Dasar & Dimensi (1 Line per Field) */}
      <Card>
        <CardHeader className="pb-4">
          <CardTitle className="text-base font-semibold">
            1. Informasi Dasar & Dimensi Kamar
          </CardTitle>
          <CardDescription className="text-xs">
            Nama tipe unit, tarif sewa per bulan, kapasitas ketersediaan, serta ukuran fisik kamar
          </CardDescription>
        </CardHeader>
        <CardContent>
          <FieldGroup className="gap-4 text-xs">
            {/* Line 1: Nama Tipe Kamar */}
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="room-name">
                Nama Tipe Kamar <span className="text-destructive">*</span>
              </FieldLabel>
              <Input
                id="room-name"
                placeholder="Contoh: Deluxe AC, Standard Queen, VIP Executive"
                disabled={isSubmitting}
                aria-invalid={!!errors.name}
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            {/* Line 2: Tarif Sewa Bulanan */}
            <Field data-invalid={!!errors.priceMonthly}>
              <FieldLabel htmlFor="room-price">
                Tarif Sewa Bulanan (IDR) <span className="text-destructive">*</span>
              </FieldLabel>
              <Input
                id="room-price"
                type="number"
                min="0"
                step="50000"
                placeholder="Contoh: 1500000"
                disabled={isSubmitting}
                aria-invalid={!!errors.priceMonthly}
                {...register("priceMonthly")}
              />
              {errors.priceMonthly?.message && (
                <FieldError errors={[{ message: errors.priceMonthly.message }]} />
              )}
            </Field>

            {/* Line 3: Jumlah Kamar Kosong */}
            <Field data-invalid={!!errors.availableRooms}>
              <FieldLabel htmlFor="room-available">
                Jumlah Kamar Kosong (Siap Huni)
              </FieldLabel>
              <Input
                id="room-available"
                type="number"
                min="0"
                placeholder="Contoh: 2"
                disabled={isSubmitting}
                aria-invalid={!!errors.availableRooms}
                {...register("availableRooms")}
              />
              {errors.availableRooms?.message && (
                <FieldError errors={[{ message: errors.availableRooms.message }]} />
              )}
            </Field>

            {/* Line 4: Panjang Kamar */}
            <Field data-invalid={!!errors.length}>
              <FieldLabel htmlFor="room-length">
                Panjang Kamar (meter)
              </FieldLabel>
              <Input
                id="room-length"
                type="number"
                step="0.1"
                min="1"
                placeholder="Contoh: 3.5"
                disabled={isSubmitting}
                aria-invalid={!!errors.length}
                {...register("length")}
              />
              {errors.length?.message && (
                <FieldError errors={[{ message: errors.length.message }]} />
              )}
            </Field>

            {/* Line 5: Lebar Kamar */}
            <Field data-invalid={!!errors.width}>
              <FieldLabel htmlFor="room-width">
                Lebar Kamar (meter)
              </FieldLabel>
              <Input
                id="room-width"
                type="number"
                step="0.1"
                min="1"
                placeholder="Contoh: 3.0"
                disabled={isSubmitting}
                aria-invalid={!!errors.width}
                {...register("width")}
              />
              {errors.width?.message && (
                <FieldError errors={[{ message: errors.width.message }]} />
              )}
            </Field>

            {/* Line 6: Deskripsi Singkat */}
            <Field data-invalid={!!errors.description}>
              <FieldLabel htmlFor="room-description">
                Deskripsi Singkat Tipe Kamar
              </FieldLabel>
              <Textarea
                id="room-description"
                rows={3}
                placeholder="Jelaskan keunggulan tipe kamar ini, tata letak, pencahayaan alami, atau fasilitas unik lainnya..."
                disabled={isSubmitting}
                aria-invalid={!!errors.description}
                {...register("description")}
              />
              {errors.description?.message && (
                <FieldError errors={[{ message: errors.description.message }]} />
              )}
            </Field>
          </FieldGroup>
        </CardContent>
      </Card>

      {/* Section 2: Fasilitas Kamar */}
      <Card>
        <CardHeader className="pb-4">
          <div className="flex items-center justify-between">
            <CardTitle className="text-base font-semibold">
              2. Fasilitas di Dalam Kamar
            </CardTitle>
            <Badge variant="secondary" className="text-xs font-normal">
              {facilityIds.length} fasilitas dipilih
            </Badge>
          </div>
          <CardDescription className="text-xs">
            Fasilitas pribadi yang disediakan di dalam setiap unit kamar tipe ini
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
            {availableFacilities.map((facility) => {
              const isChecked = facilityIds.includes(facility.id);
              return (
                <label
                  key={facility.id}
                  className="flex items-center gap-2.5 cursor-pointer select-none rounded-lg border p-2.5 hover:bg-muted/50 transition-colors"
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
        </CardContent>
      </Card>

      {/* Section 3: Galeri Foto Kamar (Style Like Kost Edit) */}
      <Card>
        <CardHeader className="pb-4">
          <div className="flex items-center justify-between">
            <CardTitle className="text-base font-semibold">
              3. Galeri Foto Tipe Kamar
            </CardTitle>
            <Badge variant="secondary" className="text-xs font-normal">
              {images.length} Foto
            </Badge>
          </div>
          <CardDescription className="text-xs">
            Unggah foto sudut kamar, tempat tidur, kamar mandi dalam, dan jendela unit. Foto pertama otomatis menjadi Cover utama.
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          {/* Hidden native multiple file input */}
          <input
            ref={fileInputRef}
            type="file"
            accept="image/jpeg,image/png,image/webp,image/jpg"
            multiple
            onChange={handleFileChange}
            className="hidden"
          />

          {/* List of uploaded photos (Kost Edit style) */}
          {images && images.length > 0 && (
            <div className="flex flex-col gap-3">
              {images.map((img, idx) => {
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
                          src={img.imagePath}
                          alt={img.caption || `Foto kamar ${idx + 1}`}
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
                            placeholder="Contoh: Area Tempat Tidur, Kamar Mandi Dalam, Meja Kerja..."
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
                {images && images.length > 0
                  ? "Tambah Foto Kamar Lainnya"
                  : "Pilih atau Seret Foto-Foto Kamar ke Sini"}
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
        </CardContent>
      </Card>

      {/* Sticky Bottom Actions Bar */}
      <div className="flex items-center justify-end gap-3 pt-2">
        {onCancel && (
          <Button
            type="button"
            variant="outline"
            onClick={onCancel}
            disabled={isSubmitting}
          >
            Batal
          </Button>
        )}
        <Button
          type="submit"
          size="default"
          disabled={isSubmitting}
          className="gap-2"
        >
          <Save className="size-4" />
          <span>
            {isSubmitting
              ? "Menyimpan..."
              : isEditing
              ? "Simpan Perubahan Kamar"
              : "Buat Tipe Kamar"}
          </span>
        </Button>
      </div>
    </form>
  );
}
