import { apiClient, ensureApiSuccess, refreshAccessToken } from "@/lib/api/apiClient";
import type { ApiResponse } from "./api.types";

import type {
  ChangePasswordRequest,
  LoginResponse,
  UpdateProfileRequest,
  UserProfileResponse,
} from "../features/auth/types/auth.types";

const getApiData = <T>(response: ApiResponse<T>): T => {
  if (!response.success || response.data === null) {
    throw new Error(response.message);
  }

  return response.data;
};

export const registerUser = async (
  name: string,
  phone: string,
  password: string,
): Promise<void> => {
  const response = await apiClient.post<ApiResponse<unknown>>(
    "/auth/register",
    {
      name: name.trim(),
      phone: phone.trim(),
      password,
    },
  );

  ensureApiSuccess(response.data);
};

export const loginUser = async (
  phone: string,
  password: string,
): Promise<LoginResponse> => {
  const response = await apiClient.post<ApiResponse<LoginResponse>>(
    "/auth/login",
    {
      phone: phone.trim(),
      password,
    },
  );

  return getApiData(response.data);
};

export const refreshSession = async (): Promise<LoginResponse> => {
  return refreshAccessToken();
};

export const logoutUser = async (): Promise<void> => {
  const response = await apiClient.post<ApiResponse<unknown>>("/auth/logout");
  return ensureApiSuccess(response.data);
};

export const updateUserProfile = async (
  profile: UpdateProfileRequest,
): Promise<void> => {
  const response = await apiClient.post<ApiResponse<unknown>>(
    "/auth/updateProfile",
    profile,
  );

  return ensureApiSuccess(response.data);
};

export const getCurrentUser = async (): Promise<UserProfileResponse> => {
  const response =
    await apiClient.get<ApiResponse<UserProfileResponse>>("/auth/me");

  return getApiData(response.data);
};

export const changePassword = async (
  data: ChangePasswordRequest,
): Promise<void> => {
  const response = await apiClient.post<ApiResponse<unknown>>(
    "/auth/change-password",
    data,
  );

  return ensureApiSuccess(response.data);
};