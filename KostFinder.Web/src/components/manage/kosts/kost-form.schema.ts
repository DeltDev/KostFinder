import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const kostImageItemSchema = z.object({
  id: z.string().optional(),
  url: z.string().refine(
    (val) =>
      val.startsWith("/images/temp/kosts/") ||
      val.startsWith("/images/kosts/") ||
      val.startsWith("http://") ||
      val.startsWith("https://"),
    { error: () => translateMessage(validationMessages.kostImageInvalid) },
  ),
  thumbnailUrl: z.string().optional(),
  caption: z.string().optional(),
  displayOrder: z.number(),
});

export const kostFormSchema = z.object({
  name: z
    .string()
    .min(1, {
      error: () => translateMessage(validationMessages.kostNameRequired),
    })
    .max(255, {
      error: () => translateMessage(validationMessages.kostNameMax255),
    }),
  type: z.enum(["Male", "Female", "Mixed", "Unknown"] as const, {
    error: () => translateMessage(validationMessages.kostTypeInvalid),
  }),
  description: z.string().max(3000, {
    error: () => translateMessage(validationMessages.kostDescriptionMax3000),
  }),
  address: z
    .string()
    .min(1, {
      error: () => translateMessage(validationMessages.kostAddressRequired),
    })
    .max(500, {
      error: () => translateMessage(validationMessages.kostAddressMax500),
    }),
  gmapsUrl: z
    .string()
    .optional()
    .refine(
      (val) => !val || val.trim() === "" || /^https?:\/\//i.test(val.trim()),
      { error: () => translateMessage(validationMessages.kostGmapsUrlInvalid) },
    ),
  latitude: z.number({
    error: () => translateMessage(validationMessages.latitudeRequired),
  }),
  longitude: z.number({
    error: () => translateMessage(validationMessages.longitudeRequired),
  }),
  facilityIds: z.array(z.number()),
  contactName: z
    .string()
    .min(1, {
      error: () => translateMessage(validationMessages.kostContactNameRequired),
    })
    .max(150, {
      error: () => translateMessage(validationMessages.kostContactNameMax150),
    }),
  contactNumber: z
    .string()
    .min(1, {
      error: () =>
        translateMessage(validationMessages.kostContactNumberRequired),
    })
    .max(30, {
      error: () => translateMessage(validationMessages.kostContactNumberMax30),
    })
    .refine(
      (val) => {
        const cleaned = val.replace(/[\s\-().+]/g, "");
        const normalized = cleaned.startsWith("0")
          ? "62" + cleaned.slice(1)
          : cleaned.startsWith("62")
            ? cleaned
            : "62" + cleaned;
        return /^62[1-9][0-9]{7,12}$/.test(normalized);
      },
      {
        error: () =>
          translateMessage(validationMessages.kostContactNumberInvalid),
      },
    ),
  kostImages: z.array(kostImageItemSchema),
});

export type KostFormValues = z.infer<typeof kostFormSchema>;
