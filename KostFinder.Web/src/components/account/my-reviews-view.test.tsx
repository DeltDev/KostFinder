// @vitest-environment jsdom

import { getApiReviewsMe } from "@/api/sdk.gen";
import type { ReviewDtoPagedResult } from "@/api/types.gen";
import { renderWithProviders } from "@/test/test-utils";
import { screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { MyReviewsView } from "./my-reviews-view";

vi.mock("@tanstack/react-router", () => ({
  Link: ({ children, to, params, ...props }: any) => (
    <a href={to} {...props}>
      {children}
    </a>
  ),
  useNavigate: () => vi.fn(),
}));

vi.mock("@/api/sdk.gen", async (importOriginal) => {
  const actual = await importOriginal<typeof import("@/api/sdk.gen")>();
  return {
    ...actual,
    getApiReviewsMe: vi.fn(),
  };
});

const mockGetApiReviewsMe = vi.mocked(getApiReviewsMe);

describe("MyReviewsView", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("renders review cards when data is returned", async () => {
    const pageData: ReviewDtoPagedResult = {
      items: [
        {
          id: "review-1",
          kostId: "kost-1",
          kostName: "Kost Indah Jaya",
          rating: 5,
          cleanlinessRating: 5,
          safetyRating: 4,
          comment: "Lokasi strategis dan sangat nyaman.",
          createdAt: "2026-11-20T10:00:00Z",
        },
      ],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 1,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    };

    mockGetApiReviewsMe.mockResolvedValueOnce({
      data: pageData,
      error: undefined,
      response: new Response(),
    } as any);

    renderWithProviders(<MyReviewsView />);

    await waitFor(() => {
      expect(screen.getByText("Kost Indah Jaya")).toBeInTheDocument();
      expect(
        screen.getByText('"Lokasi strategis dan sangat nyaman."'),
      ).toBeInTheDocument();
    });

    expect(screen.getByText(/Semua ulasan telah dimuat/i)).toBeInTheDocument();
  });

  it("renders empty state when there are no reviews", async () => {
    const emptyData: ReviewDtoPagedResult = {
      items: [],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false,
    };

    mockGetApiReviewsMe.mockResolvedValueOnce({
      data: emptyData,
      error: undefined,
      response: new Response(),
    } as any);

    renderWithProviders(<MyReviewsView />);

    await waitFor(() => {
      expect(screen.getByText("Belum ada ulasan")).toBeInTheDocument();
    });
  });

  it("debounces search input before triggering API call", async () => {
    const emptyData: ReviewDtoPagedResult = {
      items: [],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false,
    };

    mockGetApiReviewsMe.mockResolvedValue({
      data: emptyData,
      error: undefined,
      response: new Response(),
    } as any);

    const user = userEvent.setup();
    renderWithProviders(<MyReviewsView />);

    const searchInput = screen.getByPlaceholderText(/Cari ulasan atau nama kost/i);
    await user.type(searchInput, "Mawar");

    await waitFor(
      () => {
        expect(mockGetApiReviewsMe).toHaveBeenCalledWith(
          expect.objectContaining({
            query: expect.objectContaining({
              SearchTerm: "Mawar",
            }),
          }),
        );
      },
      { timeout: 1500 },
    );
  });
});
