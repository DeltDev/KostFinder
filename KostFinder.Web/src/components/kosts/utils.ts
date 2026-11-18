import type {
  FeaturedKostDto,
  FeaturedOfficeGroupDto,
  PublicReviewDto,
} from "@/api/types.gen";
import type {
  FeaturedKostCardItem,
  FeaturedOfficeGroup,
  KostReviewSummary,
} from "./types";

export { formatDistance, formatDuration, formatPrice, formatReviewDate } from "@/lib/format";

/**
 * The New Building office shares Salatiga's city, so city alone cannot tell the two slides apart.
 * The featured API has no branchLabel field; recover the suffix from the office name instead.
 */
function branchLabelFor(officeName: string): string | undefined {
  return officeName.toLowerCase().includes("new building")
    ? "New Building"
    : undefined;
}

function toCardItem(kost: FeaturedKostDto): FeaturedKostCardItem {
  return {
    id: kost.id ?? "",
    name: kost.name ?? "",
    type: kost.type ?? "Mixed",
    address: kost.address ?? "",
    primaryImage: kost.primaryThumbnailUrl ?? "",
    distanceMeters: kost.distanceToOfficeMeters ?? 0,
    basePriceMonthly: kost.basePriceMonthly ?? 0,
    availableRooms: kost.availableRooms ?? 0,
    facilities: kost.facilities ?? [],
    contactNumber: kost.contactNumber ?? "",
  };
}

/** Maps the featured API response into one carousel slide per office. */
export function buildFeaturedOfficeGroups(
  offices?: FeaturedOfficeGroupDto[] | null,
): FeaturedOfficeGroup[] {
  return (offices ?? []).map((office) => {
    const officeName = office.officeName ?? "";
    const city = office.city ?? "";
    const branchLabel = branchLabelFor(officeName);

    return {
      officeId: office.officeId ?? "",
      officeName,
      city,
      branchLabel,
      title: `Kost Pilihan Dekat Kantor ${city}${branchLabel ? ` — ${branchLabel}` : ""}`,
      kosts: (office.kosts ?? []).map(toCardItem),
    };
  });
}

/** Average of the values that exist; reviews that skipped a sub-rating are not counted as zero. */
function averageOf(values: Array<number | null | undefined>): number | null {
  const rated = values.filter(
    (value): value is number => typeof value === "number" && value > 0,
  );

  if (rated.length === 0) return null;

  return rated.reduce((sum, value) => sum + value, 0) / rated.length;
}

/**
 * Averages over the reviews the client has loaded. The endpoint pages five reviews at a time and has no
 * aggregate yet, so the summary grows more accurate as the list loads more pages.
 *
 * TODO(backend): replace with a server-side summary.
 */
export function summarizeReviews(
  reviews: PublicReviewDto[],
): KostReviewSummary {
  return {
    averageRating: averageOf(reviews.map((review) => review.rating)) ?? 0,
    cleanlinessRating: averageOf(
      reviews.map((review) => review.cleanlinessRating),
    ),
    safetyRating: averageOf(reviews.map((review) => review.safetyRating)),
    totalReviews: reviews.length,
  };
}

/** Formats an average for display; a missing sub-rating shows an en dash instead of 0.0. */
export function formatAverage(value: number | null | undefined): string {
  return value == null ? "–" : value.toFixed(1);
}
