import { z } from "zod";

export const kostImageItemSchema = z.object({
  id: z.string().optional(),
  url: z
    .string()
    .refine(
      (val) =>
        val.startsWith("/images/temp/kosts/") ||
        val.startsWith("/images/kosts/") ||
        val.startsWith("http://") ||
        val.startsWith("https://"),
      "Foto harus berupa URL yang valid atau diunggah ke server.",
    ),
  thumbnailUrl: z.string().optional(),
  caption: z.string().optional(),
  displayOrder: z.number(),
});

export const kostFormSchema = z.object({
  name: z
    .string()
    .min(1, "Nama kost wajib diisi")
    .max(255, "Nama kost maksimal 255 karakter"),
  type: z.enum(["Male", "Female", "Mixed", "Unknown"] as const, {
    message: "Pilih tipe penghuni kost",
  }),
  description: z.string().max(3000, "Deskripsi maksimal 3000 karakter"),
  address: z
    .string()
    .min(1, "Alamat lengkap wajib diisi")
    .max(500, "Alamat maksimal 500 karakter"),
  gmapsUrl: z
    .string()
    .optional()
    .refine(
      (val) => !val || val.trim() === "" || /^https?:\/\//i.test(val.trim()),
      "Tautan Google Maps harus diawali dengan http:// atau https://",
    ),
  latitude: z.number({ message: "Latitude wajib diisi" }),
  longitude: z.number({ message: "Longitude wajib diisi" }),
  facilityIds: z.array(z.number()),
  contactName: z
    .string()
    .min(1, "Nama kontak pengelola wajib diisi")
    .max(150, "Nama kontak maksimal 150 karakter"),
  contactNumber: z
    .string()
    .min(1, "Nomor kontak / WhatsApp wajib diisi")
    .max(30, "Nomor kontak maksimal 30 karakter")
    .refine((val) => {
      const cleaned = val.replace(/[\s\-().+]/g, "");
      const normalized = cleaned.startsWith("0")
        ? "62" + cleaned.slice(1)
        : cleaned.startsWith("62")
          ? cleaned
          : "62" + cleaned;
      return /^62[1-9][0-9]{7,12}$/.test(normalized);
    }, "Format nomor WhatsApp tidak valid (contoh: 081234567890)"),
  kostImages: z.array(kostImageItemSchema),
});

export type KostFormValues = z.infer<typeof kostFormSchema>;
