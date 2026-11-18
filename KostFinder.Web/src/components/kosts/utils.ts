import type { PublicReviewDto } from "@/api/types.gen";
import { FORMULATRIX_OFFICES, MOCK_KOSTS } from "./mock-kosts";
import type { FeaturedOfficeGroup, KostItem, KostReviewSummary } from "./types";

export { formatDistance, formatDuration, formatPrice, formatReviewDate } from "@/lib/format";

/** Distance of a kost to a given office, falling back to the last position when data is missing. */
function distanceToOffice(kost: KostItem, officeId: string): number {
  return (
    kost.officeDistances.find((entry) => entry.officeId === officeId)
      ?.distanceMeters ?? Number.MAX_SAFE_INTEGER
  );
}

/** One group per office: available kosts in that city, nearest first, capped at three. */
export function buildFeaturedOfficeGroups(): FeaturedOfficeGroup[] {
  return FORMULATRIX_OFFICES.map((office) => ({
    city: office.city,
    office,
    title: `Kost Pilihan Dekat Kantor ${office.city}${office.branchLabel ? ` — ${office.branchLabel}` : ""}`,
    kosts: MOCK_KOSTS.filter(
      (kost) =>
        kost.availableRooms > 0 &&
        kost.address.toLowerCase().includes(office.city.toLowerCase()),
    )
      .sort((a, b) => distanceToOffice(a, office.id) - distanceToOffice(b, office.id))
      .slice(0, 3),
  }));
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
