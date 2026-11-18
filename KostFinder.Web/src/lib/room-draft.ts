import type {
  CreateRoomImageDto,
  RoomDetailResponseDto,
} from "@/api/types.gen";

export const ROOM_DRAFT_PREFIX = "kostfinder:room-draft";

/** Values persisted for an in-progress room form (all numeric inputs are strings). */
export interface RoomDraftValues {
  name?: string;
  priceMonthly?: string;
  availableRooms?: string;
  length?: string;
  width?: string;
  description?: string;
}

export interface RoomDraft {
  values: RoomDraftValues;
  facilityIds: number[];
  images: CreateRoomImageDto[];
  savedAt: number;
}

export function getRoomDraftKey(kostId: string, roomId?: string): string {
  return `${ROOM_DRAFT_PREFIX}:${kostId}:${roomId ?? "new"}`;
}

export function readRoomDraft(key: string): RoomDraft | null {
  if (typeof window === "undefined") return null;

  try {
    const raw = window.sessionStorage.getItem(key);
    if (!raw) return null;

    const parsed = JSON.parse(raw) as Partial<RoomDraft> | null;
    if (!parsed?.values || typeof parsed.values !== "object") return null;

    return {
      values: parsed.values,
      facilityIds: Array.isArray(parsed.facilityIds) ? parsed.facilityIds : [],
      images: Array.isArray(parsed.images) ? parsed.images : [],
      savedAt: typeof parsed.savedAt === "number" ? parsed.savedAt : 0,
    };
  } catch {
    return null;
  }
}

export function writeRoomDraft(key: string, draft: RoomDraft): void {
  if (typeof window === "undefined") return;

  try {
    window.sessionStorage.setItem(key, JSON.stringify(draft));
  } catch {
    // Storage can be unavailable (private mode/quota); the form still works without a draft.
  }
}

export function clearRoomDraft(key: string): void {
  if (typeof window === "undefined") return;

  try {
    window.sessionStorage.removeItem(key);
  } catch {
    // Ignore storage failures.
  }
}

export function formatDraftTime(timestamp?: number): string {
  if (!timestamp) return "-";

  return new Intl.DateTimeFormat("id-ID", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(timestamp));
}

export function toRoomFormValues(
  data?: RoomDetailResponseDto | null,
): RoomDraftValues {
  return {
    name: data?.name ?? "",
    priceMonthly: data?.priceMonthly != null ? String(data.priceMonthly) : "",
    availableRooms:
      data?.availableRooms != null ? String(data.availableRooms) : "1",
    length: data?.length != null ? String(data.length) : "",
    width: data?.width != null ? String(data.width) : "",
    description: data?.description ?? "",
  };
}

export function toRoomImages(
  data?: RoomDetailResponseDto | null,
): CreateRoomImageDto[] {
  return (data?.images ?? []).map((img, idx) => ({
    imagePath: img.imagePath,
    thumbnailPath:
      img.thumbnailPath ||
      (img.imagePath ? img.imagePath.replace(/\.webp$/i, "_thumb.webp") : ""),
    caption: img.caption ?? "",
    displayOrder: img.displayOrder ?? idx,
  }));
}

export function toRoomFacilityIds(
  data?: RoomDetailResponseDto | null,
): number[] {
  return (data?.facilities ?? [])
    .map((f) => f.id)
    .filter((id): id is number => id != null);
}
