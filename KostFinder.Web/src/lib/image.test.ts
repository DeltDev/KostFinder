import { client } from "@/api/client.gen";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { getImageUrl } from "./image";

describe("getImageUrl", () => {
  beforeEach(() => {
    vi.stubEnv("VITE_API_BASE_URL", "");
    client.setConfig({ baseUrl: "" });
  });

  afterEach(() => {
    client.setConfig({ baseUrl: "" });
  });

  it("returns the placeholder for empty values", () => {
    expect(getImageUrl()).toBe("/images/placeholder.webp");
    expect(getImageUrl(null)).toBe("/images/placeholder.webp");
    expect(getImageUrl("")).toBe("/images/placeholder.webp");
  });

  it("leaves absolute and inline URLs untouched", () => {
    const urls = [
      "http://example.com/a.webp",
      "https://images.unsplash.com/photo.jpg",
      "data:image/png;base64,AAAA",
      "blob:http://localhost/1234",
    ];

    for (const url of urls) {
      expect(getImageUrl(url)).toBe(url);
    }
  });

  it("prefixes relative paths with the client base URL", () => {
    client.setConfig({ baseUrl: "http://localhost:5144" });

    expect(getImageUrl("images/kosts/a.webp")).toBe(
      "http://localhost:5144/images/kosts/a.webp",
    );
    expect(getImageUrl("/images/kosts/a.webp")).toBe(
      "http://localhost:5144/images/kosts/a.webp",
    );
  });

  it("normalizes trailing slashes on the base URL", () => {
    client.setConfig({ baseUrl: "http://localhost:5144///" });

    expect(getImageUrl("/images/kosts/a.webp")).toBe(
      "http://localhost:5144/images/kosts/a.webp",
    );
  });

  it("keeps relative paths when no base URL is configured", () => {
    expect(getImageUrl("/images/kosts/a.webp")).toBe("/images/kosts/a.webp");
    expect(getImageUrl("images/kosts/a.webp")).toBe("/images/kosts/a.webp");
  });

  it("falls back to the VITE_API_BASE_URL env when the client has none", () => {
    vi.stubEnv("VITE_API_BASE_URL", "https://api.kostfinder.test");

    expect(getImageUrl("images/kosts/a.webp")).toBe(
      "https://api.kostfinder.test/images/kosts/a.webp",
    );
  });
});
