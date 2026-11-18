import { client } from "@/api/client.gen";
import type { AuthUserDto, ErrorResponse } from "@/api/types.gen";

/**
 * Self-service auth endpoints are not part of the generated SDK yet, so they are
 * called through the shared client until the backend contract is published and
 * `npm run generate-api` can regenerate the types.
 */
const AUTH_ME_URL = "/api/Auth/me";
const AUTH_ME_PASSWORD_URL = "/api/Auth/me/password";

type AuthErrorResponses = {
  400: ErrorResponse;
  401: ErrorResponse;
  403: ErrorResponse;
};

export interface UpdateProfileRequest {
  fullName: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export async function updateMyProfile(
  body: UpdateProfileRequest,
): Promise<AuthUserDto> {
  const { data } = await client.put<
    { 200: AuthUserDto },
    AuthErrorResponses,
    true
  >({
    url: AUTH_ME_URL,
    body,
    headers: { "Content-Type": "application/json" },
    throwOnError: true,
  });

  return data;
}

export async function changeMyPassword(
  body: ChangePasswordRequest,
): Promise<void> {
  await client.put<{ 200: unknown }, AuthErrorResponses, true>({
    url: AUTH_ME_PASSWORD_URL,
    body,
    headers: { "Content-Type": "application/json" },
    throwOnError: true,
  });
}
