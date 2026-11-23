import { describe, expect, it } from "vitest";
import {
  formatIconLabel,
  isKnownIconName,
  normalizeIconName,
} from "./facility-icon";

describe("facility icon names", () => {
  it("normalizes slugs and legacy PascalCase values to the same slug", () => {
    expect(normalizeIconName(" Bath ")).toBe("bath");
    expect(normalizeIconName("AirVent")).toBe("air-vent");
    expect(normalizeIconName("washing_machine")).toBe("washing-machine");
    expect(normalizeIconName("shield-check")).toBe("shield-check");
    expect(normalizeIconName(null)).toBe("");
  });

  it("recognizes lucide slugs but rejects unknown or empty names", () => {
    expect(isKnownIconName("bath")).toBe(true);
    expect(isKnownIconName("air-vent")).toBe(true);
    expect(isKnownIconName("desk")).toBe(false);
    expect(isKnownIconName("")).toBe(false);
  });

  it("formats slugs into readable labels", () => {
    expect(formatIconLabel("washing-machine")).toBe("Washing machine");
    expect(formatIconLabel("cctv")).toBe("CCTV");
    expect(formatIconLabel("wifi")).toBe("WiFi");
    expect(formatIconLabel("")).toBe("");
  });
});
