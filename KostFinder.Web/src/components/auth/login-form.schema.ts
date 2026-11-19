import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const loginSchema = z.object({
  email: z.email({
    error: () => translateMessage(validationMessages.emailInvalid),
  }),
  password: z
    .string()
    .min(1, {
      error: () => translateMessage(validationMessages.passwordRequired),
    })
    .min(6, {
      error: () => translateMessage(validationMessages.passwordMinLength),
    }),
});

export type LoginFormValues = z.infer<typeof loginSchema>;
