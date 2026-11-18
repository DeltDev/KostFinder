import { describe, expect, it } from "vitest";
import type { FeaturedOfficeGroupDto, PublicReviewDto } from "@/api/types.gen";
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
  const offices: FeaturedOfficeGroupDto[] = [
    {
      officeId: "salatiga-1",
      officeName: "PT. Formulatrix Indonesia Salatiga",
      city: "Salatiga",
      kosts: [
        {
          id: "kost-a",
          name: "Kost A",
          type: "Female",
          address: "Jl. Contoh, Salatiga",
          primaryThumbnailUrl: "/images/a.webp",
          distanceToOfficeMeters: 566,
          basePriceMonthly: 850000,
          availableRooms: 2,
          facilities: ["Wi-Fi"],
          contactNumber: "6281234567890",
        },
      ],
    },
    {
      officeId: "salatiga-2",
      officeName: "Formulatrix New Building (PT. Promanufacture Indonesia) Salatiga",
      city: "Salatiga",
      kosts: [],
    },
    {
      officeId: "semarang",
      officeName: "PT. Promanufacture Indonesia Semarang",
      city: "Semarang",
      kosts: [],
    },
    {
      officeId: "bandung",
      officeName: "Formulatrix Bandung Innovation Lab",
      city: "Bandung",
      kosts: [],
    },
  ];
  const groups = buildFeaturedOfficeGroups(offices);

  it("creates one group per office with the expected headings", () => {
    expect(groups.map((group) => group.title)).toEqual([
      "Kost Pilihan Dekat Kantor Salatiga",
      "Kost Pilihan Dekat Kantor Salatiga — New Building",
      "Kost Pilihan Dekat Kantor Semarang",
      "Kost Pilihan Dekat Kantor Bandung",
    ]);
  });

  it("maps each kost with its per-office distance and contact number", () => {
    expect(groups[0].kosts).toEqual([
      {
        id: "kost-a",
        name: "Kost A",
        type: "Female",
        address: "Jl. Contoh, Salatiga",
        primaryImage: "/images/a.webp",
        distanceMeters: 566,
        basePriceMonthly: 850000,
        availableRooms: 2,
        facilities: ["Wi-Fi"],
        contactNumber: "6281234567890",
      },
    ]);
  });

  it("returns no groups when the response has no offices", () => {
    expect(buildFeaturedOfficeGroups()).toEqual([]);
    expect(buildFeaturedOfficeGroups(null)).toEqual([]);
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
