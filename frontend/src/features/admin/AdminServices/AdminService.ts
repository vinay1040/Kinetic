import type { Order } from "@/features/orders/types/Order.types";
import { apiClient, getApiData } from "@/lib/api/apiClient";
import type { ApiResponse } from "@/Services/api.types";

export interface AdminDashboard {
  totalRevenue: number;
  totalOrders: number;
  totalCustomers: number;
  averageOrderValue: number;
}

export interface MonthlyRevenue {
  year: number;
  month: number;
  revenue: number;
}
export interface CategoryRevenue {
  category: string;
  revenue: number;
  percentage: number;
}
export interface AdminOrderDetailData {
  order: Order;
  customerName: string;
  customerEmail: string;
}
export const getAllOrder = async (): Promise<Order[]> => {
  const response = await apiClient.get<ApiResponse<Order[]>>("/Order/admin");
  return getApiData(response.data);
};

export const getAdminDashboard = async () => {
  const response = await apiClient.get<ApiResponse<AdminDashboard>>(
    "/Order/admin/dashboard",
  );
  return getApiData(response.data);
};

export const getMonthlyRevenue = async (): Promise<MonthlyRevenue[]> => {
  const response = await apiClient.get<ApiResponse<MonthlyRevenue[]>>(
    "/Order/admin/revenue/monthly",
  );

  return getApiData(response.data);
};

export const getCategoriesRevenue = async () => {
  const response = await apiClient.get<ApiResponse<CategoryRevenue[]>>(
    "/Order/admin/revenue/categories",
  );
  return getApiData(response.data);
};

export const getAdminOrderDetail = async (id: string) => {
  const response = await apiClient.get<ApiResponse<AdminOrderDetailData>>(
    `Order/admin/${encodeURIComponent(id)}`,
  );
  return getApiData(response.data);
};
