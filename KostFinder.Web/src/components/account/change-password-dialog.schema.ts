import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const changePasswordSchema = z
  .object({
    currentPassword: z.string().min(1, {
      error: () => translateMessage(validationMessages.passwordCurrentRequired),
    }),
    newPassword: z.string().min(6, {
      error: () => translateMessage(validationMessages.passwordNewMinLength),
    }),
    confirmPassword: z.string().min(1, {
      error: () => translateMessage(validationMessages.passwordConfirmRequired),
    }),
  })
  .refine((values) => values.newPassword === values.confirmPassword, {
    error: () => translateMessage(validationMessages.passwordConfirmMismatch),
    path: ["confirmPassword"],
  })
  .refine((values) => values.newPassword !== values.currentPassword, {
    error: () => translateMessage(validationMessages.passwordSameAsCurrent),
    path: ["newPassword"],
  });

export type ChangePasswordFormValues = z.infer<typeof changePasswordSchema>;
