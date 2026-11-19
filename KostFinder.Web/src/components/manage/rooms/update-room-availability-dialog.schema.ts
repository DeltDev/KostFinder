import { translateMessage } from "@/i18n/intl-runtime";
import { validationMessages } from "@/i18n/messages/validation";
import { z } from "zod";

export const updateRoomAvailabilitySchema = z.object({
  availableRooms: z
    .string()
    .trim()
    .min(1, {
      error: () => translateMessage(validationMessages.roomUnitsRequired),
    })
    .refine(
      (val) => Number.isInteger(Number(val)) && Number(val) >= 0,
      { error: () => translateMessage(validationMessages.roomUnitsInvalid) },
    )
    .refine((val) => Number(val) <= 999, {
      error: () => translateMessage(validationMessages.roomUnitsMax999),
    }),
});

export type UpdateRoomAvailabilityFormValues = z.infer<
  typeof updateRoomAvailabilitySchema
>;
