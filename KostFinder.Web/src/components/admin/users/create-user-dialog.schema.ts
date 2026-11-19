import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const createUserSchema = z.object({
  fullName: z
    .string()
    .min(1, {
      error: () => translateMessage(validationMessages.fullNameRequired),
    })
    .max(100, {
      error: () => translateMessage(validationMessages.fullNameMax100),
    }),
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
  role: z.enum(["Admin", "HumanResources", "KostOwner", "User"] as const, {
    error: () => translateMessage(validationMessages.roleInvalid),
  }),
});

export type CreateUserFormValues = z.infer<typeof createUserSchema>;
