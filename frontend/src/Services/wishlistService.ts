import type {
  Wishlist,
  WishlistItemRequest,
} from "@/features/wishlist/wishlist.types";
import { apiClient, ensureApiSuccess, getApiData } from "@/lib/api/apiClient";
import type { ApiResponse } from "./api.types";

export const getWishlist = async (): Promise<Wishlist> => {
  const response = await apiClient.get<ApiResponse<Wishlist>>("/Wishlist/Get");
  return getApiData(response.data);
};
export const addWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  const response = await apiClient.post<ApiResponse<boolean>>(
    "/Wishlist/save",
    request,
  );

  ensureApiSuccess(response.data);
};

export const removeWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  const response = await apiClient.post<ApiResponse<boolean>>(
    "/Wishlist/remove",
    request,
  );

  ensureApiSuccess(response.data);
};

export const clearWishlist = async (): Promise<void> => {
  const response =
    await apiClient.post<ApiResponse<boolean>>("/Wishlist/clear");

  ensureApiSuccess(response.data);
};
