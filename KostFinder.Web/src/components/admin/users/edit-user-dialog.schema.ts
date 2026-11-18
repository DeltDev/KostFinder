import { z } from "zod";

export const editUserSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, "Nama lengkap wajib diisi.")
    .max(150, "Nama lengkap maksimal 150 karakter."),
  email: z
    .string()
    .trim()
    .min(1, "Email wajib diisi.")
    .email("Format email tidak valid.")
    .max(256, "Email maksimal 256 karakter."),
});

export type EditUserFormValues = z.infer<typeof editUserSchema>;
