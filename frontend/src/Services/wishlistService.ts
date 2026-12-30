import type { Wishlist, WishlistItemRequest } from "@/features/wishlist/wishlist.types";
import { apiClient, getApiData } from "@/lib/api/apiClient";
import type { ApiResponse } from "./api.types";

export const getWishlist = async (): Promise<Wishlist> => {
  const response = await apiClient.get<ApiResponse<Wishlist>>("/Wishlist/Get");
  return getApiData(response.data);
};

export const addWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  await apiClient.post<ApiResponse<boolean>>("/Wishlist/save", request);
};

export const removeWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  await apiClient.post<ApiResponse<boolean>>("/Wishlist/remove", request);
};

export const clearWishlist = async (): Promise<void> => {
  await apiClient.post<ApiResponse<boolean>>("/Wishlist/clear");
};