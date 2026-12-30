import { apiClient, getApiData } from "@/lib/api/apiClient";
import type { ApiResponse } from "./api.types";
export interface CartItem {
  productId: string;
  quantity: number;
}
export interface Cart {
  id?: string;
  userId?: string;
  items: CartItem[];
  createdAt?: string;
  updatedAt?: string;
}
export interface CartItemRequest {
  productId: string;
  quantity: number;
}
export interface UpdateCartQuantityRequest {
  quantity: number;
}
export const getCart = async (): Promise<Cart> => {
  const response = await apiClient.get<ApiResponse<Cart>>("/cart/GetCart");
  return getApiData(response.data);
};

export const addCartItem = async (request: CartItemRequest): Promise<Cart> => {
  const response = await apiClient.post<ApiResponse<Cart>>("/cart/save", request);
  return getApiData(response.data);
};

export const updateCartItem = async (
  productId: string,
  request: UpdateCartQuantityRequest,
): Promise<Cart> => {
  const response = await apiClient.post<ApiResponse<Cart>>(
    `/cart/items/update/${encodeURIComponent(productId)}`,
    request,
  );
  return getApiData(response.data);
};

export const removeCartItem = async (productId: string): Promise<Cart> => {
  const response = await apiClient.post<ApiResponse<Cart>>(
    `/cart/items/remove/${encodeURIComponent(productId)}`,
  );
  return getApiData(response.data);
};

export const clearCart = async (): Promise<boolean> => {
  const response = await apiClient.post<ApiResponse<boolean>>("/cart/clear");
  return getApiData(response.data);
};
