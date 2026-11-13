import { getApiFacilitiesOptions } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Form } from "@/components/ui/form";
import { toast } from "@/components/ui/toast";
import { zodResolver } from "@hookform/resolvers/zod";
import { useQuery } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { cn } from "cn";
import { Save } from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import {
  KostBasicInfoCard,
  KostContactCard,
  KostFacilitiesCard,
  KostGalleryCard,
  KostLocationCard,
} from "./form";
import { KostDraftRestoreDialog } from "./kost-draft-restore-dialog";
import type { KostFormData, KostImageItem, ManageListingStatus } from "./types";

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
    localStorage.removeItem(DRAFT_STORAGE_KEY);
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

    localStorage.removeItem(DRAFT_STORAGE_KEY);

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

          {/* Section 1: Informasi Dasar */}
          <KostBasicInfoCard />

          {/* Section 2: Lokasi & Alamat */}
          <KostLocationCard />

          {/* Section 3: Fasilitas & Kebijakan */}
          <KostFacilitiesCard
            facilityGroups={facilityGroups}
            isLoadingFacilities={isLoadingFacilities}
          />

          {/* Section 4: Kontak Pengelola */}
          <KostContactCard />

          {/* Section 5: Galeri Foto Properti Kost */}
          <KostGalleryCard />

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
