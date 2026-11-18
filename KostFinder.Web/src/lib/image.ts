import { client } from "@/api/client.gen";

/**
 * Returns full URL for an image path returned by the backend.
 *
 * If the path is already an absolute URL (e.g. Unsplash / external) or a data URI,
 * it is returned as-is.
 * Otherwise, it prepends the API base URL (from client config or VITE_API_BASE_URL).
 */
export function getImageUrl(path?: string | null): string {
  if (!path) return "";

  if (
    path.startsWith("http://") ||
    path.startsWith("https://") ||
    path.startsWith("data:") ||
    path.startsWith("blob:")
  ) {
    return path;
  }

  // Frontend public static assets
  if (path === "/images/placeholder.webp" || path === "/auth-bg.jpg") {
    return path;
  }

  const configuredBaseUrl =
    client.getConfig().baseUrl ||
    (import.meta.env.VITE_API_BASE_URL as string | undefined) ||
    "";

  if (!configuredBaseUrl) {
    return path.startsWith("/") ? path : `/${path}`;
  }

  const normalizedBase = configuredBaseUrl.replace(/\/+$/, "");
  const normalizedPath = path.startsWith("/") ? path : `/${path}`;

  return `${normalizedBase}${normalizedPath}`;
}
