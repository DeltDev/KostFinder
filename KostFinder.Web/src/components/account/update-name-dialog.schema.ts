import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const updateNameSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, { error: () => translateMessage(validationMessages.fullNameRequired) })
    .max(150, {
      error: () => translateMessage(validationMessages.fullNameMax150),
    }),
});

export type UpdateNameFormValues = z.infer<typeof updateNameSchema>;
