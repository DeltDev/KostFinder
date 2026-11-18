import { describe, expect, it } from "vitest";
import { updateRoomAvailabilitySchema } from "./update-room-availability-dialog.schema";

function issues(value: unknown) {
  const result = updateRoomAvailabilitySchema.safeParse({
    availableRooms: value,
  });
  return result.success ? [] : result.error.issues;
}

function messagesFor(value: unknown): string[] {
  return issues(value).map((issue) => issue.message);
}

describe("updateRoomAvailabilitySchema", () => {
  it("accepts non-negative integers up to 999", () => {
    for (const availableRooms of ["0", "1", "12", "999"]) {
      expect(
        updateRoomAvailabilitySchema.safeParse({ availableRooms }).success,
      ).toBe(true);
    }
  });

  it("trims the input before validating", () => {
    const parsed = updateRoomAvailabilitySchema.parse({
      availableRooms: "  12  ",
    });

    expect(parsed.availableRooms).toBe("12");
  });

  it("requires a value", () => {
    expect(messagesFor("")).toContain("Jumlah unit kamar wajib diisi.");
    expect(messagesFor("   ")).toContain("Jumlah unit kamar wajib diisi.");
  });

  it("rejects negative, fractional and non-numeric values", () => {
    for (const availableRooms of ["-1", "1.5", "abc"]) {
      expect(messagesFor(availableRooms)).toContain(
        "Jumlah unit kamar harus berupa bilangan bulat tidak negatif (>= 0).",
      );
    }
  });

  it("caps the value at 999 units", () => {
    expect(messagesFor("1000")).toContain(
      "Jumlah unit kamar maksimal 999 unit.",
    );
  });
});
