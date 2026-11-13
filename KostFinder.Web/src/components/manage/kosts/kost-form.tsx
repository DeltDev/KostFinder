import type { KostType } from "@/api";
import { getApiFacilitiesOptions } from "@/api/@tanstack/react-query.gen";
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
  Form,
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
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
import { Separator } from "@/components/ui/separator";
import { Skeleton } from "@/components/ui/skeleton";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { zodResolver } from "@hookform/resolvers/zod";
import { useQuery } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { cn } from "cn";
import { ImagePlus, Save, Trash2, UploadCloud } from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { KostDraftRestoreDialog } from "./kost-draft-restore-dialog";
import type { KostFormData, KostImageItem, ManageListingStatus } from "./types";

import { FACILITY_CATEGORY_META, KOST_TYPE_OPTIONS } from "@/constants";

const kostImageItemSchema = z.object({
  id: z.string().optional(),
  url: z.string(),
  caption: z.string().optional(),
  displayOrder: z.number(),
});

export const kostFormSchema = z.object({
  name: z.string().min(1, "Nama kost wajib diisi"),
  type: z.enum(["Male", "Female", "Mixed", "Unknown"] as const, {
    message: "Pilih tipe penghuni kost",
  }),
  description: z.string(),
  address: z.string().min(1, "Alamat lengkap wajib diisi"),
  gmapsUrl: z.string().optional(),
  latitude: z.number({ message: "Latitude wajib diisi" }),
  longitude: z.number({ message: "Longitude wajib diisi" }),
  facilityIds: z.array(z.number()),
  facilities: z.array(z.string()).optional(),
  electricityIncluded: z.boolean(),
  waterIncluded: z.boolean(),
  contactName: z.string().min(1, "Nama kontak pengelola wajib diisi"),
  contactNumber: z.string().min(1, "Nomor kontak / WhatsApp wajib diisi"),
  contactWhatsApp: z.string().optional(),
  kostImages: z.array(kostImageItemSchema),
  primaryImage: z.string().optional(),
  images: z.array(z.string()).optional(),
  isOfficialPartner: z.boolean().optional(),
  status: z.custom<ManageListingStatus>(),
  area: z.string().optional(),
  basePriceMonthly: z.number().optional(),
  totalRooms: z.number().optional(),
  availableRooms: z.number().optional(),
});

export type KostFormValues = z.infer<typeof kostFormSchema>;

const DRAFT_STORAGE_KEY = "kost_finder_create_kost_draft";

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
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [isDragging, setIsDragging] = useState(false);
  const [showDraftDialog, setShowDraftDialog] = useState(false);
  const [pendingDraft, setPendingDraft] =
    useState<Partial<KostFormValues> | null>(null);

  const hasPromptedDraftRef = useRef(false);

  const { data: rawFacilityGroups, isLoading: isLoadingFacilities } = useQuery(
    getApiFacilitiesOptions(),
  );

  // Fasilitas dengan kategori "Room" dikhususkan untuk level kamar (upsert room),
  // sehingga diexclude dari form properti kost ini.
  const facilityGroups = rawFacilityGroups?.filter(
    (group) => group.category !== "Room",
  );

  const form = useForm<KostFormValues>({
    resolver: zodResolver(kostFormSchema),
    defaultValues: {
      name: initialData?.name ?? "",
      type: initialData?.type ?? undefined,
      address: initialData?.address ?? "",
      area: initialData?.area ?? "",
      gmapsUrl: initialData?.gmapsUrl ?? "",
      description: initialData?.description ?? "",
      latitude: initialData?.latitude,
      longitude: initialData?.longitude,
      basePriceMonthly: initialData?.basePriceMonthly,
      electricityIncluded: initialData?.electricityIncluded ?? false,
      waterIncluded: initialData?.waterIncluded ?? false,
      totalRooms: initialData?.totalRooms,
      availableRooms: initialData?.availableRooms,
      contactName: initialData?.contactName ?? "",
      contactNumber:
        initialData?.contactNumber ?? initialData?.contactWhatsApp ?? "",
      contactWhatsApp:
        initialData?.contactWhatsApp ?? initialData?.contactNumber ?? "",
      facilityIds: initialData?.facilityIds ?? [],
      facilities: initialData?.facilities ?? [],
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
      status: initialData?.status ?? "Draft",
    },
  });

  useEffect(() => {
    if (initialData) {
      let resolvedFacilityIds = initialData.facilityIds ?? [];
      if (
        resolvedFacilityIds.length === 0 &&
        initialData.facilities &&
        initialData.facilities.length > 0 &&
        facilityGroups
      ) {
        const allFacilities = facilityGroups.flatMap((g) => g.facilities ?? []);
        resolvedFacilityIds = initialData.facilities
          .map((name) => allFacilities.find((f) => f.name === name)?.id)
          .filter((id): id is number => typeof id === "number");
      }

      form.reset({
        name: initialData.name ?? "",
        type: initialData.type ?? undefined,
        address: initialData.address ?? "",
        area: initialData.area ?? "",
        gmapsUrl: initialData.gmapsUrl ?? "",
        description: initialData.description ?? "",
        latitude: initialData.latitude,
        longitude: initialData.longitude,
        basePriceMonthly: initialData.basePriceMonthly,
        electricityIncluded: initialData.electricityIncluded ?? false,
        waterIncluded: initialData.waterIncluded ?? false,
        totalRooms: initialData.totalRooms,
        availableRooms: initialData.availableRooms,
        contactName: initialData.contactName ?? "",
        contactNumber:
          initialData.contactNumber ?? initialData.contactWhatsApp ?? "",
        contactWhatsApp:
          initialData.contactWhatsApp ?? initialData.contactNumber ?? "",
        facilityIds: resolvedFacilityIds,
        facilities: initialData.facilities ?? [],
        primaryImage:
          initialData.primaryImage ??
          (initialData.kostImages && initialData.kostImages.length > 0
            ? initialData.kostImages[0].url
            : initialData.images && initialData.images.length > 0
              ? initialData.images[0]
              : ""),
        images:
          initialData.images ??
          (initialData.kostImages
            ? initialData.kostImages.map((i) => i.url)
            : initialData.primaryImage
              ? [initialData.primaryImage]
              : []),
        kostImages:
          initialData.kostImages ??
          (initialData.images && initialData.images.length > 0
            ? initialData.images.map((url, idx) => ({
                id: `img-${idx}`,
                url,
                caption:
                  idx === 0
                    ? "Foto Utama / Fasad Depan"
                    : `Foto Fasilitas Kost #${idx + 1}`,
                displayOrder: idx,
              }))
            : initialData.primaryImage
              ? [
                  {
                    id: "img-0",
                    url: initialData.primaryImage,
                    caption: "Foto Utama / Fasad Depan",
                    displayOrder: 0,
                  },
                ]
              : []),
        isOfficialPartner: initialData.isOfficialPartner ?? false,
        status: initialData.status ?? "Draft",
      });
    } else if (!isEditing && !hasPromptedDraftRef.current) {
      hasPromptedDraftRef.current = true;
      // Periksa apakah ada draf tersimpan di localStorage saat membuka form pendaftaran
      try {
        const savedDraftJson = localStorage.getItem(DRAFT_STORAGE_KEY);
        if (savedDraftJson) {
          const parsed = JSON.parse(savedDraftJson);
          if (parsed && typeof parsed === "object") {
            const hasMeaningfulContent = Boolean(
              parsed.name ||
              parsed.address ||
              parsed.description ||
              parsed.contactName ||
              parsed.contactNumber ||
              (parsed.facilityIds && parsed.facilityIds.length > 0) ||
              (parsed.kostImages && parsed.kostImages.length > 0),
            );

            if (hasMeaningfulContent) {
              setPendingDraft(parsed);
              setShowDraftDialog(true);
            }
          }
        }
      } catch {
        // Abaikan jika JSON korup atau localStorage tidak dapat diakses
      }
    }
  }, [initialData, facilityGroups, form, isEditing]);

  const handleApplyDraft = () => {
    setShowDraftDialog(false);
    if (pendingDraft) {
      form.reset({
        ...form.getValues(),
        ...pendingDraft,
      });

      if (pendingDraft.type) {
        form.setValue("type", pendingDraft.type, {
          shouldDirty: true,
          shouldValidate: true,
        });
      }

      toast.add({
        title: "Draf Dipulihkan",
        description: "Formulir telah diisi kembali dengan draf tersimpan.",
        type: "success",
      });
    }
  };

  const handleDiscardDraft = () => {
    try {
      localStorage.removeItem(DRAFT_STORAGE_KEY);
    } catch {
      // ignore
    }
    setPendingDraft(null);
    setShowDraftDialog(false);
    toast.add({
      title: "Draf Dibuang",
      description: "Memulai formulir baru yang bersih.",
      type: "info",
    });
  };

  // Simpan form state ke localStorage secara berkala (debounced) khusus mode pembuatan kost
  useEffect(() => {
    if (isEditing) return;

    const subscription = form.watch((values) => {
      // Jangan timpa localStorage jika dialog belum diputuskan
      if (showDraftDialog) return;

      const timer = setTimeout(() => {
        try {
          // Buang data image berukuran besar jika berupa data-url blob lokal agar tidak melebihi kuota 5MB localStorage
          const safeKostImages = (values.kostImages ?? [])
            .filter(
              (img): img is KostImageItem =>
                !!img && typeof img.url === "string",
            )
            .filter((img) => !img.url.startsWith("data:"));

          const draftToSave = {
            ...values,
            kostImages: safeKostImages,
            images: safeKostImages.map((i) => i.url),
            primaryImage:
              typeof values.primaryImage === "string" &&
              !values.primaryImage.startsWith("data:")
                ? values.primaryImage
                : (safeKostImages[0]?.url ?? ""),
          };

          localStorage.setItem(DRAFT_STORAGE_KEY, JSON.stringify(draftToSave));
        } catch {
          // localStorage quota exceeded or restricted
        }
      }, 500);

      return () => clearTimeout(timer);
    });

    return () => subscription.unsubscribe();
  }, [form, isEditing, showDraftDialog]);

  const kostImages = form.watch("kostImages") || [];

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
    const currentList = form.getValues("kostImages") || [];

    validImageFiles.forEach((file, index) => {
      const reader = new FileReader();
      reader.onload = () => {
        if (typeof reader.result === "string") {
          newItems.push({
            id: `img-${Date.now()}-${index}-${Math.random().toString(36).slice(2, 6)}`,
            url: reader.result as string,
            caption: "",
            displayOrder: currentList.length + index,
          });
        }
        loadedCount++;
        if (loadedCount === validImageFiles.length) {
          const updatedKostImages = [...currentList, ...newItems];
          form.setValue("kostImages", updatedKostImages, {
            shouldValidate: true,
            shouldDirty: true,
          });
          form.setValue(
            "images",
            updatedKostImages.map((i) => i.url),
          );
          if (!form.getValues("primaryImage") && updatedKostImages[0]?.url) {
            form.setValue("primaryImage", updatedKostImages[0].url);
          }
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
    const currentList = [...(form.getValues("kostImages") || [])];
    if (index <= 0 || index >= currentList.length) return;
    const [selected] = currentList.splice(index, 1);
    const reordered = [selected, ...currentList].map((item, idx) => ({
      ...item,
      displayOrder: idx,
    }));
    form.setValue("kostImages", reordered, {
      shouldValidate: true,
      shouldDirty: true,
    });
    form.setValue(
      "images",
      reordered.map((i) => i.url),
    );
    form.setValue("primaryImage", reordered[0].url);
    toast.add({
      title: "Foto Utama Diperbarui",
      description: "Foto terpilih kini dijadikan foto utama (cover listing).",
      type: "success",
    });
  };

  const handleRemoveImage = (index: number) => {
    const currentList = (form.getValues("kostImages") || []).filter(
      (_, idx) => idx !== index,
    );
    const reordered = currentList.map((item, idx) => ({
      ...item,
      displayOrder: idx,
    }));
    form.setValue("kostImages", reordered, {
      shouldValidate: true,
      shouldDirty: true,
    });
    form.setValue(
      "images",
      reordered.map((i) => i.url),
    );
    form.setValue("primaryImage", reordered[0]?.url ?? "");
    toast.add({
      title: "Foto Dihapus",
      description: "Foto telah dikeluarkan dari galeri listing kost.",
      type: "success",
    });
  };

  const handleCaptionChange = (index: number, caption: string) => {
    const currentList = [...(form.getValues("kostImages") || [])];
    if (currentList[index]) {
      currentList[index] = { ...currentList[index], caption };
      form.setValue("kostImages", currentList, { shouldDirty: true });
    }
  };

  const handleFormSubmit = (values: KostFormValues) => {
    const images = values.kostImages?.map((i) => i.url) ?? [];
    const primaryImage =
      values.primaryImage || values.kostImages?.[0]?.url || "";

    if (!primaryImage && images.length === 0) {
      toast.add({
        title: "Foto Diperlukan",
        description: "Harap unggah minimal 1 foto untuk properti kost Anda.",
        type: "error",
      });
      return;
    }

    const allFacilities =
      facilityGroups?.flatMap((g) => g.facilities ?? []) ?? [];
    const facilityNames = (values.facilityIds ?? [])
      .map((id) => allFacilities.find((f) => f.id === id)?.name)
      .filter((name): name is string => !!name);

    try {
      localStorage.removeItem(DRAFT_STORAGE_KEY);
    } catch {
      // ignore
    }

    onSubmit({
      ...values,
      primaryImage,
      images,
      facilityIds: values.facilityIds,
      facilities: facilityNames,
    });
  };

  return (
    <>
      <KostDraftRestoreDialog
        open={showDraftDialog}
        onOpenChange={setShowDraftDialog}
        onConfirm={handleApplyDraft}
        onDiscard={handleDiscardDraft}
      />

      <Form {...form}>
        <form
          onSubmit={form.handleSubmit(handleFormSubmit)}
          className={cn(
            "flex flex-col gap-6 max-w-2xl mx-auto w-full",
            className,
          )}
        >
          {/* Page Title Header */}
          <div className="flex flex-col gap-1">
            <h1 className="text-2xl font-bold tracking-tight text-foreground">
              {isEditing ? "Edit Data Kost" : "Daftarkan Kost Baru"}
            </h1>
            <p className="text-sm text-muted-foreground">
              {isEditing
                ? "Perbarui rincian tipe, fasilitas, kontak pemilik, dan galeri foto kost."
                : "Lengkapi rincian properti kost. Kost yang baru dibuat akan disimpan sebagai draf terlebih dahulu."}
            </p>
          </div>

          {/* Section 1: Informasi Properti */}
          <Card>
            <CardHeader>
              <CardTitle>1. Informasi Dasar Kost</CardTitle>
              <CardDescription>
                Nama properti, tipe penghuni, dan deskripsi singkat
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-4">
              <FormField
                control={form.control}
                name="name"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Nama Kost</FormLabel>
                    <FormControl>
                      <Input
                        placeholder="Contoh: Kost Griya Asri Noborejo"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="type"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tipe Penghuni Kost</FormLabel>
                    <Select
                      items={KOST_TYPE_OPTIONS}
                      value={field.value ?? ""}
                      onValueChange={(val) => {
                        if (val) {
                          field.onChange(val);
                        }
                      }}
                    >
                      <FormControl>
                        <SelectTrigger className="w-full">
                          <SelectValue placeholder="Pilih tipe penghuni...">
                            {(value: string | null) =>
                              value && value in KOST_TYPE_OPTIONS
                                ? (KOST_TYPE_OPTIONS[value as KostType] ??
                                  value)
                                : "Pilih tipe penghuni..."
                            }
                          </SelectValue>
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectGroup>
                          {Object.entries(KOST_TYPE_OPTIONS).map(
                            ([val, label]) => (
                              <SelectItem key={val} value={val}>
                                {label}
                              </SelectItem>
                            ),
                          )}
                        </SelectGroup>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="description"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Deskripsi Kost & Lingkungan</FormLabel>
                    <FormControl>
                      <Textarea
                        rows={3}
                        placeholder="Ceritakan kelebihan kost, suasana lingkungan, jarak ke warung makan, dsb..."
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>

          {/* Section 2: Lokasi & Alamat */}
          <Card>
            <CardHeader>
              <CardTitle>2. Lokasi & Alamat Properti</CardTitle>
              <CardDescription>
                Alamat fisik lengkap, tautan Google Maps, serta koordinat GPS
                untuk menghitung jarak ke kantor Formulatrix
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-4">
              <FormField
                control={form.control}
                name="address"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Alamat Lengkap</FormLabel>
                    <FormControl>
                      <Textarea
                        rows={2}
                        placeholder="Contoh: Jl. Soekarno Hatta Gang Melati No. 12, Kelurahan Noborejo, Kec. Argomulyo, Kota Salatiga"
                        {...field}
                      />
                    </FormControl>
                    <FormDescription>
                      Tuliskan nama jalan, nomor rumah, RT/RW, dan patokan
                      sekitar agar mudah dijangkau.
                    </FormDescription>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="gmapsUrl"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tautan Google Maps (gmaps_url)</FormLabel>
                    <FormControl>
                      <Input
                        type="url"
                        placeholder="https://maps.app.goo.gl/... atau https://www.google.com/maps/@..."
                        value={field.value ?? ""}
                        onChange={(e) => {
                          const url = e.target.value;
                          field.onChange(url);
                          const coords = extractCoordsFromGmapsUrl(url);
                          if (coords) {
                            form.setValue("latitude", coords.lat, {
                              shouldValidate: true,
                              shouldDirty: true,
                            });
                            form.setValue("longitude", coords.lng, {
                              shouldValidate: true,
                              shouldDirty: true,
                            });
                            toast.add({
                              title: "Koordinat Berhasil Diekstrak",
                              description: `Latitude (${coords.lat}) & Longitude (${coords.lng}) terisi otomatis dari URL Google Maps.`,
                              type: "success",
                            });
                          }
                        }}
                      />
                    </FormControl>
                    <FormDescription>
                      Tempel tautan Google Maps kost Anda. Koordinat latitude &
                      longitude akan diekstrak otomatis jika tersedia.
                    </FormDescription>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <FormField
                  control={form.control}
                  name="latitude"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Latitude</FormLabel>
                      <FormControl>
                        <Input
                          type="number"
                          step="any"
                          placeholder="-7.3475"
                          value={field.value ?? ""}
                          onChange={(e) =>
                            field.onChange(
                              e.target.value === ""
                                ? undefined
                                : parseFloat(e.target.value),
                            )
                          }
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <FormField
                  control={form.control}
                  name="longitude"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Longitude</FormLabel>
                      <FormControl>
                        <Input
                          type="number"
                          step="any"
                          placeholder="110.5192"
                          value={field.value ?? ""}
                          onChange={(e) =>
                            field.onChange(
                              e.target.value === ""
                                ? undefined
                                : parseFloat(e.target.value),
                            )
                          }
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>
            </CardContent>
          </Card>

          {/* Section 3: Fasilitas & Kebijakan */}
          <Card>
            <CardHeader>
              <CardTitle>3. Fasilitas & Kebijakan Kost</CardTitle>
              <CardDescription>
                Pilih fasilitas dan ketentuan sewa yang disediakan,
                dikelompokkan berdasarkan kategori master data
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-6">
              <FormField
                control={form.control}
                name="facilityIds"
                render={({ field }) => (
                  <div className="flex flex-col gap-6">
                    {isLoadingFacilities ? (
                      <div className="flex flex-col gap-4">
                        <Skeleton className="h-5 w-40" />
                        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                          <Skeleton className="h-12 w-full" />
                          <Skeleton className="h-12 w-full" />
                          <Skeleton className="h-12 w-full" />
                          <Skeleton className="h-12 w-full" />
                        </div>
                      </div>
                    ) : !facilityGroups || facilityGroups.length === 0 ? (
                      <p className="text-sm text-muted-foreground">
                        Tidak ada data fasilitas yang tersedia dari server.
                      </p>
                    ) : (
                      facilityGroups.map((group, groupIdx) => {
                        const categoryKey = group.category ?? "";
                        const meta = FACILITY_CATEGORY_META[categoryKey] ?? {
                          title: `Fasilitas ${categoryKey}`,
                          subtitle: `Daftar fasilitas untuk kategori ${categoryKey}`,
                        };
                        const facilities = group.facilities ?? [];
                        if (facilities.length === 0) return null;

                        return (
                          <div
                            key={categoryKey || groupIdx}
                            className="flex flex-col gap-3"
                          >
                            {groupIdx > 0 && <Separator className="mb-3" />}
                            <div className="flex flex-col gap-0.5">
                              <Label className="text-sm font-semibold">
                                {meta.title}
                              </Label>
                              <span className="text-sm text-muted-foreground">
                                {meta.subtitle}
                              </span>
                            </div>

                            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                              {facilities.map((facility) => {
                                if (typeof facility.id !== "number")
                                  return null;
                                const facilityId = facility.id;
                                const isChecked =
                                  field.value?.includes(facilityId);

                                return (
                                  <div
                                    key={facilityId}
                                    className={cn(
                                      "flex items-center gap-3 rounded-lg border p-3 cursor-pointer transition-colors",
                                      isChecked
                                        ? "border-primary bg-primary/5 font-medium"
                                        : "hover:bg-muted/50",
                                    )}
                                    onClick={() => {
                                      const current = field.value ?? [];
                                      const next = isChecked
                                        ? current.filter(
                                            (id) => id !== facilityId,
                                          )
                                        : [...current, facilityId];
                                      field.onChange(next);
                                    }}
                                  >
                                    <Checkbox
                                      checked={isChecked}
                                      onCheckedChange={(checked) => {
                                        const current = field.value ?? [];
                                        const next = checked
                                          ? [...current, facilityId]
                                          : current.filter(
                                              (id) => id !== facilityId,
                                            );
                                        field.onChange(next);
                                      }}
                                    />
                                    <span className="text-sm">
                                      {facility.name}
                                    </span>
                                  </div>
                                );
                              })}
                            </div>
                          </div>
                        );
                      })
                    )}
                    <FormMessage />
                  </div>
                )}
              />
            </CardContent>
          </Card>

          {/* Section 4: Kontak Pengelola */}
          <Card>
            <CardHeader>
              <CardTitle>4. Kontak Pengelola</CardTitle>
              <CardDescription>
                Narahubung pengelola yang dapat dihubungi oleh calon penyewa
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-4">
              <FormField
                control={form.control}
                name="contactName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Nama Kontak Pengelola</FormLabel>
                    <FormControl>
                      <Input
                        placeholder="Contoh: Budi Santoso / Ibu Siti"
                        {...field}
                      />
                    </FormControl>
                    <FormDescription>
                      Nama pemilik atau penjaga kost yang bertindak sebagai
                      narahubung calon penyewa.
                    </FormDescription>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="contactNumber"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Nomor WhatsApp / Kontak Aktif</FormLabel>
                    <FormControl>
                      <Input
                        type="tel"
                        placeholder="Contoh: 081234567890"
                        value={field.value}
                        onChange={(e) => {
                          const val = e.target.value;
                          field.onChange(val);
                          form.setValue("contactWhatsApp", val);
                        }}
                      />
                    </FormControl>
                    <FormDescription>
                      Nomor WhatsApp aktif untuk menerima pesan obrolan langsung
                      dari tombol WhatsApp di kartu kost.
                    </FormDescription>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>

          {/* Section 5: Galeri Foto Properti Kost */}
          <Card>
            <CardHeader>
              <CardTitle>5. Galeri Foto Properti Kost</CardTitle>
              <CardDescription>
                Unggah foto tampak depan, lingkungan, serta fasilitas umum kost
              </CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col gap-4">
              {/* Upload Galeri Foto Kost (KostImages) */}
              <div className="flex flex-col gap-3">
                <div className="flex flex-col gap-0.5">
                  <FormLabel>
                    Foto Properti Kost <span className="text-destructive">*</span>
                  </FormLabel>
                  <FormDescription>
                    Unggah beberapa foto kamar tidur, kamar mandi, fasad depan,
                    dan fasilitas bersama. Foto pertama otomatis menjadi Cover
                    utama.
                  </FormDescription>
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
                {kostImages.length > 0 && (
                  <div className="flex flex-col gap-3">
                    {kostImages.map((img, idx) => {
                      const isPrimary = idx === 0;
                      return (
                        <div
                          key={img.id ?? idx}
                          className={cn(
                            "flex flex-col gap-3 rounded-xl border p-3 transition-colors",
                            isPrimary
                              ? "border-primary/50 bg-primary/5"
                              : "border-border bg-card",
                          )}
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
                                <Badge className="absolute top-1.5 left-1.5 text-[10px]">
                                  Foto Utama (Cover)
                                </Badge>
                              )}
                            </div>

                            {/* Details & Actions */}
                            <div className="flex flex-col justify-between gap-2.5 flex-1">
                              <div className="flex flex-col gap-1.5">
                                <Label>
                                  Keterangan / Caption Foto #{idx + 1}
                                </Label>
                                <Input
                                  value={img.caption ?? ""}
                                  onChange={(e) =>
                                    handleCaptionChange(idx, e.target.value)
                                  }
                                  placeholder="Contoh: Tampak Luar Fasad Depan, Kamar Tidur, Kamar Mandi..."
                                />
                              </div>

                              <div className="flex items-center gap-2 self-start">
                                {!isPrimary && (
                                  <Button
                                    type="button"
                                    size="sm"
                                    variant="outline"
                                    onClick={() => handleSetPrimaryImage(idx)}
                                  >
                                    Jadikan Foto Utama
                                  </Button>
                                )}
                                <Button
                                  type="button"
                                  size="sm"
                                  variant="ghost"
                                  onClick={() => handleRemoveImage(idx)}
                                  className="text-destructive hover:bg-destructive/10 hover:text-destructive"
                                >
                                  <Trash2 data-icon="inline-start" />
                                  Hapus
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
                  className={cn(
                    "flex flex-col items-center justify-center gap-2.5 p-6 rounded-xl border-2 border-dashed cursor-pointer transition-colors",
                    isDragging
                      ? "border-primary bg-primary/10"
                      : "border-border hover:border-primary/50 hover:bg-muted/40",
                  )}
                >
                  <div className="flex size-10 items-center justify-center rounded-full bg-primary/10 text-primary">
                    <ImagePlus className="size-5" />
                  </div>
                  <div className="flex flex-col items-center text-center gap-0.5">
                    <span className="text-sm font-semibold text-foreground">
                      {kostImages.length > 0
                        ? "Tambah Foto Kost Lainnya"
                        : "Pilih atau Seret Foto-Foto Kost ke Sini"}
                    </span>
                    <span className="text-xs text-muted-foreground">
                      Bisa memilih beberapa foto sekaligus (JPG, PNG, atau WEBP,
                      maks 5MB per file)
                    </span>
                  </div>
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    className="pointer-events-none mt-1"
                  >
                    <UploadCloud data-icon="inline-start" />
                    Pilih File dari Komputer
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
            <Button type="submit">
              <Save data-icon="inline-start" />
              {isEditing ? "Simpan Perubahan Kost" : "Simpan Sebagai Draf"}
            </Button>
          </div>
        </form>
      </Form>
    </>
  );
}
