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
