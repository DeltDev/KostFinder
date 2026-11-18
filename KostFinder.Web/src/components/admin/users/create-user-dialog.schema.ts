import { z } from "zod";

export const createUserSchema = z.object({
  fullName: z
    .string()
    .min(1, "Nama lengkap wajib diisi.")
    .max(100, "Nama lengkap maksimal 100 karakter."),
  email: z.email("Format email tidak valid."),
  password: z
    .string()
    .min(1, "Password wajib diisi.")
    .min(6, "Password minimal 6 karakter."),
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    message: "Pilih hak akses yang valid.",
  }),
});

export type CreateUserFormValues = z.infer<typeof createUserSchema>;
