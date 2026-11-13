import {
  getApiFacilitiesOptions,
  getApiKostsByIdQueryKey,
  getApiKostsQueryKey,
  getApiRoomsByIdQueryKey,
  postApiImagesRoomsMutation,
  postApiRoomsMutation,
  putApiRoomsByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type {
  CreateRoomImageDto,
  FacilityDto,
  RoomDetailResponseDto,
} from "@/api/types.gen";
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
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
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
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import {
  History,
  ImagePlus,
  Loader2,
  Save,
  Trash2,
  UploadCloud,
} from "lucide-react";
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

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
    .max(1000, "Deskripsi maksimal 1000 karakter."),
});

type RoomFormValues = z.infer<typeof roomFormSchema>;

interface RoomDraft {
  values: RoomFormValues;
  facilityIds: number[];
  images: CreateRoomImageDto[];
  savedAt: number;
}

const ROOM_DRAFT_PREFIX = "kostfinder:room-draft";

function getRoomDraftKey(kostId: string, roomId?: string) {
  return `${ROOM_DRAFT_PREFIX}:${kostId}:${roomId ?? "new"}`;
}

function readRoomDraft(key: string): RoomDraft | null {
  if (typeof window === "undefined") return null;

  try {
    const raw = window.sessionStorage.getItem(key);
    if (!raw) return null;

    const parsed = JSON.parse(raw) as Partial<RoomDraft> | null;
    if (!parsed?.values || typeof parsed.values !== "object") return null;

    return {
      values: parsed.values,
      facilityIds: Array.isArray(parsed.facilityIds) ? parsed.facilityIds : [],
      images: Array.isArray(parsed.images) ? parsed.images : [],
      savedAt: typeof parsed.savedAt === "number" ? parsed.savedAt : 0,
    };
  } catch {
    return null;
  }
}

function writeRoomDraft(key: string, draft: RoomDraft) {
  if (typeof window === "undefined") return;

  try {
    window.sessionStorage.setItem(key, JSON.stringify(draft));
  } catch {
    // Storage can be unavailable (private mode/quota); the form still works without a draft.
  }
}

function clearRoomDraft(key: string) {
  if (typeof window === "undefined") return;

  try {
    window.sessionStorage.removeItem(key);
  } catch {
    // Ignore storage failures.
  }
}

function formatDraftTime(timestamp?: number) {
  if (!timestamp) return "-";

  return new Intl.DateTimeFormat("id-ID", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(timestamp));
}

function toRoomFormValues(data?: RoomDetailResponseDto | null) {
  return {
    name: data?.name ?? "",
    priceMonthly: data?.priceMonthly != null ? String(data.priceMonthly) : "",
    availableRooms: data?.availableRooms != null ? String(data.availableRooms) : "1",
    length: data?.length != null ? String(data.length) : "",
    width: data?.width != null ? String(data.width) : "",
    description: data?.description ?? "",
  };
}

function toRoomImages(data?: RoomDetailResponseDto | null): CreateRoomImageDto[] {
  return (data?.images ?? []).map((img, idx) => ({
    imagePath: img.imagePath,
    thumbnailPath:
      img.thumbnailPath ||
      (img.imagePath ? img.imagePath.replace(/\.webp$/i, "_thumb.webp") : ""),
    caption: img.caption ?? "",
    displayOrder: img.displayOrder ?? idx,
  }));
}

function toRoomFacilityIds(data?: RoomDetailResponseDto | null) {
  return (data?.facilities ?? [])
    .map((f) => f.id)
    .filter((id): id is number => id != null);
}

export interface RoomFormProps {
  kostId: string;
  roomId?: string;
  initialData?: RoomDetailResponseDto | null;
  kostName?: string;
  availableFacilities?: FacilityDto[];
  onCancel?: () => void;
}

export function RoomForm({
  roomId,
  kostId,
  initialData,
  kostName,
  availableFacilities,
  onCancel,
}: RoomFormProps) {
  const isEditing = Boolean(roomId);
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);
  const [isUploadingImages, setIsUploadingImages] = useState(false);

  const draftKey = useMemo(() => getRoomDraftKey(kostId, roomId), [kostId, roomId]);
  const [pendingDraft, setPendingDraft] = useState<RoomDraft | null>(null);
  const [isDraftPromptOpen, setIsDraftPromptOpen] = useState(false);
  // Drafts are only written once the restore prompt is resolved, so the form
  // never overwrites a stored draft with untouched default values.
  const canPersistDraftRef = useRef(false);

  // Fetch facilities if not provided by parent
  const facilitiesQuery = useQuery({
    ...getApiFacilitiesOptions(),
    enabled: !availableFacilities || availableFacilities.length === 0,
  });

  const facilities = useMemo(() => {
    if (availableFacilities && availableFacilities.length > 0) {
      return availableFacilities;
    }
    const group = facilitiesQuery.data?.find(
      (g) => g.category?.toLowerCase() === "room"
    );
    if (group?.facilities && group.facilities.length > 0) {
      return group.facilities;
    }
    return [];
  }, [availableFacilities, facilitiesQuery.data]);

  const [facilityIds, setFacilityIds] = useState<number[]>(
    initialData?.facilities && initialData.facilities.length > 0
      ? (initialData.facilities.map((f) => f.id).filter((id): id is number => id != null))
      : [1, 2]
  );
  const [images, setImages] = useState<CreateRoomImageDto[]>(
    (initialData?.images ?? []).map((img, idx) => ({
      imagePath: img.imagePath,
      thumbnailPath:
        img.thumbnailPath ||
        (img.imagePath ? img.imagePath.replace(/\.webp$/i, "_thumb.webp") : ""),
      caption: img.caption ?? "",
      displayOrder: img.displayOrder ?? idx,
    }))
  );

  const {
    register,
    handleSubmit,
    reset,
    getValues,
    watch,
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

  // Apply server data once per room, so a background refetch cannot wipe the
  // user's in-progress edits (or a restored draft).
  const initialDataAppliedRef = useRef<string | null>(null);
  useEffect(() => {
    if (!initialData) return;

    const appliedKey = initialData.id ?? roomId ?? "new";
    if (initialDataAppliedRef.current === appliedKey) return;

    initialDataAppliedRef.current = appliedKey;
    reset(toRoomFormValues(initialData));
    setFacilityIds(toRoomFacilityIds(initialData));
    setImages(toRoomImages(initialData));
  }, [initialData, reset, roomId]);

  // Detect an unsaved draft left behind by a refresh/navigation and offer to resume it.
  useEffect(() => {
    const draft = readRoomDraft(draftKey);
    if (draft) {
      setPendingDraft(draft);
      setIsDraftPromptOpen(true);
      return;
    }

    canPersistDraftRef.current = true;
  }, [draftKey]);

  // Keep the draft across refresh/reconnect, but drop it when the user leaves
  // this form for another route in the same tab.
  const isPageUnloadingRef = useRef(false);
  useEffect(() => {
    const markPageUnloading = () => {
      isPageUnloadingRef.current = true;
    };

    window.addEventListener("beforeunload", markPageUnloading);
    window.addEventListener("pagehide", markPageUnloading);

    return () => {
      window.removeEventListener("beforeunload", markPageUnloading);
      window.removeEventListener("pagehide", markPageUnloading);

      if (!isPageUnloadingRef.current) {
        clearRoomDraft(draftKey);
      }
    };
  }, [draftKey]);

  const handleContinueDraft = () => {
    if (pendingDraft) {
      reset(pendingDraft.values);
      setFacilityIds(pendingDraft.facilityIds);
      setImages(pendingDraft.images);
    }

    canPersistDraftRef.current = true;
    setPendingDraft(null);
    setIsDraftPromptOpen(false);
  };

  const handleDiscardDraft = () => {
    clearRoomDraft(draftKey);
    canPersistDraftRef.current = true;
    setPendingDraft(null);
    setIsDraftPromptOpen(false);
  };

  const persistDraft = useCallback(() => {
    if (!canPersistDraftRef.current) return;

    writeRoomDraft(draftKey, {
      values: getValues(),
      facilityIds,
      images,
      savedAt: Date.now(),
    });
  }, [draftKey, getValues, facilityIds, images]);

  // Persist on every field change.
  useEffect(() => {
    const subscription = watch(() => persistDraft());
    return () => subscription.unsubscribe();
  }, [watch, persistDraft]);

  // Persist on image/facility changes (they live outside react-hook-form).
  const isDraftEffectMountedRef = useRef(false);
  useEffect(() => {
    if (!isDraftEffectMountedRef.current) {
      isDraftEffectMountedRef.current = true;
      return;
    }

    persistDraft();
  }, [facilityIds, images, persistDraft]);

  // Mutation: Upload room image to /api/images/rooms
  const uploadImageMutation = useMutation({
    ...postApiImagesRoomsMutation(),
  });

  // Mutation: Create new room tier
  const createRoomMutation = useMutation({
    ...postApiRoomsMutation(),
    onSuccess: (data, variables) => {
      clearRoomDraft(draftKey);
      canPersistDraftRef.current = false;

      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });

      toast.add({
        title: "Tipe Kamar Ditambahkan",
        description: `Tipe kamar "${data.name ?? variables.body?.name ?? ""}" berhasil didaftarkan.`,
        type: "success",
      });

      navigate({
        to: "/manage/kosts/$kostId/rooms",
        params: { kostId },
      });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menambahkan Tipe Kamar",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menambahkan tipe kamar baru."
        ),
        type: "error",
      });
    },
  });

  // Mutation: Update room tier details
  const updateRoomMutation = useMutation({
    ...putApiRoomsByIdMutation(),
    onSuccess: (data, variables) => {
      clearRoomDraft(draftKey);
      canPersistDraftRef.current = false;

      if (roomId) {
        queryClient.invalidateQueries({
          queryKey: getApiRoomsByIdQueryKey({ path: { id: roomId } }),
        });
      }
      queryClient.invalidateQueries({
        queryKey: getApiKostsByIdQueryKey({ path: { id: kostId } }),
      });
      queryClient.invalidateQueries({
        queryKey: getApiKostsQueryKey(),
      });

      toast.add({
        title: "Perubahan Disimpan",
        description: `Data tipe kamar "${data.name ?? variables.body?.name ?? ""}" berhasil diperbarui.`,
        type: "success",
      });

      navigate({
        to: "/manage/kosts/$kostId/rooms",
        params: { kostId },
      });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menyimpan Perubahan",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menyimpan perubahan tipe kamar."
        ),
        type: "error",
      });
    },
  });

  const isPending = isEditing ? updateRoomMutation.isPending : createRoomMutation.isPending;

  const handleCancelClick = () => {
    // Explicit cancel discards the draft instead of prompting for it later.
    clearRoomDraft(draftKey);
    canPersistDraftRef.current = false;
    onCancel?.();
  };

  const handleToggleFacility = (id: number) => {
    setFacilityIds((prev) =>
      prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id]
    );
  };

  const handleFiles = async (fileList: FileList) => {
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

    const oversizedFiles = validFiles.filter(
      (file) => file.size > 5 * 1024 * 1024
    );
    if (oversizedFiles.length > 0) {
      toast.add({
        title: "Ukuran File Terlalu Besar",
        description: "Setiap file foto kamar maksimal berukuran 5MB.",
        type: "error",
      });
      return;
    }

    setIsUploadingImages(true);
    try {
      const uploadPromises = validFiles.map(async (file, idx) => {
        const res = await uploadImageMutation.mutateAsync({
          body: { file },
        });
        return {
          imagePath: res.url ?? "",
          thumbnailPath: res.thumbnailUrl ?? res.url ?? "",
          caption: "",
          displayOrder: images.length + idx,
        };
      });

      const newItems = await Promise.all(uploadPromises);
      setImages((prev) => {
        const updated = [...prev, ...newItems].map((item, idx) => ({
          ...item,
          displayOrder: idx,
        }));
        return updated;
      });

      toast.add({
        title: "Foto Berhasil Ditambahkan",
        description: `${newItems.length} foto berhasil diunggah ke server.`,
        type: "success",
      });
    } catch (err) {
      toast.add({
        title: "Gagal Mengunggah Foto",
        description: getErrorMessage(
          err,
          "Terjadi kesalahan saat mengunggah foto ke server."
        ),
        type: "error",
      });
    } finally {
      setIsUploadingImages(false);
    }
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
    const sanitizedImages: CreateRoomImageDto[] = images
      .filter((img) => Boolean(img.imagePath && img.imagePath.trim()))
      .map((img, idx) => {
        const cleanImagePath = (img.imagePath ?? "").trim();
        const cleanThumbnailPath = (
          img.thumbnailPath || cleanImagePath.replace(/\.webp$/i, "_thumb.webp")
        ).trim();
        return {
          imagePath: cleanImagePath,
          thumbnailPath: cleanThumbnailPath,
          caption: (img.caption ?? "").trim(),
          displayOrder: idx,
        };
      });

    if (isEditing && roomId) {
      updateRoomMutation.mutate({
        path: { id: roomId },
        body: {
          name: values.name.trim(),
          availableRooms: Number(values.availableRooms),
          priceMonthly: Number(values.priceMonthly),
          length: values.length ? parseFloat(values.length) : null,
          width: values.width ? parseFloat(values.width) : null,
          description: values.description.trim(),
          facilityIds,
          images: sanitizedImages,
        },
      });
    } else {
      createRoomMutation.mutate({
        body: {
          kostId,
          name: values.name.trim(),
          availableRooms: Number(values.availableRooms),
          priceMonthly: Number(values.priceMonthly),
          length: values.length ? parseFloat(values.length) : null,
          width: values.width ? parseFloat(values.width) : null,
          description: values.description.trim(),
          facilityIds,
          images: sanitizedImages,
        },
      });
    }
  };

  return (
    <form
      onSubmit={handleSubmit(onFormSubmit)}
      noValidate
      className="flex flex-col gap-6 max-w-2xl mx-auto w-full"
    >
      {/* Header Info */}
      <div className="flex flex-col gap-1">
        <div className="flex items-center gap-2">
          <h1 className="text-2xl font-bold tracking-tight text-foreground">
            {isEditing ? "Ubah Tipe Kamar" : "Tambah Tipe Kamar Baru"}
          </h1>
          {kostName && (
            <Badge variant="outline" className="text-xs">
              {kostName}
            </Badge>
          )}
        </div>
        <p className="text-xs text-muted-foreground">
          {isEditing
            ? "Perbarui spesifikasi, tarif bulanan, ketersediaan unit, fasilitas dalam kamar, dan galeri foto."
            : "Lengkapi rincian nama tipe, tarif bulanan, ketersediaan unit, fasilitas dalam kamar, dan galeri foto."}
        </p>
      </div>

      {/* Section 1: Informasi Dasar */}
      <Card>
        <CardHeader className="pb-4">
          <CardTitle className="text-base font-semibold">
            1. Informasi Dasar &amp; Tarif
          </CardTitle>
          <CardDescription className="text-xs">
            Atur nama varian kamar, ketersediaan kamar kosong, dimensi kamar, dan harga sewa bulanan
          </CardDescription>
        </CardHeader>
        <CardContent>
          <FieldGroup className="gap-5">
            {/* Field 1: Nama Tipe Kamar */}
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="room-name">Nama Tipe Kamar</FieldLabel>
              <Input
                id="room-name"
                placeholder="Contoh: Standard Room, Deluxe AC, VIP King Size..."
                disabled={isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            {/* Field 2: Tarif Sewa Per Bulan */}
            <Field data-invalid={!!errors.priceMonthly}>
              <FieldLabel htmlFor="room-price-monthly">
                Tarif Sewa Per Bulan (Rp)
              </FieldLabel>
              <Input
                id="room-price-monthly"
                type="number"
                placeholder="Contoh: 1250000"
                disabled={isPending}
                aria-invalid={!!errors.priceMonthly}
                {...register("priceMonthly")}
              />
              {errors.priceMonthly?.message && (
                <FieldError errors={[{ message: errors.priceMonthly.message }]} />
              )}
            </Field>

            {/* Field 3: Jumlah Kamar Tersedia */}
            <Field data-invalid={!!errors.availableRooms}>
              <FieldLabel htmlFor="room-available-rooms">
                Jumlah Kamar Tersedia (Siap Huni)
              </FieldLabel>
              <Input
                id="room-available-rooms"
                type="number"
                placeholder="Contoh: 3"
                disabled={isPending}
                aria-invalid={!!errors.availableRooms}
                {...register("availableRooms")}
              />
              {errors.availableRooms?.message && (
                <FieldError errors={[{ message: errors.availableRooms.message }]} />
              )}
            </Field>

            {/* Field 4: Panjang Kamar */}
            <Field data-invalid={!!errors.length}>
              <FieldLabel htmlFor="room-length">Panjang Kamar (meter)</FieldLabel>
              <Input
                id="room-length"
                step="0.1"
                placeholder="Contoh: 3.5"
                disabled={isPending}
                aria-invalid={!!errors.length}
                {...register("length")}
              />
              {errors.length?.message && (
                <FieldError errors={[{ message: errors.length.message }]} />
              )}
            </Field>

            {/* Field 5: Lebar Kamar */}
            <Field data-invalid={!!errors.width}>
              <FieldLabel htmlFor="room-width">Lebar Kamar (meter)</FieldLabel>
              <Input
                id="room-width"
                step="0.1"
                placeholder="Contoh: 3.0"
                disabled={isPending}
                aria-invalid={!!errors.width}
                {...register("width")}
              />
              {errors.width?.message && (
                <FieldError errors={[{ message: errors.width.message }]} />
              )}
            </Field>

            {/* Field 6: Deskripsi Tipe Kamar */}
            <Field data-invalid={!!errors.description}>
              <FieldLabel htmlFor="room-description">
                Deskripsi &amp; Keunggulan Kamar (Opsional)
              </FieldLabel>
              <Textarea
                id="room-description"
                rows={3}
                placeholder="Jelaskan keunggulan tipe kamar ini, tata letak, pencahayaan alami, atau fasilitas unik lainnya..."
                disabled={isPending}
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
            {facilities.map((facility) => {
              if (facility.id == null) return null;
              const isChecked = facilityIds.includes(facility.id);
              return (
                <label
                  key={facility.id}
                  className="flex items-center gap-2.5 cursor-pointer select-none rounded-lg border p-2.5 hover:bg-muted/50 transition-colors"
                >
                  <Checkbox
                    checked={isChecked}
                    onCheckedChange={() => handleToggleFacility(facility.id!)}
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

      {/* Section 3: Galeri Foto Kamar */}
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
          <input
            ref={fileInputRef}
            type="file"
            accept="image/jpeg,image/png,image/webp,image/jpg"
            multiple
            onChange={handleFileChange}
            className="hidden"
          />

          {images && images.length > 0 && (
            <div className="flex flex-col gap-3">
              {images.map((img, idx) => {
                const isPrimary = idx === 0;
                return (
                  <div
                    key={idx}
                    className={`flex flex-col gap-3 rounded-xl border p-3 transition-all ${
                      isPrimary
                        ? "border-primary/50 bg-primary/5"
                        : "border-border bg-card"
                    }`}
                  >
                    <div className="flex flex-col sm:flex-row gap-3">
                      <div className="relative aspect-video sm:w-44 sm:h-28 rounded-lg overflow-hidden border shrink-0 bg-muted">
                        <img
                          src={img.imagePath ?? ""}
                          alt={img.caption || `Foto kamar ${idx + 1}`}
                          className="w-full h-full object-cover"
                        />
                        {isPrimary && (
                          <div className="absolute top-1.5 left-1.5 bg-primary text-primary-foreground text-[10px] font-semibold px-2 py-0.5 rounded shadow-xs">
                            Foto Utama (Cover)
                          </div>
                        )}
                      </div>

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

          <div
            onClick={() => {
              if (!isUploadingImages) {
                fileInputRef.current?.click();
              }
            }}
            onDragOver={(e) => {
              e.preventDefault();
              if (!isUploadingImages) setIsDragging(true);
            }}
            onDragLeave={() => setIsDragging(false)}
            onDrop={(e) => {
              if (!isUploadingImages) handleDrop(e);
            }}
            className={`flex flex-col items-center justify-center gap-2.5 p-6 rounded-xl border-2 border-dashed transition-all ${
              isUploadingImages
                ? "border-muted bg-muted/20 cursor-wait opacity-80"
                : isDragging
                ? "border-primary bg-primary/10 scale-[0.99] cursor-pointer"
                : "border-border hover:border-primary/50 hover:bg-muted/40 cursor-pointer"
            }`}
          >
            {isUploadingImages ? (
              <div className="flex flex-col items-center justify-center gap-2 py-2">
                <Loader2 className="size-8 animate-spin text-primary" />
                <span className="text-xs font-semibold text-foreground">
                  Sedang mengunggah foto ke server...
                </span>
                <span className="text-[11px] text-muted-foreground">
                  Mohon tunggu beberapa saat
                </span>
              </div>
            ) : (
              <>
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
              </>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Sticky Bottom Actions Bar */}
      <div className="flex items-center justify-end gap-3 pt-2">
        {onCancel && (
          <Button
            type="button"
            variant="outline"
            onClick={handleCancelClick}
            disabled={isPending || isUploadingImages}
          >
            Batal
          </Button>
        )}
        <Button
          type="submit"
          size="default"
          disabled={isPending || isUploadingImages}
          className="gap-2"
        >
          {isPending ? (
            <>
              <Loader2 className="size-4 animate-spin" />
              <span>Menyimpan...</span>
            </>
          ) : (
            <>
              <Save className="size-4" />
              <span>{isEditing ? "Simpan Perubahan Kamar" : "Daftarkan Tipe Kamar"}</span>
            </>
          )}
        </Button>
      </div>

      {/* Unsaved draft recovery prompt (shown after a refresh/navigation) */}
      <Dialog open={isDraftPromptOpen} onOpenChange={() => {}}>
        <DialogContent className="max-w-md" showCloseButton={false}>
          <DialogHeader>
            <div className="flex items-center gap-3">
              <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary shrink-0">
                <History className="size-5" />
              </div>
              <div>
                <DialogTitle className="text-base font-semibold">
                  Lanjutkan Draf Kamar?
                </DialogTitle>
                <DialogDescription className="text-xs text-muted-foreground mt-0.5">
                  Ada perubahan tipe kamar yang belum tersimpan
                </DialogDescription>
              </div>
            </div>
          </DialogHeader>

          <div className="flex flex-col gap-2 py-2 text-xs">
            <p className="text-foreground leading-relaxed">
              Kami menemukan draf isian tipe kamar yang belum tersimpan. Draf
              terakhir diperbarui{" "}
              <span className="font-semibold text-foreground">
                {formatDraftTime(pendingDraft?.savedAt)}
              </span>
              .
            </p>
            <p className="text-muted-foreground leading-relaxed">
              Pilih <strong className="text-foreground">Lanjutkan Draf</strong>{" "}
              untuk melanjutkan isian sebelumnya, atau{" "}
              <strong className="text-foreground">Mulai Baru</strong> untuk
              mengabaikannya.
            </p>
          </div>

          <DialogFooter className="gap-2 sm:gap-0">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={handleDiscardDraft}
            >
              Mulai Baru
            </Button>
            <Button
              type="button"
              size="sm"
              className="gap-2"
              onClick={handleContinueDraft}
            >
              <History className="size-3.5" />
              <span>Lanjutkan Draf</span>
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </form>
  );
}
