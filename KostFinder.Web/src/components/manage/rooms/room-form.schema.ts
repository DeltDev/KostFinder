import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const roomFormSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.roomNameRequired),
    })
    .max(100, {
      error: () => translateMessage(validationMessages.roomNameMax100),
    }),
  priceMonthly: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.roomPriceRequired),
    })
    .refine((val) => Number.isFinite(Number(val)) && Number(val) > 0, {
      error: () => translateMessage(validationMessages.roomPriceInvalid),
    }),
  availableRooms: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.roomCountRequired),
    })
    .refine(
      (val) => Number.isInteger(Number(val)) && Number(val) >= 0,
      { error: () => translateMessage(validationMessages.roomCountInvalid) },
    ),
  length: z
    .string()
    .trim()
    .optional()
    .refine(
      (val) =>
        !val ||
        (Number.isFinite(Number(val)) &&
          Number(val) > 0 &&
          Number(val) <= 99.99),
      { error: () => translateMessage(validationMessages.roomLengthInvalid) },
    ),
  width: z
    .string()
    .trim()
    .optional()
    .refine(
      (val) =>
        !val ||
        (Number.isFinite(Number(val)) &&
          Number(val) > 0 &&
          Number(val) <= 99.99),
      { error: () => translateMessage(validationMessages.roomWidthInvalid) },
    ),
  description: z.string().trim().max(1000, {
    error: () => translateMessage(validationMessages.roomDescriptionMax1000),
  }),
});

export type RoomFormValues = z.infer<typeof roomFormSchema>;
