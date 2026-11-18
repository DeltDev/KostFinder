import { z } from "zod";

export const updateNameSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, "Nama lengkap wajib diisi.")
    .max(150, "Nama lengkap maksimal 150 karakter."),
});

export type UpdateNameFormValues = z.infer<typeof updateNameSchema>;
