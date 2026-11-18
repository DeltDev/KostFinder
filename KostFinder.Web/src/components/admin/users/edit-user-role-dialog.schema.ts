import { z } from "zod";

export const editUserRoleSchema = z.object({
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    message: "Pilih hak akses yang valid.",
  }),
});

export type EditUserRoleFormValues = z.infer<typeof editUserRoleSchema>;
