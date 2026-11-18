import type {
  CreateRoomImageDto,
  RoomDetailResponseDto,
} from "@/api/types.gen";
import { describe, expect, it } from "vitest";
import {
  ROOM_DRAFT_PREFIX,
  clearRoomDraft,
  formatDraftTime,
  getRoomDraftKey,
  readRoomDraft,
  toRoomFacilityIds,
  toRoomFormValues,
  toRoomImages,
  writeRoomDraft,
} from "./room-draft";

describe("getRoomDraftKey", () => {
  it("uses a stable key per kost and room", () => {
    expect(getRoomDraftKey("kost-1")).toBe(`${ROOM_DRAFT_PREFIX}:kost-1:new`);
    expect(getRoomDraftKey("kost-1", "room-9")).toBe(
      `${ROOM_DRAFT_PREFIX}:kost-1:room-9`,
    );
  });
});

describe("room draft storage", () => {
  it("round-trips a draft through sessionStorage", () => {
    const key = getRoomDraftKey("kost-1");
    const draft = {
      values: { name: "Kamar A", priceMonthly: "1500000" },
      facilityIds: [1, 2],
      images: [{ imagePath: "/images/a.webp" }],
      savedAt: 1_700_000_000_000,
    };

    writeRoomDraft(key, draft);

    expect(readRoomDraft(key)).toEqual(draft);
  });

  it("returns null when there is no draft", () => {
    expect(readRoomDraft(getRoomDraftKey("kost-1"))).toBeNull();
  });

  it("returns null for corrupt JSON or a missing values object", () => {
    const key = getRoomDraftKey("kost-1");

    window.sessionStorage.setItem(key, "{broken");
    expect(readRoomDraft(key)).toBeNull();

    window.sessionStorage.setItem(key, JSON.stringify({ facilityIds: [1] }));
    expect(readRoomDraft(key)).toBeNull();
  });

  it("normalizes missing collections and savedAt", () => {
    const key = getRoomDraftKey("kost-1");
    window.sessionStorage.setItem(key, JSON.stringify({ values: { name: "A" } }));

    expect(readRoomDraft(key)).toEqual({
      values: { name: "A" },
      facilityIds: [],
      images: [],
      savedAt: 0,
    });
  });

  it("clears a stored draft", () => {
    const key = getRoomDraftKey("kost-1");
    writeRoomDraft(key, {
      values: { name: "A" },
      facilityIds: [],
      images: [],
      savedAt: 1,
    });

    clearRoomDraft(key);

    expect(window.sessionStorage.getItem(key)).toBeNull();
  });
});

describe("toRoomFormValues", () => {
  it("returns empty defaults when there is no room", () => {
    expect(toRoomFormValues(null)).toEqual({
      name: "",
      priceMonthly: "",
      availableRooms: "1",
      length: "",
      width: "",
      description: "",
    });
  });

  it("converts numeric fields to strings for the form inputs", () => {
    expect(
      toRoomFormValues({
        id: "room-1",
        name: "Kamar A",
        priceMonthly: 1_500_000,
        availableRooms: 3,
        length: 3.5,
        width: 4,
        description: "Kamar mandi dalam",
      }),
    ).toEqual({
      name: "Kamar A",
      priceMonthly: "1500000",
      availableRooms: "3",
      length: "3.5",
      width: "4",
      description: "Kamar mandi dalam",
    });
  });
});

describe("toRoomImages", () => {
  it("keeps existing thumbnails and derives them for webp images", () => {
    const images: CreateRoomImageDto[] = toRoomImages({
      images: [
        { imagePath: "/images/rooms/a.webp", displayOrder: 2 },
        {
          imagePath: "/images/rooms/b.webp",
          thumbnailPath: "/images/rooms/b-custom.webp",
        },
        { imagePath: "https://cdn.test/c.jpg", caption: "Depan" },
      ],
    } as RoomDetailResponseDto);

    expect(images).toEqual([
      {
        imagePath: "/images/rooms/a.webp",
        thumbnailPath: "/images/rooms/a_thumb.webp",
        caption: "",
        displayOrder: 2,
      },
      {
        imagePath: "/images/rooms/b.webp",
        thumbnailPath: "/images/rooms/b-custom.webp",
        caption: "",
        displayOrder: 1,
      },
      {
        imagePath: "https://cdn.test/c.jpg",
        thumbnailPath: "https://cdn.test/c.jpg",
        caption: "Depan",
        displayOrder: 2,
      },
    ]);
  });

  it("returns an empty array when there are no images", () => {
    expect(toRoomImages()).toEqual([]);
  });
});

describe("toRoomFacilityIds", () => {
  it("keeps only defined facility ids", () => {
    expect(
      toRoomFacilityIds({
        facilities: [{ id: 1 }, { name: "Tanpa id" }, { id: 5 }],
      } as RoomDetailResponseDto),
    ).toEqual([1, 5]);
  });

  it("returns an empty array without facilities", () => {
    expect(toRoomFacilityIds(null)).toEqual([]);
  });
});

describe("formatDraftTime", () => {
  it("shows a dash when there is no timestamp", () => {
    expect(formatDraftTime()).toBe("-");
    expect(formatDraftTime(0)).toBe("-");
  });

  it("formats a timestamp for the draft banner", () => {
    const formatted = formatDraftTime(
      new Date("2026-01-15T10:30:00+07:00").getTime(),
    );

    expect(formatted).not.toBe("-");
    expect(formatted).toContain("2026");
  });
});
