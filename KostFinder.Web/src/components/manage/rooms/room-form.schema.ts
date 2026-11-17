import { z } from "zod";

export const roomFormSchema = z.object({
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

export type RoomFormValues = z.infer<typeof roomFormSchema>;
