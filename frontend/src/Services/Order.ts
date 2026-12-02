import { apiClient } from "@/lib/api/apiClient";
import type {
  CreateOrderRequest,
  CreateOrderResponse,
  Order,
  UpdateOrderStatusResponse,
} from "../features/orders/types/Order.types";

export const createOrder = async (
  request: CreateOrderRequest,
): Promise<CreateOrderResponse> => {
  const response = await apiClient.post<CreateOrderResponse>("/Order", request);

  return response.data;
};

export const getOrderData = async (): Promise<Order[]> => {
  const response = await apiClient.get<Order[]>("/Order");
  return response.data;
};

export const getOrderById = async (id: string): Promise<Order> => {
  const response = await apiClient.get(`Order/${encodeURIComponent(id)}`);
  return response.data;
};

export const updateOrderStatus = async (
  id: string,
  status: number,
): Promise<UpdateOrderStatusResponse> => {
  const response = await apiClient.post<UpdateOrderStatusResponse>(
    `/Order/${encodeURIComponent(id)}/status`,
    { status },
  );

  return response.data;
};
