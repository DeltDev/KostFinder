import { describe, expect, it } from "vitest";
import { roomFormSchema } from "./room-form.schema";

const validRoom = {
  name: "Kamar A",
  priceMonthly: "1500000",
  availableRooms: "2",
  length: "3.5",
  width: "4",
  description: "Kamar mandi dalam",
};

function issuesFor(overrides: Record<string, unknown> = {}) {
  const result = roomFormSchema.safeParse({ ...validRoom, ...overrides });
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
  const result = roomFormSchema.safeParse({ ...validRoom, ...overrides });
  if (result.success) return [];

  return result.error.issues
    .filter((issue) => issue.path.join(".") === path)
    .map((issue) => issue.message);
}

describe("roomFormSchema", () => {
  it("accepts a complete valid payload", () => {
    expect(roomFormSchema.safeParse(validRoom).success).toBe(true);
  });

  it("trims the room name and requires it", () => {
    expect(issuesFor({ name: "   " })).toMatchObject({
      name: "Nama tipe kamar wajib diisi.",
    });
    expect(issuesFor({ name: "a".repeat(101) })).toMatchObject({
      name: "Nama tipe kamar maksimal 100 karakter.",
    });
  });

  it("requires a monthly price greater than zero", () => {
    expect(messagesFor({ priceMonthly: "" }, "priceMonthly")).toContain(
      "Tarif sewa bulanan wajib diisi.",
    );
    for (const priceMonthly of ["0", "-1", "abc", "1,5"]) {
      expect(issuesFor({ priceMonthly })).toMatchObject({
        priceMonthly: "Tarif sewa per bulan harus berupa angka lebih dari 0.",
      });
    }
    expect(issuesFor({ priceMonthly: " 2500000 " })).toBeNull();
  });

  it("requires a non-negative integer availability", () => {
    expect(issuesFor({ availableRooms: "" })).toMatchObject({
      availableRooms: "Jumlah kamar wajib diisi.",
    });
    expect(issuesFor({ availableRooms: "0" })).toBeNull();
    for (const availableRooms of ["-1", "1.5", "abc"]) {
      expect(issuesFor({ availableRooms })).toMatchObject({
        availableRooms:
          "Jumlah kamar harus berupa bilangan bulat tidak negatif.",
      });
    }
  });

  it("allows empty dimensions", () => {
    expect(issuesFor({ length: "", width: "" })).toBeNull();
  });

  it("validates room dimensions between 0 and 99.99 metres", () => {
    expect(issuesFor({ length: "99.99", width: "0.5" })).toBeNull();

    for (const value of ["0", "-1", "100", "abc"]) {
      expect(issuesFor({ length: value })).toMatchObject({
        length: "Panjang kamar harus berupa angka valid (0 - 99.99 meter).",
      });
      expect(issuesFor({ width: value })).toMatchObject({
        width: "Lebar kamar harus berupa angka valid (0 - 99.99 meter).",
      });
    }
  });

  it("caps the description at 1000 characters", () => {
    expect(issuesFor({ description: "a".repeat(1001) })).toMatchObject({
      description: "Deskripsi maksimal 1000 karakter.",
    });
    expect(issuesFor({ description: "a".repeat(1000) })).toBeNull();
  });
});
