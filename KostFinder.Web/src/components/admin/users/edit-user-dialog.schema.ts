import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const editUserSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.fullNameRequired),
    })
    .max(150, {
      error: () => translateMessage(validationMessages.fullNameMax150),
    }),
  email: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.emailRequired),
    })
    .email({
      error: () => translateMessage(validationMessages.emailInvalid),
    })
    .max(256, {
      error: () => translateMessage(validationMessages.emailMax256),
    }),
});

export type EditUserFormValues = z.infer<typeof editUserSchema>;
