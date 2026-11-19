export interface ExtractedCoordinates {
  lat: number;
  lng: number;
}

/**
 * Extracts latitude and longitude from common Google Maps URL formats.
 *
 * Place links contain both a viewport center (`@lat,lng,zoom`) and the actual
 * place marker (`!3d...!4d...`). The marker is checked first because the
 * viewport center can be far from the place when the map is zoomed out.
 */
export function extractCoordsFromGmapsUrl(
  url: string,
): ExtractedCoordinates | null {
  if (!url) return null;

  const patterns = [
    /!3d(-?\d+\.\d+)!4d(-?\d+\.\d+)/,
    /@(-?\d+\.\d+),(-?\d+\.\d+)/,
    /[?&](?:q|ll)=(-?\d+\.\d+),(-?\d+\.\d+)/,
  ];

  for (const pattern of patterns) {
    const match = url.match(pattern);
    if (!match) continue;

    const lat = parseFloat(match[1]);
    const lng = parseFloat(match[2]);
    if (
      Number.isFinite(lat) &&
      Number.isFinite(lng) &&
      lat >= -90 &&
      lat <= 90 &&
      lng >= -180 &&
      lng <= 180
    ) {
      return { lat, lng };
    }
  }

  return null;
}
