import { beforeEach, describe, expect, it } from "vitest";
import type { PublicReviewDto } from "@/api/types.gen";
import {
  forgetAuthoredReview,
  getAuthoredReviewId,
  getReviewPermissions,
  rememberAuthoredReview,
  resolveMyReview,
} from "./review-identity";

function review(id: string, userName: string): PublicReviewDto {
  return {
    id,
    userName,
    rating: 5,
    cleanlinessRating: 4,
    safetyRating: 3,
    comment: "Bagus",
    images: [],
    createdAt: "2026-11-13T02:59:31Z",
  };
}

describe("authored review storage", () => {
  beforeEach(() => {
    window.localStorage.clear();
  });

  it("remembers one review per kost and forgets it on delete", () => {
    rememberAuthoredReview("kost-1", "review-1");
    rememberAuthoredReview("kost-2", "review-2");

    expect(getAuthoredReviewId("kost-1")).toBe("review-1");
    expect(getAuthoredReviewId("kost-2")).toBe("review-2");

    forgetAuthoredReview("kost-1");

    expect(getAuthoredReviewId("kost-1")).toBeNull();
    expect(getAuthoredReviewId("kost-2")).toBe("review-2");
  });

  it("ignores corrupted storage", () => {
    window.localStorage.setItem("kostfinder:authored-reviews", "not-json");

    expect(getAuthoredReviewId("kost-1")).toBeNull();
  });
});

describe("resolveMyReview", () => {
  beforeEach(() => {
    window.localStorage.clear();
  });

  const reviews = [
    review("review-1", "Budi Santoso"),
    review("review-2", "Siti Rahmawati"),
  ];

  it("prefers the remembered review id over the display name", () => {
    rememberAuthoredReview("kost-1", "review-2");

    expect(
      resolveMyReview(reviews, {
        kostId: "kost-1",
        fullName: "Budi Santoso",
      })?.id,
    ).toBe("review-2");
  });

  it("falls back to a trimmed, case-insensitive name match", () => {
    expect(
      resolveMyReview(reviews, {
        kostId: "kost-1",
        fullName: "  budi santoso ",
      })?.id,
    ).toBe("review-1");
  });

  it("returns null without a remembered id or a name", () => {
    expect(
      resolveMyReview(reviews, { kostId: "kost-1", fullName: null }),
    ).toBeNull();
  });
});

describe("getReviewPermissions", () => {
  const ownReview = review("review-1", "Budi Santoso");

  it("lets a guest see the write CTA but not edit or delete", () => {
    const permissions = getReviewPermissions(null, null);

    expect(permissions.canWrite).toBe(true);
    expect(permissions.isAuthenticated).toBe(false);
    expect(permissions.canEdit).toBe(false);
    expect(permissions.canDelete).toBe(false);
  });

  it("hides the write CTA from a KostOwner-only account", () => {
    const permissions = getReviewPermissions(
      { id: "owner-1", roles: ["KostOwner"] },
      null,
    );

    expect(permissions.canWrite).toBe(false);
    expect(permissions.isStaff).toBe(false);
  });

  it("lets the author edit and delete their review", () => {
    const permissions = getReviewPermissions(
      { id: "user-1", roles: ["User"] },
      ownReview,
    );

    expect(permissions.isAuthor).toBe(true);
    expect(permissions.canEdit).toBe(true);
    expect(permissions.canDelete).toBe(true);
  });

  it("lets staff delete but not edit someone else's review", () => {
    const permissions = getReviewPermissions(
      { id: "admin-1", roles: ["Admin"] },
      null,
    );

    expect(permissions.isStaff).toBe(true);
    expect(permissions.canDelete).toBe(true);
    expect(permissions.canEdit).toBe(false);
  });
});
