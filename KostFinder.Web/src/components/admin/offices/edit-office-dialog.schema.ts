import { z } from "zod";

export const editOfficeSchema = z.object({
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

export type EditOfficeFormValues = z.infer<typeof editOfficeSchema>;
