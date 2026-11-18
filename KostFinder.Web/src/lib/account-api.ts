import { putApiAuthMe, putApiAuthMePassword } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";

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
  const { data } = await putApiAuthMe({ body, throwOnError: true });

  if (!data) {
    throw new Error("Profile update returned no data.");
  }

  return data;
}

export async function changeMyPassword(
  body: ChangePasswordRequest,
): Promise<void> {
  await putApiAuthMePassword({ body, throwOnError: true });
}
