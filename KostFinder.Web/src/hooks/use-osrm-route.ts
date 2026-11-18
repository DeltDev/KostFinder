import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

interface LatLngPoint {
  latitude?: number | null;
  longitude?: number | null;
}

interface OsrmRouteResult {
  coordinates: [number, number][];
  distanceMeters?: number;
  durationSeconds?: number;
  isFallback: boolean;
  isLoading: boolean;
}

const OSRM_API_BASE = "https://router.project-osrm.org";
const OSRM_TIMEOUT_MS = 8000;

export function useOsrmRoute(
  origin?: LatLngPoint | null,
  destination?: LatLngPoint | null,
): OsrmRouteResult {
  const hasValidPoints =
    origin?.latitude != null &&
    origin?.longitude != null &&
    destination?.latitude != null &&
    destination?.longitude != null;

  const straightLineFallback: [number, number][] = useMemo(() => {
    if (!hasValidPoints) return [];
    return [
      [origin!.longitude!, origin!.latitude!],
      [destination!.longitude!, destination!.latitude!],
    ];
  }, [hasValidPoints, origin, destination]);

  const { data, isLoading } = useQuery({
    queryKey: [
      "osrm-route",
      origin?.longitude,
      origin?.latitude,
      destination?.longitude,
      destination?.latitude,
    ],
    queryFn: async ({ signal }) => {
      const url = `${OSRM_API_BASE}/route/v1/driving/${origin!.longitude},${origin!.latitude};${destination!.longitude},${destination!.latitude}?overview=full&geometries=geojson`;

      const controller = new AbortController();
      const timeoutId = setTimeout(() => controller.abort(), OSRM_TIMEOUT_MS);
      signal?.addEventListener("abort", () => controller.abort());

      try {
        const res = await fetch(url, { signal: controller.signal });
        clearTimeout(timeoutId);
        if (!res.ok) throw new Error("OSRM request failed");
        const json = await res.json();
        if (json.code !== "Ok" || !json.routes?.[0]?.geometry?.coordinates) {
          throw new Error("Invalid route response");
        }
        return {
          coordinates: json.routes[0].geometry
            .coordinates as [number, number][],
          distanceMeters: Math.round(json.routes[0].distance),
          durationSeconds: Math.round(json.routes[0].duration),
          isFallback: false,
        };
      } catch {
        return {
          coordinates: straightLineFallback,
          isFallback: true,
        };
      }
    },
    enabled: hasValidPoints,
    staleTime: 15 * 60 * 1000,
    gcTime: 60 * 60 * 1000,
  });

  return {
    coordinates: data?.coordinates ?? straightLineFallback,
    distanceMeters: data?.distanceMeters,
    durationSeconds: data?.durationSeconds,
    isFallback: data?.isFallback ?? true,
    isLoading,
  };
}
