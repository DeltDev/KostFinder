import { describe, expect, it } from "vitest";
import { kostFormSchema } from "./kost-form.schema";

const validKost = {
  name: "Kost Melati",
  type: "Female" as const,
  description: "Kost putri dekat kantor",
  address: "Jl. Argomulyo No. 1",
  gmapsUrl: "",
  latitude: -6.2001,
  longitude: 106.8166,
  facilityIds: [1, 2],
  contactName: "Ibu Sari",
  contactNumber: "081234567890",
  kostImages: [{ url: "/images/kosts/a.webp", displayOrder: 0 }],
};

function issuesFor(overrides: Record<string, unknown> = {}) {
  const result = kostFormSchema.safeParse({ ...validKost, ...overrides });
  if (result.success) return null;

  return Object.fromEntries(
    result.error.issues.map((issue) => [issue.path.join("."), issue.message]),
  );
}

/** A field can emit several issues (e.g. required + format); keep them all. */
function messagesFor(
  overrides: Record<string, unknown>,
  path: string,
): string[] {
  const result = kostFormSchema.safeParse({ ...validKost, ...overrides });
  if (result.success) return [];

  return result.error.issues
    .filter((issue) => issue.path.join(".") === path)
    .map((issue) => issue.message);
}

describe("kostFormSchema", () => {
  it("accepts a complete valid payload", () => {
    expect(kostFormSchema.safeParse(validKost).success).toBe(true);
  });

  it("requires the kost name and caps it at 255 characters", () => {
    expect(issuesFor({ name: "" })).toMatchObject({
      name: "Nama kost wajib diisi",
    });
    expect(issuesFor({ name: "a".repeat(256) })).toMatchObject({
      name: "Nama kost maksimal 255 karakter",
    });
  });

  it("requires a known kost type", () => {
    expect(issuesFor({ type: undefined })).not.toBeNull();
    expect(issuesFor({ type: "Other" })).toMatchObject({
      type: "Pilih tipe penghuni kost",
    });
  });

  it("limits the description to 3000 characters", () => {
    expect(issuesFor({ description: "a".repeat(3001) })).toMatchObject({
      description: "Deskripsi maksimal 3000 karakter",
    });
    expect(issuesFor({ description: "a".repeat(3000) })).toBeNull();
  });

  it("requires an address and caps it at 500 characters", () => {
    expect(issuesFor({ address: "" })).toMatchObject({
      address: "Alamat lengkap wajib diisi",
    });
    expect(issuesFor({ address: "a".repeat(501) })).toMatchObject({
      address: "Alamat maksimal 500 karakter",
    });
  });

  it("only accepts http(s) Google Maps links", () => {
    expect(issuesFor({ gmapsUrl: "" })).toBeNull();
    expect(issuesFor({ gmapsUrl: "   " })).toBeNull();
    expect(issuesFor({ gmapsUrl: "https://maps.app.goo.gl/abc" })).toBeNull();
    expect(issuesFor({ gmapsUrl: "http://maps.google.com/?q=-6.2,106.8" })).toBeNull();
    expect(issuesFor({ gmapsUrl: "ftp://maps.google.com" })).toMatchObject({
      gmapsUrl: "Tautan Google Maps harus diawali dengan http:// atau https://",
    });
    expect(issuesFor({ gmapsUrl: "maps.google.com/?q=-6.2,106.8" })).toMatchObject({
      gmapsUrl: "Tautan Google Maps harus diawali dengan http:// atau https://",
    });
  });

  it("requires numeric coordinates", () => {
    expect(issuesFor({ latitude: undefined })).not.toBeNull();
    expect(issuesFor({ latitude: "abc" })).not.toBeNull();
    expect(issuesFor({ longitude: undefined })).not.toBeNull();
  });

  it("requires the contact name", () => {
    expect(issuesFor({ contactName: "" })).toMatchObject({
      contactName: "Nama kontak pengelola wajib diisi",
    });
    expect(issuesFor({ contactName: "a".repeat(151) })).toMatchObject({
      contactName: "Nama kontak maksimal 150 karakter",
    });
  });

  it("accepts the common WhatsApp number formats", () => {
    const validNumbers = [
      "081234567890",
      "0812 3456 7890",
      "0812-3456-7890",
      "+62 812-3456-7890",
      "6281234567890",
      "(0812) 3456-7890",
    ];

    for (const contactNumber of validNumbers) {
      expect(issuesFor({ contactNumber })).toBeNull();
    }
  });

  it("rejects invalid WhatsApp numbers", () => {
    const invalidNumbers = ["12345", "0812", "0000000000", "abcdefghij"];

    for (const contactNumber of invalidNumbers) {
      expect(issuesFor({ contactNumber })).toMatchObject({
        contactNumber:
          "Format nomor WhatsApp tidak valid (contoh: 081234567890)",
      });
    }
  });

  it("requires a contact number and enforces the 30 character cap", () => {
    expect(messagesFor({ contactNumber: "" }, "contactNumber")).toContain(
      "Nomor kontak / WhatsApp wajib diisi",
    );
    expect(
      messagesFor({ contactNumber: "0".repeat(31) }, "contactNumber"),
    ).toContain("Nomor kontak maksimal 30 karakter");
  });

  it("accepts uploaded and absolute image URLs", () => {
    const validUrls = [
      "/images/temp/kosts/a.webp",
      "/images/kosts/a.webp",
      "http://cdn.test/a.webp",
      "https://cdn.test/a.webp",
    ];

    for (const url of validUrls) {
      expect(
        issuesFor({ kostImages: [{ url, displayOrder: 0 }] }),
      ).toBeNull();
    }
  });

  it("rejects inline data URLs and unknown image paths", () => {
    for (const url of ["data:image/png;base64,AAAA", "a.webp"]) {
      expect(issuesFor({ kostImages: [{ url, displayOrder: 0 }] })).toMatchObject({
        "kostImages.0.url":
          "Foto harus berupa URL yang valid atau diunggah ke server.",
      });
    }
  });

  it("requires a display order for every image", () => {
    expect(issuesFor({ kostImages: [{ url: "/images/kosts/a.webp" }] })).not.toBeNull();
  });

  it("allows an empty facility list and image list", () => {
    expect(issuesFor({ facilityIds: [], kostImages: [] })).toBeNull();
  });

  it("rejects non-numeric facility ids", () => {
    expect(issuesFor({ facilityIds: ["1"] })).not.toBeNull();
  });
});
