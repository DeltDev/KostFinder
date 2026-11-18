import { describe, expect, it } from "vitest";
import type { PublicReviewDto } from "@/api/types.gen";
import {
  buildFeaturedOfficeGroups,
  formatAverage,
  summarizeReviews,
} from "./utils";

function review(values: Partial<PublicReviewDto>): PublicReviewDto {
  return {
    id: values.id,
    rating: 5,
    comment: "Bagus",
    createdAt: "2026-11-13T02:59:31Z",
    ...values,
  };
}

describe("summarizeReviews", () => {
  it("returns a zeroed summary for an empty page", () => {
    expect(summarizeReviews([])).toEqual({
      averageRating: 0,
      cleanlinessRating: null,
      safetyRating: null,
      totalReviews: 0,
    });
  });

  it("averages only the ratings that are present", () => {
    const summary = summarizeReviews([
      review({ id: "1", rating: 5, cleanlinessRating: 5, safetyRating: 4 }),
      review({ id: "2", rating: 3, cleanlinessRating: null, safetyRating: 2 }),
    ]);

    expect(summary.averageRating).toBe(4);
    expect(summary.cleanlinessRating).toBe(5);
    expect(summary.safetyRating).toBe(3);
    expect(summary.totalReviews).toBe(2);
  });

  it("reports a missing sub-rating instead of treating it as zero", () => {
    const summary = summarizeReviews([
      review({ id: "1", cleanlinessRating: null, safetyRating: null }),
    ]);

    expect(summary.cleanlinessRating).toBeNull();
    expect(summary.safetyRating).toBeNull();
  });
});

describe("buildFeaturedOfficeGroups", () => {
  const groups = buildFeaturedOfficeGroups();

  it("creates one group per office with the expected headings", () => {
    expect(groups.map((group) => group.title)).toEqual([
      "Kost Pilihan Dekat Kantor Salatiga",
      "Kost Pilihan Dekat Kantor Salatiga — New Building",
      "Kost Pilihan Dekat Kantor Semarang",
      "Kost Pilihan Dekat Kantor Bandung",
    ]);
  });

  it("keeps only available kosts in the office city, nearest first, at most three", () => {
    for (const group of groups) {
      expect(group.kosts).toHaveLength(Math.min(3, group.kosts.length));
      expect(
        group.kosts.every(
          (kost) =>
            kost.availableRooms > 0 &&
            kost.address.includes(group.city),
        ),
      ).toBe(true);
      const distances = group.kosts.map(
        (kost) =>
          kost.officeDistances.find((entry) => entry.officeId === group.office.id)
            ?.distanceMeters ?? Number.MAX_SAFE_INTEGER,
      );
      expect(distances).toEqual([...distances].sort((a, b) => a - b));
    }
  });

  it("orders the two Salatiga offices differently", () => {
    expect(groups[0].kosts.map((kost) => kost.name)).toEqual([
      "Kost Putri Melati Cantika",
      "Kost Griya Formulatrix Asri",
      "Kost Putra Garuda Perkasa",
    ]);
    expect(groups[1].kosts.map((kost) => kost.name)).toEqual([
      "Kost Griya Formulatrix Asri",
      "Kost Putra Garuda Perkasa",
      "Kost Putri Melati Cantika",
    ]);
  });
});

describe("formatAverage", () => {
  it("rounds to one decimal", () => {
    expect(formatAverage(4.83)).toBe("4.8");
    expect(formatAverage(4)).toBe("4.0");
  });

  it("shows an en dash when no review rated the field", () => {
    expect(formatAverage(null)).toBe("–");
    expect(formatAverage(undefined)).toBe("–");
  });
});
