import type { Wishlist, WishlistItemRequest } from "@/features/wishlist/wishlist.types";
import { apiClient } from "@/lib/api/apiClient";

export const getWishlist = async (): Promise<Wishlist> => {
  const response = await apiClient.get<Wishlist>("/Wishlist/Get");
  return response.data;
};

export const addWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  await apiClient.post("/Wishlist/save", request);
};

export const removeWishlistItem = async (
  request: WishlistItemRequest,
): Promise<void> => {
  await apiClient.post("/Wishlist/remove", request);
};

export const clearWishlist = async (): Promise<void> => {
  await apiClient.post("/Wishlist/clear");
};