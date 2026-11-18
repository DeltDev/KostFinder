import { describe, expect, it } from "vitest";
import { extractCoordsFromGmapsUrl } from "./gmaps";

describe("extractCoordsFromGmapsUrl", () => {
  it("reads coordinates from the @lat,lng path segment", () => {
    expect(
      extractCoordsFromGmapsUrl(
        "https://www.google.com/maps/@-6.2001,106.8166,15z",
      ),
    ).toEqual({ lat: -6.2001, lng: 106.8166 });
  });

  it("reads coordinates from a q= query parameter", () => {
    expect(
      extractCoordsFromGmapsUrl(
        "https://maps.google.com/?q=-6.9175,107.6191&z=15",
      ),
    ).toEqual({ lat: -6.9175, lng: 107.6191 });
  });

  it("reads coordinates from an ll= query parameter", () => {
    expect(
      extractCoordsFromGmapsUrl(
        "https://maps.google.com/maps?ll=-6.2,106.8&output=embed",
      ),
    ).toEqual({ lat: -6.2, lng: 106.8 });
  });

  it("reads coordinates from the !3d!4d data segment", () => {
    expect(
      extractCoordsFromGmapsUrl(
        "https://www.google.com/maps/place/Kost/data=!4m6!3m5!1s0x0!8m2!3d-6.2!4d106.8",
      ),
    ).toEqual({ lat: -6.2, lng: 106.8 });
  });

  it("prefers the place marker over the viewport for a place URL", () => {
    // The place's resolved location used by Google Maps (-7.4854922746569175,
    // 110.21815922034494) is not part of the URL and cannot be extracted by a
    // URL parser; only the viewport and marker coordinates are available.
    expect(
      extractCoordsFromGmapsUrl(
        "https://www.google.com/maps/place/RSUD+Tidar+Kota+Magelang/@-7.4859759,110.2175991,329m/data=!3m1!1e3!4m6!3m5!1s0x2e7a8f44a39a372d:0x5ab48fd226d850c7!8m2!3d-7.4855518!4d110.2181373!16s%2Fg%2F11bvtfhpgd?entry=ttu&g_ep=EgoyMDI2MTExNS4wIKXMDSoASAFQAw%3D%3D",
      ),
    ).toEqual({ lat: -7.4855518, lng: 110.2181373 });
  });

  it("rejects coordinates outside the valid range", () => {
    expect(
      extractCoordsFromGmapsUrl("https://www.google.com/maps/@91.0,106.8,15z"),
    ).toBeNull();
    expect(
      extractCoordsFromGmapsUrl("https://www.google.com/maps/@-6.2,181.0,15z"),
    ).toBeNull();
  });

  it("returns null when the URL has no coordinates", () => {
    expect(
      extractCoordsFromGmapsUrl("https://www.google.com/maps/place/Monas"),
    ).toBeNull();
  });

  it("returns null for empty or non-numeric input", () => {
    expect(extractCoordsFromGmapsUrl("")).toBeNull();
    expect(
      extractCoordsFromGmapsUrl("https://www.google.com/maps/@abc,def,15z"),
    ).toBeNull();
  });
});
