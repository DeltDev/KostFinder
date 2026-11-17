import { describe, expect, it } from "vitest";
import { formatDistance, formatDuration, formatPrice } from "./format";

/** Intl uses a non-breaking space between "Rp" and the amount. */
function normalize(value: string): string {
  return value.replace(/\u00a0/g, " ");
}

describe("formatDistance", () => {
  it("keeps metres below one kilometre", () => {
    expect(formatDistance(0)).toBe("0 m");
    expect(formatDistance(250)).toBe("250 m");
    expect(formatDistance(999)).toBe("999 m");
  });

  it("switches to kilometres with one decimal", () => {
    expect(formatDistance(1000)).toBe("1.0 km");
    expect(formatDistance(1500)).toBe("1.5 km");
    expect(formatDistance(12345)).toBe("12.3 km");
  });
});

describe("formatPrice", () => {
  it("formats rupiah without decimals", () => {
    expect(normalize(formatPrice(0))).toBe("Rp 0");
    expect(normalize(formatPrice(1_500_000))).toBe("Rp 1.500.000");
    expect(normalize(formatPrice(2_750_000))).toBe("Rp 2.750.000");
  });

  it("rounds away fractional rupiah", () => {
    expect(normalize(formatPrice(1_500_000.75))).toBe("Rp 1.500.001");
  });
});

describe("formatDuration", () => {
  it("shows sub-minute durations as less than one minute", () => {
    expect(formatDuration(0)).toBe("< 1 mnt");
    expect(formatDuration(29)).toBe("< 1 mnt");
  });

  it("rounds seconds to the nearest minute", () => {
    expect(formatDuration(60)).toBe("1 mnt");
    expect(formatDuration(90)).toBe("2 mnt");
    expect(formatDuration(3540)).toBe("59 mnt");
  });

  it("shows whole hours when there are no remaining minutes", () => {
    expect(formatDuration(3600)).toBe("1 jam");
    expect(formatDuration(7200)).toBe("2 jam");
  });

  it("shows hours and minutes when both are present", () => {
    expect(formatDuration(5400)).toBe("1 jam 30 mnt");
    expect(formatDuration(3660)).toBe("1 jam 1 mnt");
  });
});
