// @vitest-environment jsdom

import { getApiReviewsMe } from "@/api/sdk.gen";
import type { ReviewDtoPagedResult } from "@/api/types.gen";
import { renderHookWithProviders } from "@/test/test-utils";
import { act, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { useMyReviews } from "./use-my-reviews";

vi.mock("@/api/sdk.gen", async (importOriginal) => {
  const actual = await importOriginal<typeof import("@/api/sdk.gen")>();
  return {
    ...actual,
    getApiReviewsMe: vi.fn(),
  };
});

const mockGetApiReviewsMe = vi.mocked(getApiReviewsMe);

describe("useMyReviews", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("fetches the first page of my reviews successfully", async () => {
    const page1: ReviewDtoPagedResult = {
      items: [
        {
          id: "review-1",
          kostId: "kost-1",
          kostName: "Kost Melati",
          rating: 5,
          comment: "Bagus dan nyaman",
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
      data: page1,
      error: undefined,
      response: new Response(),
    } as any);

    const { result } = renderHookWithProviders(() =>
      useMyReviews({ searchTerm: "Melati", rating: 5 }),
    );

    await waitFor(() => expect(result.current.isSuccess).toBe(true));

    expect(mockGetApiReviewsMe).toHaveBeenCalledWith(
      expect.objectContaining({
        query: expect.objectContaining({
          SearchTerm: "Melati",
          Rating: 5,
          PageNumber: 1,
          PageSize: 10,
        }),
      }),
    );

    expect(result.current.items).toHaveLength(1);
    expect(result.current.items[0].id).toBe("review-1");
    expect(result.current.totalCount).toBe(1);
    expect(result.current.isAllFetched).toBe(true);
    expect(result.current.hasNextPage).toBe(false);
  });

  it("fetches subsequent pages and deduplicates items", async () => {
    const page1: ReviewDtoPagedResult = {
      items: [
        { id: "review-1", kostName: "Kost 1", rating: 5 },
        { id: "review-2", kostName: "Kost 2", rating: 4 },
      ],
      pageNumber: 1,
      pageSize: 2,
      totalCount: 3,
      totalPages: 2,
      hasNextPage: true,
      hasPreviousPage: false,
    };

    const page2: ReviewDtoPagedResult = {
      items: [
        { id: "review-2", kostName: "Kost 2 (duplicate)", rating: 4 },
        { id: "review-3", kostName: "Kost 3", rating: 5 },
      ],
      pageNumber: 2,
      pageSize: 2,
      totalCount: 3,
      totalPages: 2,
      hasNextPage: false,
      hasPreviousPage: true,
    };

    mockGetApiReviewsMe
      .mockResolvedValueOnce({
        data: page1,
        error: undefined,
        response: new Response(),
      } as any)
      .mockResolvedValueOnce({
        data: page2,
        error: undefined,
        response: new Response(),
      } as any);

    const { result } = renderHookWithProviders(() =>
      useMyReviews({ pageSize: 2 }),
    );

    await waitFor(() => expect(result.current.isSuccess).toBe(true));
    expect(result.current.items).toHaveLength(2);
    expect(result.current.hasNextPage).toBe(true);
    expect(result.current.isAllFetched).toBe(false);

    await act(async () => {
      await result.current.fetchNextPage();
    });

    await waitFor(() => expect(result.current.items).toHaveLength(3));
    expect(result.current.items.map((i) => i.id)).toEqual([
      "review-1",
      "review-2",
      "review-3",
    ]);
    expect(result.current.isAllFetched).toBe(true);
    expect(result.current.hasNextPage).toBe(false);
  });
});
