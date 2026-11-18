import type { AuthUserDto, PublicReviewDto } from "@/api/types.gen";

/** Stored per browser: kostId -> the id of the review this browser created or edited. */
const STORAGE_KEY = "kostfinder:authored-reviews";

/** Roles that may write a review (POST /api/reviews, POST /api/images/reviews). */
const WRITE_ROLES = ["user", "humanresources", "admin"];

/** Roles that may moderate reviews (GET /api/reviews, DELETE /api/reviews/{id}). */
const STAFF_ROLES = ["humanresources", "admin"];

export interface ReviewAuthorContext {
  kostId: string;
  fullName?: string | null;
}

export interface ReviewPermissions {
  isAuthenticated: boolean;
  isStaff: boolean;
  isAuthor: boolean;
  /** User, HumanResources or Admin; a KostOwner-only account may not write reviews. */
  canWrite: boolean;
  /** The API lets only the author edit a review. */
  canEdit: boolean;
  /**
   * Staff may always delete. Authors are allowed here too: the API still answers 403 to a non-staff
   * author, so the delete dialog explains that instead of hiding the action.
   */
  canDelete: boolean;
}

function readStore(): Record<string, string> {
  if (typeof window === "undefined") return {};

  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    if (!raw) return {};

    const parsed: unknown = JSON.parse(raw);
    if (typeof parsed !== "object" || parsed === null || Array.isArray(parsed)) {
      return {};
    }

    return parsed as Record<string, string>;
  } catch {
    // Corrupted or unavailable storage must not break the review UI.
    return {};
  }
}

function writeStore(store: Record<string, string>): void {
  if (typeof window === "undefined") return;

  try {
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(store));
  } catch {
    // Private mode or a full quota: the remember-by-id shortcut simply is not available.
  }
}

/** The id of the review this browser wrote for a kost, if it still knows it. */
export function getAuthoredReviewId(kostId?: string): string | null {
  if (!kostId) return null;
  return readStore()[kostId] ?? null;
}

export function rememberAuthoredReview(kostId: string, reviewId: string): void {
  if (!kostId || !reviewId) return;
  writeStore({ ...readStore(), [kostId]: reviewId });
}

export function forgetAuthoredReview(kostId: string): void {
  const store = readStore();
  if (!(kostId in store)) return;

  delete store[kostId];
  writeStore(store);
}

/**
 * Finds the signed-in author's review in the public listing.
 *
 * The public DTO carries no author id, so the review id remembered after a create/edit is tried first,
 * then the reviewer name as a fallback. Two accounts sharing a display name can be confused by the
 * fallback; it disappears once the backend exposes the author id.
 *
 * TODO(backend): also match PublicReviewDto.userId against AuthUserDto.id.
 */
export function resolveMyReview(
  reviews: PublicReviewDto[],
  { kostId, fullName }: ReviewAuthorContext,
): PublicReviewDto | null {
  const rememberedId = getAuthoredReviewId(kostId);
  if (rememberedId) {
    const remembered = reviews.find((review) => review.id === rememberedId);
    if (remembered) return remembered;
  }

  const name = fullName?.trim().toLowerCase();
  if (!name) return null;

  return (
    reviews.find(
      (review) => review.userName?.trim().toLowerCase() === name,
    ) ?? null
  );
}

export function getReviewPermissions(
  user: AuthUserDto | null,
  myReview: PublicReviewDto | null,
): ReviewPermissions {
  const roles = user?.roles?.map((role) => role.toLowerCase()) ?? [];
  const isStaff = roles.some((role) => STAFF_ROLES.includes(role));
  const isAuthor = myReview !== null;
  // A guest sees the write CTA and is redirected to sign-in; an authenticated KostOwner may not write reviews.
  const canWrite =
    user === null || roles.some((role) => WRITE_ROLES.includes(role));

  return {
    isAuthenticated: user !== null,
    isStaff,
    isAuthor,
    canWrite,
    canEdit: isAuthor,
    canDelete: isStaff || isAuthor,
  };
}
