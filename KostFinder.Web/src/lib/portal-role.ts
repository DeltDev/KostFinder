export type PortalRole = "admin" | "hr" | "owner";

/**
 * Resolves the portal workspace role from the account roles.
 * Admin wins over HR, and HR wins over Kost Owner, so a multi-role
 * account always lands in the highest-privilege dashboard.
 */
export function getPortalRole(
  roles: readonly string[] | null | undefined,
): PortalRole | null {
  const normalized = roles?.map((role) => role.toLowerCase()) ?? [];

  if (normalized.includes("admin")) {
    return "admin";
  }

  if (normalized.includes("humanresources") || normalized.includes("hr")) {
    return "hr";
  }

  if (normalized.includes("kostowner")) {
    return "owner";
  }

  return null;
}
