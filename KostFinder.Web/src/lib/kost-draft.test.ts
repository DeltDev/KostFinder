import { describe, expect, it } from "vitest";
import {
  KOST_DRAFT_STORAGE_KEY,
  clearKostDraft,
  hasMeaningfulKostDraft,
  readKostDraft,
  saveKostDraft,
} from "./kost-draft";

describe("hasMeaningfulKostDraft", () => {
  it("rejects empty drafts", () => {
    expect(hasMeaningfulKostDraft(null)).toBe(false);
    expect(hasMeaningfulKostDraft(undefined)).toBe(false);
    expect(hasMeaningfulKostDraft({})).toBe(false);
    expect(hasMeaningfulKostDraft({ facilityIds: [], kostImages: [] })).toBe(
      false,
    );
  });

  it("accepts drafts with any user-entered field", () => {
    expect(hasMeaningfulKostDraft({ name: "Kost Melati" })).toBe(true);
    expect(hasMeaningfulKostDraft({ address: "Jl. Argomulyo" })).toBe(true);
    expect(hasMeaningfulKostDraft({ contactNumber: "081234567890" })).toBe(true);
    expect(hasMeaningfulKostDraft({ facilityIds: [1] })).toBe(true);
    expect(hasMeaningfulKostDraft({ kostImages: [{ url: "/a.webp" }] })).toBe(
      true,
    );
  });
});

describe("saveKostDraft", () => {
  it("stores the draft as JSON", () => {
    saveKostDraft({ name: "Kost Melati", facilityIds: [1, 2] });

    const raw = window.localStorage.getItem(KOST_DRAFT_STORAGE_KEY);
    expect(raw).not.toBeNull();
    expect(JSON.parse(raw!)).toMatchObject({
      name: "Kost Melati",
      facilityIds: [1, 2],
    });
  });

  it("drops inline data-URL images so the quota is not exceeded", () => {
    saveKostDraft({
      name: "Kost Melati",
      kostImages: [
        { url: "/images/temp/kosts/a.webp" },
        { url: "data:image/png;base64,AAAA" },
        { url: null },
      ],
    });

    const stored = readKostDraft();
    expect(stored?.kostImages).toEqual([{ url: "/images/temp/kosts/a.webp" }]);
  });
});

describe("readKostDraft", () => {
  it("reads back a saved draft", () => {
    saveKostDraft({ name: "Kost Melati", address: "Jl. Argomulyo" });

    expect(readKostDraft()).toMatchObject({
      name: "Kost Melati",
      address: "Jl. Argomulyo",
    });
  });

  it("returns null when nothing is stored", () => {
    expect(readKostDraft()).toBeNull();
  });

  it("returns null for corrupt or non-object JSON", () => {
    window.localStorage.setItem(KOST_DRAFT_STORAGE_KEY, "{not json");
    expect(readKostDraft()).toBeNull();

    window.localStorage.setItem(KOST_DRAFT_STORAGE_KEY, "[1,2,3]");
    expect(readKostDraft()).toBeNull();

    window.localStorage.setItem(KOST_DRAFT_STORAGE_KEY, "null");
    expect(readKostDraft()).toBeNull();
  });
});

describe("clearKostDraft", () => {
  it("removes the stored draft", () => {
    saveKostDraft({ name: "Kost Melati" });
    clearKostDraft();

    expect(window.localStorage.getItem(KOST_DRAFT_STORAGE_KEY)).toBeNull();
  });
});
