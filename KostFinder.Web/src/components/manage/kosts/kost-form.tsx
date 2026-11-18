import {
  getApiFacilitiesAllOptions,
  getApiKostsByIdQueryKey,
  getApiKostsManageQueryKey,
  getApiKostsManageSummaryQueryKey,
  getApiKostsQueryKey,
  postApiKostsMutation,
  putApiKostsByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { FacilityDto } from "@/api/types.gen";
import { Button } from "@/components/ui/button";
import { Form } from "@/components/ui/form";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { cn } from "cn";
import { Loader2, Save } from "lucide-react";
import { useEffect, useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import {
  clearKostDraft,
  hasMeaningfulKostDraft,
  readKostDraft,
  saveKostDraft,
} from "@/lib/kost-draft";
import { kostFormSchema, type KostFormValues } from "./kost-form.schema";
import {
  KostBasicInfoCard,
  KostContactCard,
  KostFacilitiesCard,
  KostGalleryCard,
  KostLocationCard,
} from "./form";
import { KostDraftRestoreDialog } from "./kost-draft-restore-dialog";
import type { KostFormData } from "./types";

export { kostFormSchema } from "./kost-form.schema";
export type { KostFormValues } from "./kost-form.schema";

export interface KostFormProps {
  kostId?: string;
  initialData?: Partial<KostFormData>;
  isEditing?: boolean;
  className?: string;
}

export function KostForm({
  kostId,
  initialData,
  isEditing = false,
  className,
}: KostFormProps) {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [showDraftDialog, setShowDraftDialog] = useState(false);
  const [pendingDraft, setPendingDraft] =
    useState<Partial<KostFormValues> | null>(null);

  const hasPromptedDraftRef = useRef(false);
  const initializedKostIdRef = useRef<string | null>(null);

  const createKostMutation = useMutation({
    ...postApiKostsMutation(),
    onSuccess: (data) => {
      clearKostDraft();
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
      toast.add({
        title: "Kost Berhasil Didaftarkan",
        description: `Kost "${data?.name ?? form.getValues("name")}" telah disimpan sebagai draf.`,
        type: "success",
      });
      navigate({ to: "/manage/kosts" });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Mendaftarkan Kost",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menyimpan data properti kost.",
        ),
        type: "error",
      });
    },
  });

  const updateKostMutation = useMutation({
    ...putApiKostsByIdMutation(),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: getApiKostsManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiKostsManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });
      const targetId = kostId ?? initialData?.id;
      if (targetId) {
        queryClient.invalidateQueries({
          queryKey: getApiKostsByIdQueryKey({ path: { id: targetId } }),
        });
      }
      toast.add({
        title: "Perubahan Disimpan",
        description: `Data kost "${data?.name ?? form.getValues("name")}" berhasil diperbarui.`,
        type: "success",
      });
      navigate({ to: "/manage/kosts" });
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Memperbarui Kost",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memperbarui data properti kost.",
        ),
        type: "error",
      });
    },
  });

  const { data: rawFacilities, isLoading: isLoadingFacilities } = useQuery({
    ...getApiFacilitiesAllOptions({
      query: { categories: ["Shared", "Environment", "Policy"] },
    }),
  });

  // Fasilitas dikelompokkan berdasarkan kategori master data untuk properti kost (Shared, Environment, Policy).
  const facilityGroups = useMemo(() => {
    if (!rawFacilities || rawFacilities.length === 0) return [];

    const categoryOrder = ["Shared", "Environment", "Policy"];
    const grouped = rawFacilities.reduce<Record<string, FacilityDto[]>>(
      (acc, fac) => {
        const cat = fac.facilityCategory || "Shared";
        if (!acc[cat]) acc[cat] = [];
        acc[cat].push(fac);
        return acc;
      },
      {},
    );

    return categoryOrder
      .filter((cat) => grouped[cat] && grouped[cat].length > 0)
      .map((cat) => ({
        category: cat,
        facilities: grouped[cat],
      }));
  }, [rawFacilities]);

  const form = useForm<KostFormValues>({
    resolver: zodResolver(kostFormSchema),
    defaultValues: {
      name: initialData?.name ?? "",
      type: initialData?.type ?? undefined,
      address: initialData?.address ?? "",
      gmapsUrl: initialData?.gmapsUrl ?? "",
      description: initialData?.description ?? "",
      latitude: initialData?.latitude,
      longitude: initialData?.longitude,
      contactName: initialData?.contactName ?? "",
      contactNumber: initialData?.contactNumber ?? "",
      facilityIds: initialData?.facilityIds ?? [],
      kostImages: initialData?.kostImages ?? [],
    },
  });

  useEffect(() => {
    if (initialData && initialData.id && initializedKostIdRef.current !== initialData.id) {
      initializedKostIdRef.current = initialData.id;
      form.reset({
        name: initialData.name ?? "",
        type: initialData.type ?? undefined,
        address: initialData.address ?? "",
        gmapsUrl: initialData.gmapsUrl ?? "",
        description: initialData.description ?? "",
        latitude: initialData.latitude,
        longitude: initialData.longitude,
        contactName: initialData.contactName ?? "",
        contactNumber: initialData.contactNumber ?? "",
        facilityIds: initialData.facilityIds ?? [],
        kostImages: initialData.kostImages ?? [],
      });
    } else if (!isEditing && !hasPromptedDraftRef.current) {
      hasPromptedDraftRef.current = true;
      // Periksa apakah ada draf tersimpan di localStorage saat membuka form pendaftaran
      const parsed = readKostDraft<Partial<KostFormValues>>();
      if (hasMeaningfulKostDraft(parsed)) {
        setPendingDraft(parsed);
        setShowDraftDialog(true);
      }
    }
  }, [initialData, form, isEditing]);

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
    clearKostDraft();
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
        saveKostDraft(values);
      }, 500);

      return () => clearTimeout(timer);
    });

    return () => subscription.unsubscribe();
  }, [form, isEditing, showDraftDialog]);

  const isSubmitting =
    createKostMutation.isPending ||
    updateKostMutation.isPending ||
    form.formState.isSubmitting;

  const handleFormSubmit = async (values: KostFormValues) => {
    if (!values.kostImages || values.kostImages.length === 0) {
      toast.add({
        title: "Foto Diperlukan",
        description: "Harap unggah minimal 1 foto untuk properti kost Anda.",
        type: "error",
      });
      return;
    }

    const mappedImages = (values.kostImages ?? []).map((img, idx) => ({
      imagePath: img.url,
      thumbnailPath:
        img.thumbnailUrl ||
        (img.url.startsWith("http")
          ? img.url
          : img.url.replace(/\.webp$/i, "_thumb.webp")),
      caption: img.caption || "",
      displayOrder: img.displayOrder ?? idx,
    }));

    const payload = {
      name: values.name,
      description: values.description ?? "",
      type: values.type,
      address: values.address,
      latitude: values.latitude,
      longitude: values.longitude,
      gmapsUrl: values.gmapsUrl ?? "",
      contactName: values.contactName,
      contactNumber: values.contactNumber,
      facilityIds: values.facilityIds ?? [],
      images: mappedImages,
    };

    const targetKostId = kostId ?? initialData?.id;
    if (isEditing && targetKostId) {
      await updateKostMutation.mutateAsync({
        path: { id: targetKostId },
        body: payload,
      });
    } else {
      await createKostMutation.mutateAsync({
        body: payload,
      });
    }
  };

  const handleFormError = (errors: typeof form.formState.errors) => {
    console.error("Form validation errors:", errors);
    const firstErrorMessage = Object.values(errors).find(
      (err) => err && typeof err.message === "string",
    )?.message;

    toast.add({
      title: "Formulir Belum Lengkap",
      description:
        firstErrorMessage ||
        "Mohon periksa kembali inputan Anda, ada data yang belum valid.",
      type: "error",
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
          onSubmit={form.handleSubmit(handleFormSubmit, handleFormError)}
          noValidate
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
              disabled={isSubmitting}
              onClick={() => navigate({ to: "/manage/kosts" })}
            >
              Batal
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? (
                <>
                  <Loader2 className="animate-spin" data-icon="inline-start" />
                  Menyimpan...
                </>
              ) : (
                <>
                  <Save data-icon="inline-start" />
                  {isEditing ? "Simpan Perubahan Kost" : "Simpan Sebagai Draf"}
                </>
              )}
            </Button>
          </div>
        </form>
      </Form>
    </>
  );
}
