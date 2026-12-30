export type UpdateProfileRequest = {
  name: string;
  phone: string;
};

export type ChangePasswordRequest = {
  currentPassword: string;
  newPassword: string;
};

export type ApiUserRole = "Customer" | "Admin" | 0 | 1;

export type UserProfileResponse = {
  id: string;
  name: string;
  phone: string;
  role: ApiUserRole;
};

export type LoginResponse = {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  refreshTokenExpiresAt: string;
  user: UserProfileResponse;
};