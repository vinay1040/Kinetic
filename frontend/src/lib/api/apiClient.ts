import axios from "axios";
import type { LoginResponse } from "@/features/auth/types/auth.types";
import type { ApiResponse } from "@/Services/api.types";
import { message } from "antd";

declare module "axios" {
  export interface InternalAxiosRequestConfig {
    _retry?: boolean;
  }
}

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
if (!API_BASE_URL) {
  throw new Error("VITE_API_BASE_URL is not configured.");
}

export const AUTH_SESSION_EXPIRED_EVENT = "kinetic:auth-session-expired";

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: { "Content-Type": "application/json" },
  withCredentials: true,
});

let refreshPromise: Promise<LoginResponse> | null = null;

export const refreshAccessToken = () => {
  if (!refreshPromise) {
    refreshPromise = axios
      .post<ApiResponse<LoginResponse>>(`${API_BASE_URL}/auth/refresh`, null, {
        withCredentials: true,
      })
      .then((res) => getApiData(res.data))
      .finally(() => {
        refreshPromise = null;
      });
  }
  return refreshPromise;
};

const AUTH_URLS = [
  "/auth/login",
  "/auth/register",
  "/auth/refresh",
  "/auth/logout",
];
const isAuthRequest = (url = "") => AUTH_URLS.some((u) => url.includes(u));

apiClient.interceptors.response.use(
  (response) => {
    const data = response.data as ApiResponse<unknown> | undefined;

    if (data?.success === false) {
      const error = new Error(data.message);
      showApiError(error);
      return Promise.reject(error);
    }

    return response;
  },
  async (error) => {
    const request = error.config;
    const shouldRetry =
      error.response?.status === 401 &&
      request &&
      !request._retry &&
      !isAuthRequest(request.url);
    if (shouldRetry) {
      request._retry = true;
      try {
        await refreshAccessToken();
        return apiClient(request);
      } catch (refreshError) {
        const status = axios.isAxiosError(refreshError)
          ? refreshError.response?.status
          : undefined;
        if (status === 401 || status === 403) {
          window.dispatchEvent(new Event(AUTH_SESSION_EXPIRED_EVENT));
        } else {
          showApiError(refreshError);
        }
        return Promise.reject(refreshError);
      }
    }

    showApiError(error);
    return Promise.reject(error);
  },
);
export const ensureApiSuccess = (response: ApiResponse<unknown>): void => {
  if (!response.success) {
    throw new Error(response.message);
  }
};

export const getApiData = <T>(response: ApiResponse<T>): T => {
  if (!response.success || response.data === null) {
    throw new Error(response.message);
  }

  return response.data;
};

const showApiError = (error: unknown) => {
  const errorMessage = axios.isAxiosError(error)
    ? error.response?.data?.message
    : error instanceof Error
      ? error.message
      : undefined;

  message.error(
    typeof errorMessage === "string" && errorMessage.trim()
      ? errorMessage
      : "Something went wrong. Please try again.",
  );
};
