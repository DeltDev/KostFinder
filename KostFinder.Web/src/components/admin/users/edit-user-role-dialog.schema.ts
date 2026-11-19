import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const editUserRoleSchema = z.object({
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    error: () => translateMessage(validationMessages.roleInvalid),
  }),
});

export type EditUserRoleFormValues = z.infer<typeof editUserRoleSchema>;
