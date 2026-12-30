import { apiClient, getApiData } from "@/lib/api/apiClient";
import type {
  CreateOrderRequest,
  CreateOrderResponse,
  Order,
  UpdateOrderStatusResponse,
} from "../features/orders/types/Order.types";
import type { ApiResponse } from "./api.types";

export const createOrder = async (
  request: CreateOrderRequest,
): Promise<CreateOrderResponse> => {
  const response = await apiClient.post<ApiResponse<CreateOrderResponse>>("/Order/save", request);

  return getApiData(response.data);
};

export const getOrderData = async (): Promise<Order[]> => {
  const response = await apiClient.get<ApiResponse<Order[]>>("/Order/GetAll");
  return getApiData(response.data);
};

export const getOrderById = async (id: string): Promise<Order> => {
  const response = await apiClient.get<ApiResponse<Order>>(`Order/GetById/${encodeURIComponent(id)}`);
  return getApiData(response.data);
};

export const updateOrderStatus = async (
  id: string,
  status: number,
): Promise<UpdateOrderStatusResponse> => {
  const response = await apiClient.post<ApiResponse<UpdateOrderStatusResponse>>(
    `/Order/status/${encodeURIComponent(id)}`,
    { status },
  );

  return getApiData(response.data);
};