export const KOST_DRAFT_STORAGE_KEY = "kost_finder_create_kost_draft";

interface DraftImage {
  url?: string | null;
}

/** Minimal shape of the create-kost draft persisted to localStorage. */
export interface KostDraftValues {
  name?: string | null;
  address?: string | null;
  description?: string | null;
  contactName?: string | null;
  contactNumber?: string | null;
  facilityIds?: number[] | null;
  kostImages?: DraftImage[] | null;
}

/** A draft is only worth restoring when the user actually typed something. */
export function hasMeaningfulKostDraft(
  draft: KostDraftValues | null | undefined,
): boolean {
  if (!draft || typeof draft !== "object") return false;

  return Boolean(
    draft.name ||
      draft.address ||
      draft.description ||
      draft.contactName ||
      draft.contactNumber ||
      (draft.facilityIds && draft.facilityIds.length > 0) ||
      (draft.kostImages && draft.kostImages.length > 0),
  );
}

export function readKostDraft<T = KostDraftValues>(
  storage: Storage = window.localStorage,
): T | null {
  try {
    const raw = storage.getItem(KOST_DRAFT_STORAGE_KEY);
    if (!raw) return null;

    const parsed = JSON.parse(raw);
    if (!parsed || typeof parsed !== "object" || Array.isArray(parsed)) {
      return null;
    }

    return parsed as T;
  } catch {
    return null;
  }
}

/**
 * Persists the draft, dropping inline data-URL images so a large upload
 * can never exceed the localStorage quota.
 */
export function saveKostDraft(
  values: KostDraftValues,
  storage: Storage = window.localStorage,
): void {
  try {
    const safeKostImages = (values.kostImages ?? [])
      .filter((img): img is DraftImage => !!img && typeof img.url === "string")
      .filter((img) => !img.url!.startsWith("data:"));

    storage.setItem(
      KOST_DRAFT_STORAGE_KEY,
      JSON.stringify({ ...values, kostImages: safeKostImages }),
    );
  } catch {
    // localStorage quota exceeded or restricted
  }
}

export function clearKostDraft(storage: Storage = window.localStorage): void {
  try {
    storage.removeItem(KOST_DRAFT_STORAGE_KEY);
  } catch {
    // Ignore storage failures.
  }
}
