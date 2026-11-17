import { renderHookWithProviders } from "@/test/test-utils";
import { waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { useOsrmRoute } from "./use-osrm-route";

const origin = { latitude: -6.2, longitude: 106.8 };
const destination = { latitude: -6.1, longitude: 106.9 };
const straightLine: [number, number][] = [
  [106.8, -6.2],
  [106.9, -6.1],
];

const routeBody = {
  code: "Ok",
  routes: [
    {
      geometry: {
        coordinates: [
          [106.8, -6.2],
          [106.85, -6.15],
          [106.9, -6.1],
        ],
      },
      distance: 5400.6,
      duration: 899.4,
    },
  ],
};

type FakeResponse = { ok: boolean; json: () => Promise<unknown> };

function stubFetch(
  impl: (url: string) => FakeResponse | Promise<FakeResponse>,
) {
  const fetchMock = vi.fn(async (url: string) => impl(url));
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function ok(body: unknown): FakeResponse {
  return { ok: true, json: async () => body };
}

function failed(): FakeResponse {
  return { ok: false, json: async () => ({}) };
}

describe("useOsrmRoute", () => {
  it("maps a successful OSRM response", async () => {
    const fetchMock = stubFetch(() => ok(routeBody));

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute(origin, destination),
    );

    await waitFor(() => expect(result.current.isFallback).toBe(false));

    expect(fetchMock).toHaveBeenCalledTimes(1);
    const [url, init] = fetchMock.mock.calls[0] as unknown as [
      string,
      { signal?: AbortSignal },
    ];
    expect(url).toBe(
      "https://router.project-osrm.org/route/v1/driving/106.8,-6.2;106.9,-6.1?overview=full&geometries=geojson",
    );
    expect(init.signal).toBeInstanceOf(AbortSignal);

    expect(result.current.coordinates).toEqual(
      routeBody.routes[0].geometry.coordinates,
    );
    expect(result.current.distanceMeters).toBe(5401);
    expect(result.current.durationSeconds).toBe(899);
    expect(result.current.isLoading).toBe(false);
  });

  it("falls back to a straight line on a non-OK response", async () => {
    const fetchMock = stubFetch(failed);

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute(origin, destination),
    );

    await waitFor(() => expect(fetchMock).toHaveBeenCalled());
    await waitFor(() => expect(result.current.isLoading).toBe(false));

    expect(result.current.coordinates).toEqual(straightLine);
    expect(result.current.isFallback).toBe(true);
    expect(result.current.distanceMeters).toBeUndefined();
    expect(result.current.durationSeconds).toBeUndefined();
  });

  it("falls back when OSRM reports an invalid route payload", async () => {
    const fetchMock = stubFetch(() =>
      ok({ code: "NoRoute", routes: [{ geometry: null }] }),
    );

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute(origin, destination),
    );

    await waitFor(() => expect(fetchMock).toHaveBeenCalled());
    await waitFor(() => expect(result.current.isLoading).toBe(false));

    expect(result.current.coordinates).toEqual(straightLine);
    expect(result.current.isFallback).toBe(true);
  });

  it("falls back when the network request throws", async () => {
    const fetchMock = vi.fn(async () => {
      throw new Error("network down");
    });
    vi.stubGlobal("fetch", fetchMock);

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute(origin, destination),
    );

    await waitFor(() => expect(fetchMock).toHaveBeenCalled());
    await waitFor(() => expect(result.current.isLoading).toBe(false));

    expect(result.current.coordinates).toEqual(straightLine);
    expect(result.current.isFallback).toBe(true);
  });

  it("does not request a route without complete coordinates", () => {
    const fetchMock = stubFetch(() => ok(routeBody));

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute(null, destination),
    );

    expect(fetchMock).not.toHaveBeenCalled();
    expect(result.current.coordinates).toEqual([]);
    expect(result.current.isFallback).toBe(true);
    expect(result.current.isLoading).toBe(false);
  });

  it("requires both latitude and longitude on each point", () => {
    const fetchMock = stubFetch(() => ok(routeBody));

    const { result } = renderHookWithProviders(() =>
      useOsrmRoute({ latitude: -6.2 }, destination),
    );

    expect(fetchMock).not.toHaveBeenCalled();
    expect(result.current.coordinates).toEqual([]);
  });
});
