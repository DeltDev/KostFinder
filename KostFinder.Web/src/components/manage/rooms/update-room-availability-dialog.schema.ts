import { z } from "zod";

export const updateRoomAvailabilitySchema = z.object({
  availableRooms: z
    .string()
    .trim()
    .min(1, "Jumlah unit kamar wajib diisi.")
    .refine(
      (val) => Number.isInteger(Number(val)) && Number(val) >= 0,
      "Jumlah unit kamar harus berupa bilangan bulat tidak negatif (>= 0).",
    )
    .refine(
      (val) => Number(val) <= 999,
      "Jumlah unit kamar maksimal 999 unit.",
    ),
});

export type UpdateRoomAvailabilityFormValues = z.infer<
  typeof updateRoomAvailabilitySchema
>;
