import { z } from "zod";

/**
 * Search params for the public kost explorer (`/_public/kosts/`).
 * Invalid values are dropped instead of breaking navigation.
 */
export const kostsSearchSchema = z.object({
  kostId: z.string().optional().catch(undefined),
  tab: z.enum(["rooms", "reviews"]).optional().catch(undefined),
  search: z
    .string()
    .optional()
    .transform((val) => {
      const trimmed = val?.trim();
      return trimmed ? trimmed : undefined;
    })
    .catch(undefined),
  officeId: z.string().optional().catch(undefined),
  type: z.enum(["All", "Male", "Female", "Mixed"]).optional().catch(undefined),
  minPrice: z.coerce.number().optional().catch(undefined),
  maxPrice: z.coerce.number().optional().catch(undefined),
  maxDistance: z.coerce.number().optional().catch(undefined),
  onlyAvailable: z
    .union([z.boolean(), z.enum(["true", "false"])])
    .optional()
    .transform((val) => (val === true || val === "true" ? true : undefined))
    .catch(undefined),
  facilities: z.string().optional().catch(undefined),
  sortBy: z
    .enum(["distance", "price", "available"])
    .optional()
    .catch(undefined),
  sortDirection: z.enum(["asc", "desc"]).optional().catch(undefined),
});

export type KostsSearchParams = z.infer<typeof kostsSearchSchema>;

/**
 * Search params for the manage kosts page (`/_manage/manage/kosts/`).
 * "All" is treated as "no filter" so it never reaches the API.
 */
export const manageKostsSearchSchema = z.object({
  search: z
    .string()
    .optional()
    .transform((val) => {
      const trimmed = val?.trim();
      return trimmed ? trimmed : undefined;
    })
    .catch(undefined),
  status: z
    .enum(["All", "Public", "Private"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  type: z
    .enum(["All", "Male", "Female", "Mixed"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  assigned: z
    .enum(["All", "Assigned", "Unassigned"] as const)
    .optional()
    .transform((val) => (val === "All" ? undefined : val))
    .catch(undefined),
  page: z
    .number()
    .int()
    .positive()
    .optional()
    .transform((val) => (val && val > 1 ? val : undefined))
    .catch(undefined),
  pageSize: z
    .number()
    .int()
    .positive()
    .optional()
    .transform((val) => (val && val !== 10 ? val : undefined))
    .catch(undefined),
  view: z
    .enum(["table", "grid"] as const)
    .optional()
    .transform((val) => (val === "table" ? undefined : val))
    .catch(undefined),
});

export type ManageKostsSearch = z.infer<typeof manageKostsSearchSchema>;
