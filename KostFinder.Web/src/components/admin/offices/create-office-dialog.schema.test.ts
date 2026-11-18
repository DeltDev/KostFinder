import { describe, expect, it } from "vitest";
import { createOfficeSchema } from "./create-office-dialog.schema";

const validOffice = {
  name: "Kantor FMLX",
  city: "Yogyakarta",
  address: "Jl. Kaliurang KM 5",
  latitude: "-7.3482",
  longitude: "110.5186",
};

function issues(overrides: Record<string, unknown> = {}) {
  const result = createOfficeSchema.safeParse({ ...validOffice, ...overrides });
  return result.success ? [] : result.error.issues;
}

function messagesFor(overrides: Record<string, unknown>, path: string): string[] {
  return issues(overrides)
    .filter((issue) => issue.path.join(".") === path)
    .map((issue) => issue.message);
}

describe("createOfficeSchema", () => {
  it("accepts a complete valid payload and trims the values", () => {
    const parsed = createOfficeSchema.parse({
      name: "  Kantor FMLX  ",
      city: "  Yogyakarta  ",
      address: "  Jl. Kaliurang KM 5  ",
      latitude: "  -7.3482  ",
      longitude: "  110.5186  ",
    });

    expect(parsed).toEqual(validOffice);
  });

  it("requires the name, city and address with their length caps", () => {
    expect(messagesFor({ name: "   " }, "name")).toContain(
      "Nama kantor wajib diisi.",
    );
    expect(messagesFor({ name: "a".repeat(151) }, "name")).toContain(
      "Nama kantor maksimal 150 karakter.",
    );
    expect(messagesFor({ city: "   " }, "city")).toContain("Kota wajib diisi.");
    expect(messagesFor({ city: "a".repeat(101) }, "city")).toContain(
      "Kota maksimal 100 karakter.",
    );
    expect(messagesFor({ address: "   " }, "address")).toContain(
      "Alamat wajib diisi.",
    );
    expect(messagesFor({ address: "a".repeat(501) }, "address")).toContain(
      "Alamat maksimal 500 karakter.",
    );
  });

  it("requires numeric coordinates within range", () => {
    expect(messagesFor({ latitude: "   " }, "latitude")).toContain(
      "Latitude wajib diisi.",
    );
    expect(messagesFor({ latitude: "abc" }, "latitude")).toContain(
      "Latitude harus berupa angka yang valid.",
    );
    expect(messagesFor({ latitude: "90.1" }, "latitude")).toContain(
      "Latitude harus berada di antara -90 dan 90.",
    );
    expect(messagesFor({ latitude: "-90.1" }, "latitude")).toContain(
      "Latitude harus berada di antara -90 dan 90.",
    );

    expect(messagesFor({ longitude: "   " }, "longitude")).toContain(
      "Longitude wajib diisi.",
    );
    expect(messagesFor({ longitude: "abc" }, "longitude")).toContain(
      "Longitude harus berupa angka yang valid.",
    );
    expect(messagesFor({ longitude: "180.1" }, "longitude")).toContain(
      "Longitude harus berada di antara -180 dan 180.",
    );
    expect(messagesFor({ longitude: "-180.1" }, "longitude")).toContain(
      "Longitude harus berada di antara -180 dan 180.",
    );
  });

  it("accepts the coordinate boundaries", () => {
    expect(
      createOfficeSchema.safeParse({
        ...validOffice,
        latitude: "-90",
        longitude: "180",
      }).success,
    ).toBe(true);
    expect(
      createOfficeSchema.safeParse({
        ...validOffice,
        latitude: "90",
        longitude: "-180",
      }).success,
    ).toBe(true);
  });
});
