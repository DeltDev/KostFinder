import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const editOfficeSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.officeNameRequired),
    })
    .max(150, {
      error: () => translateMessage(validationMessages.officeNameMax150),
    }),
  city: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.officeCityRequired),
    })
    .max(100, {
      error: () => translateMessage(validationMessages.officeCityMax100),
    }),
  address: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.addressRequired),
    })
    .max(500, {
      error: () => translateMessage(validationMessages.addressMax500),
    }),
  latitude: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.latitudeRequired),
    })
    .refine((val) => Number.isFinite(Number(val)), {
      error: () => translateMessage(validationMessages.latitudeInvalid),
    })
    .refine((val) => Number(val) >= -90 && Number(val) <= 90, {
      error: () => translateMessage(validationMessages.latitudeRange),
    }),
  longitude: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.longitudeRequired),
    })
    .refine((val) => Number.isFinite(Number(val)), {
      error: () => translateMessage(validationMessages.longitudeInvalid),
    })
    .refine((val) => Number(val) >= -180 && Number(val) <= 180, {
      error: () => translateMessage(validationMessages.longitudeRange),
    }),
  status: z.enum(["active", "inactive"] as const, {
    error: () => translateMessage(validationMessages.officeStatusInvalid),
  }),
});

export type EditOfficeFormValues = z.infer<typeof editOfficeSchema>;
