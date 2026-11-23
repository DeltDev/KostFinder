import { redirect, type ParsedLocation } from "@tanstack/react-router";
import { z } from "zod";

/** Search params accepted by `/auth/login`. */
export const loginSearchSchema = z.object({
  redirect: z.string().optional().catch(undefined),
});

export type LoginSearch = z.infer<typeof loginSearchSchema>;

/**
 * Resolve an untrusted `redirect` query value into a safe internal path.
 * Blocks absolute URLs, protocol-relative paths, backslashes, control
 * characters, and the login page itself (which would cause a loop).
 */
export function getSafeRedirect(value: unknown): string | null {
  if (typeof value !== "string" || !value.startsWith("/")) return null;
  if (value.startsWith("//") || value.includes("\\") || /[\r\n\0]/.test(value))
    return null;

  const pathname = value.split(/[?#]/, 1)[0];
  if (pathname === "/auth/login") return null;

  return value;
}

/** Current relative URL, used as the post-login return target. */
export function getLoginRedirectTarget(location: ParsedLocation): string {
  return `${location.pathname}${location.searchStr}`;
}

/**
 * Send guests to the login page, remembering the current relative URL so the
 * login form can bring them back after a successful sign in.
 */
export function redirectToLogin(location: ParsedLocation): never {
  throw redirect({
    to: "/auth/login",
    search: { redirect: getLoginRedirectTarget(location) },
  });
}
