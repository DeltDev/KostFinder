import type { ReviewDto } from "@/api/types.gen";

/**
 * A review row exactly as the backend returns it. The moderation table renders this directly, so the screen and
 * the API cannot drift into two shapes that need a mapper in between.
 */
export type KostReview = ReviewDto;

export type KostReviewImage = NonNullable<ReviewDto["images"]>[number];
