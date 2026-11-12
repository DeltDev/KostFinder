import {
  getApiKostsQueryKey,
  getApiOfficesQueryKey,
  getApiOfficesSummaryQueryKey,
  postApiOfficesMutation,
} from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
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
  FieldDescription,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { toast } from "@/components/ui/toast";
import { getErrorMessage } from "@/lib/error";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

const createOfficeSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "Nama kantor wajib diisi.")
    .max(150, "Nama kantor maksimal 150 karakter."),
  city: z
    .string()
    .trim()
    .min(1, "Kota wajib diisi.")
    .max(100, "Kota maksimal 100 karakter."),
  address: z
    .string()
    .trim()
    .min(1, "Alamat wajib diisi.")
    .max(500, "Alamat maksimal 500 karakter."),
  latitude: z
    .string()
    .trim()
    .min(1, "Latitude wajib diisi.")
    .refine(
      (val) => Number.isFinite(Number(val)),
      "Latitude harus berupa angka yang valid.",
    )
    .refine(
      (val) => Number(val) >= -90 && Number(val) <= 90,
      "Latitude harus berada di antara -90 dan 90.",
    ),
  longitude: z
    .string()
    .trim()
    .min(1, "Longitude wajib diisi.")
    .refine(
      (val) => Number.isFinite(Number(val)),
      "Longitude harus berupa angka yang valid.",
    )
    .refine(
      (val) => Number(val) >= -180 && Number(val) <= 180,
      "Longitude harus berada di antara -180 dan 180.",
    ),
});

type CreateOfficeFormValues = z.infer<typeof createOfficeSchema>;

export interface CreateOfficeDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
}

export function CreateOfficeDialog({
  open,
  onOpenChange,
}: CreateOfficeDialogProps) {
  const queryClient = useQueryClient();
  const [gmapsUrl, setGmapsUrl] = useState("");

  const {
    register,
    handleSubmit,
    setValue,
    reset,
    formState: { errors },
  } = useForm<CreateOfficeFormValues>({
    resolver: zodResolver(createOfficeSchema),
    defaultValues: {
      name: "",
      city: "",
      address: "",
      latitude: "",
      longitude: "",
    },
  });

  const resetDialogForm = () => {
    reset();
    setGmapsUrl("");
  };

  const createOfficeMutation = useMutation({
    ...postApiOfficesMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiOfficesSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });

      toast.add({
        title: "Cabang Ditambahkan",
        description: `Lokasi ${data.name ?? variables.body?.name ?? ""} berhasil disimpan.`,
        type: "success",
      });

      resetDialogForm();
      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Menambahkan Cabang",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat menambahkan lokasi kantor.",
        ),
        type: "error",
      });
    },
  });

  const handleGmapsUrlChange = (url: string) => {
    setGmapsUrl(url);
    const coords = extractCoordsFromGmapsUrl(url);
    if (!coords) return;

    setValue("latitude", String(coords.lat), {
      shouldValidate: true,
      shouldDirty: true,
    });
    setValue("longitude", String(coords.lng), {
      shouldValidate: true,
      shouldDirty: true,
    });

    toast.add({
      title: "Koordinat Diekstrak",
      description: `Latitude (${coords.lat}) & Longitude (${coords.lng}) terisi otomatis dari tautan Google Maps.`,
      type: "success",
    });
  };

  const onSubmit = (values: CreateOfficeFormValues) => {
    createOfficeMutation.mutate({
      body: {
        name: values.name.trim(),
        city: values.city.trim(),
        address: values.address.trim(),
        latitude: Number(values.latitude),
        longitude: Number(values.longitude),
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!createOfficeMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            resetDialogForm();
          }
        }
      }}
    >
      <DialogContent className="sm:max-w-lg">
        <form
          onSubmit={handleSubmit(onSubmit)}
          noValidate
          className="flex flex-col gap-4"
        >
          <DialogHeader>
            <DialogTitle>Tambah Cabang Baru</DialogTitle>
            <DialogDescription>
              Masukkan informasi lokasi kantor Formulatrix yang baru untuk
              perhitungan jarak hunian.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="gap-4">
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="office-name">Nama Kantor</FieldLabel>
              <Input
                id="office-name"
                placeholder="Contoh: Formulatrix Yogyakarta Hub"
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.city}>
              <FieldLabel htmlFor="office-city">Kota</FieldLabel>
              <Input
                id="office-city"
                placeholder="Contoh: Yogyakarta"
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.city}
                {...register("city")}
              />
              {errors.city?.message && (
                <FieldError errors={[{ message: errors.city.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.address}>
              <FieldLabel htmlFor="office-address">Alamat Lengkap</FieldLabel>
              <Textarea
                id="office-address"
                rows={3}
                placeholder="Contoh: Jl. Kaliurang KM 7, Sleman, DI Yogyakarta"
                disabled={createOfficeMutation.isPending}
                aria-invalid={!!errors.address}
                {...register("address")}
              />
              {errors.address?.message && (
                <FieldError errors={[{ message: errors.address.message }]} />
              )}
            </Field>

            <Field>
              <FieldLabel htmlFor="office-gmaps-url">
                Tautan Google Maps (Opsional)
              </FieldLabel>
              <Input
                id="office-gmaps-url"
                type="url"
                value={gmapsUrl}
                onChange={(e) => handleGmapsUrlChange(e.target.value)}
                placeholder="Tempel link Google Maps (@lat,lng atau ?q=lat,lng)..."
                disabled={createOfficeMutation.isPending}
              />
              <FieldDescription>
                Tempel tautan Google Maps untuk mengisi Latitude &amp; Longitude
                secara otomatis.
              </FieldDescription>
            </Field>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <Field data-invalid={!!errors.latitude}>
                <FieldLabel htmlFor="office-latitude">Latitude</FieldLabel>
                <Input
                  id="office-latitude"
                  inputMode="decimal"
                  placeholder="-7.752411"
                  disabled={createOfficeMutation.isPending}
                  aria-invalid={!!errors.latitude}
                  {...register("latitude")}
                />
                {errors.latitude?.message && (
                  <FieldError errors={[{ message: errors.latitude.message }]} />
                )}
              </Field>

              <Field data-invalid={!!errors.longitude}>
                <FieldLabel htmlFor="office-longitude">Longitude</FieldLabel>
                <Input
                  id="office-longitude"
                  inputMode="decimal"
                  placeholder="110.391285"
                  disabled={createOfficeMutation.isPending}
                  aria-invalid={!!errors.longitude}
                  {...register("longitude")}
                />
                {errors.longitude?.message && (
                  <FieldError
                    errors={[{ message: errors.longitude.message }]}
                  />
                )}
              </Field>
            </div>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={createOfficeMutation.isPending}
            >
              Batal
            </Button>
            <Button type="submit" disabled={createOfficeMutation.isPending}>
              {createOfficeMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              Simpan
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
