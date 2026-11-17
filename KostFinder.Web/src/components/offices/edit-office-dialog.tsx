import {
  getApiKostsQueryKey,
  getApiOfficesManageQueryKey,
  getApiOfficesManageSummaryQueryKey,
  getApiOfficesQueryKey,
  putApiOfficesByIdMutation,
} from "@/api/@tanstack/react-query.gen";
import type { OfficeResponseDto } from "@/api/types.gen";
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
import { getErrorMessage } from "@/lib/error";
import { extractCoordsFromGmapsUrl } from "@/lib/gmaps";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { z } from "zod";

const editOfficeSchema = z.object({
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
  status: z.enum(["active", "inactive"] as const, {
    message: "Pilih status kantor yang valid.",
  }),
});

type EditOfficeFormValues = z.infer<typeof editOfficeSchema>;

const STATUS_OPTIONS: Record<EditOfficeFormValues["status"], string> = {
  active: "Aktif",
  inactive: "Nonaktif",
};

export interface EditOfficeDialogProps {
  open: boolean;
  office: OfficeResponseDto | null;
  onOpenChange: (open: boolean) => void;
}

export function EditOfficeDialog({
  open,
  office,
  onOpenChange,
}: EditOfficeDialogProps) {
  const queryClient = useQueryClient();
  const [gmapsUrl, setGmapsUrl] = useState("");

  const {
    control,
    register,
    handleSubmit,
    setValue,
    reset,
    formState: { errors },
  } = useForm<EditOfficeFormValues>({
    resolver: zodResolver(editOfficeSchema),
    defaultValues: {
      name: "",
      city: "",
      address: "",
      latitude: "",
      longitude: "",
      status: "active",
    },
  });

  useEffect(() => {
    if (open && office) {
      reset({
        name: office.name ?? "",
        city: office.city ?? "",
        address: office.address ?? "",
        latitude: office.latitude != null ? String(office.latitude) : "",
        longitude: office.longitude != null ? String(office.longitude) : "",
        status: office.isActive ? "active" : "inactive",
      });
      setGmapsUrl("");
    }
  }, [open, office, reset]);

  const updateOfficeMutation = useMutation({
    ...putApiOfficesByIdMutation(),
    onSuccess: (data, variables) => {
      queryClient.invalidateQueries({ queryKey: getApiOfficesManageQueryKey() });
      queryClient.invalidateQueries({
        queryKey: getApiOfficesManageSummaryQueryKey(),
      });
      queryClient.invalidateQueries({ queryKey: getApiOfficesQueryKey() });
      queryClient.invalidateQueries({ queryKey: getApiKostsQueryKey() });

      toast.add({
        title: "Cabang Diperbarui",
        description: `Lokasi ${data.name ?? variables.body?.name ?? ""} berhasil disimpan.`,
        type: "success",
      });

      onOpenChange(false);
    },
    onError: (error) => {
      toast.add({
        title: "Gagal Memperbarui Cabang",
        description: getErrorMessage(
          error,
          "Terjadi kesalahan saat memperbarui lokasi kantor.",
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

  const onSubmit = (values: EditOfficeFormValues) => {
    if (!office?.id) return;

    updateOfficeMutation.mutate({
      path: { id: office.id },
      body: {
        name: values.name.trim(),
        city: values.city.trim(),
        address: values.address.trim(),
        latitude: Number(values.latitude),
        longitude: Number(values.longitude),
        isActive: values.status === "active",
      },
    });
  };

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (!updateOfficeMutation.isPending) {
          onOpenChange(nextOpen);
          if (!nextOpen) {
            reset();
            setGmapsUrl("");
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
            <DialogTitle>Ubah Data Cabang</DialogTitle>
            <DialogDescription>
              Perbarui informasi lokasi dan status operasional kantor
              Formulatrix.
            </DialogDescription>
          </DialogHeader>

          <FieldGroup className="gap-4">
            <Field data-invalid={!!errors.name}>
              <FieldLabel htmlFor="edit-office-name">Nama Kantor</FieldLabel>
              <Input
                id="edit-office-name"
                placeholder="Contoh: Formulatrix Yogyakarta Hub"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.name}
                autoFocus
                {...register("name")}
              />
              {errors.name?.message && (
                <FieldError errors={[{ message: errors.name.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.city}>
              <FieldLabel htmlFor="edit-office-city">Kota</FieldLabel>
              <Input
                id="edit-office-city"
                placeholder="Contoh: Yogyakarta"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.city}
                {...register("city")}
              />
              {errors.city?.message && (
                <FieldError errors={[{ message: errors.city.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.status}>
              <FieldLabel htmlFor="edit-office-status">
                Status Kantor
              </FieldLabel>
              <Controller
                control={control}
                name="status"
                render={({ field }) => (
                  <Select
                    items={STATUS_OPTIONS}
                    value={field.value}
                    disabled={updateOfficeMutation.isPending}
                    onValueChange={(val) => {
                      if (val) {
                        field.onChange(val);
                      }
                    }}
                  >
                    <SelectTrigger
                      id="edit-office-status"
                      className="w-full"
                      aria-invalid={!!errors.status}
                    >
                      <SelectValue placeholder="Pilih status...">
                        {(value: string | null) =>
                          value
                            ? (STATUS_OPTIONS[
                                value as EditOfficeFormValues["status"]
                              ] ?? value)
                            : "Pilih status..."
                        }
                      </SelectValue>
                    </SelectTrigger>
                    <SelectContent>
                      <SelectGroup>
                        <SelectItem value="active">Aktif</SelectItem>
                        <SelectItem value="inactive">Nonaktif</SelectItem>
                      </SelectGroup>
                    </SelectContent>
                  </Select>
                )}
              />
              {errors.status?.message && (
                <FieldError errors={[{ message: errors.status.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.address}>
              <FieldLabel htmlFor="edit-office-address">
                Alamat Lengkap
              </FieldLabel>
              <Textarea
                id="edit-office-address"
                rows={3}
                placeholder="Contoh: Jl. Kaliurang KM 7, Sleman, DI Yogyakarta"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.address}
                {...register("address")}
              />
              {errors.address?.message && (
                <FieldError errors={[{ message: errors.address.message }]} />
              )}
            </Field>

            <Field>
              <FieldLabel htmlFor="edit-office-gmaps-url">
                Tautan Google Maps (Opsional)
              </FieldLabel>
              <Input
                id="edit-office-gmaps-url"
                type="url"
                value={gmapsUrl}
                onChange={(e) => handleGmapsUrlChange(e.target.value)}
                placeholder="Tempel link Google Maps (@lat,lng atau ?q=lat,lng)..."
                disabled={updateOfficeMutation.isPending}
              />
              <FieldDescription>
                Tempel tautan Google Maps untuk mengisi ulang Latitude &amp;
                Longitude secara otomatis.
              </FieldDescription>
            </Field>

            <Field data-invalid={!!errors.latitude}>
              <FieldLabel htmlFor="edit-office-latitude">Latitude</FieldLabel>
              <Input
                id="edit-office-latitude"
                inputMode="decimal"
                placeholder="-7.752411"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.latitude}
                {...register("latitude")}
              />
              {errors.latitude?.message && (
                <FieldError errors={[{ message: errors.latitude.message }]} />
              )}
            </Field>

            <Field data-invalid={!!errors.longitude}>
              <FieldLabel htmlFor="edit-office-longitude">
                Longitude
              </FieldLabel>
              <Input
                id="edit-office-longitude"
                inputMode="decimal"
                placeholder="110.391285"
                disabled={updateOfficeMutation.isPending}
                aria-invalid={!!errors.longitude}
                {...register("longitude")}
              />
              {errors.longitude?.message && (
                <FieldError
                  errors={[{ message: errors.longitude.message }]}
                />
              )}
            </Field>
          </FieldGroup>

          <DialogFooter>
            <Button
              variant="outline"
              type="button"
              onClick={() => onOpenChange(false)}
              disabled={updateOfficeMutation.isPending}
            >
              Batal
            </Button>
            <Button type="submit" disabled={updateOfficeMutation.isPending}>
              {updateOfficeMutation.isPending && (
                <Loader2 className="animate-spin" data-icon="inline-start" />
              )}
              Simpan Perubahan
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
