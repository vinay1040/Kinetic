import { apiClient, getApiData } from "@/lib/api/apiClient";
import type {
  Category,
  ProductCreateRequest,
  ProductFilters,
  ProductListResponse,
  ProductResponse,
  ProductSaveRequest,
} from "../features/products/types/product.types";
import type { ApiResponse } from "./api.types";


export const getCategory = async (): Promise<Category[]> => {
  const response = await apiClient.get<ApiResponse<Category[]>>(
    "/Product/categories",
  );
  return getApiData(response.data);
};

export const getData = async (
  page: number,
  pageSize: number,
  filters: ProductFilters = {},
): Promise<ProductListResponse> => {
  const params = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
  });

  if (filters.search?.trim()) {
    params.set("search", filters.search.trim());
  }

  (filters.categories ?? []).forEach((category) => {
    params.append("categories", category);
  });
  (filters.mainCategories ?? []).forEach((category) => {
    params.append("mainCategories", category);
  });
  if (filters.minPrice !== undefined) {
    params.set("minPrice", String(filters.minPrice));
  }

  if (filters.maxPrice !== undefined) {
    params.set("maxPrice", String(filters.maxPrice));
  }

  if (filters.minRating !== undefined && filters.minRating > 0) {
    params.set("minRating", String(filters.minRating));
  }

  if (filters.sortBy) {
    params.set("sortBy", filters.sortBy);
  }

  if (filters.sortOrder) {
    params.set("sortOrder", filters.sortOrder);
  }

  const response = await apiClient.get<ApiResponse<ProductListResponse>>(
    `/Product/GetAll?${params.toString()}`,
  );

  return getApiData(response.data);
};

export const getProductById = async (id: string): Promise<ProductResponse> => {
  const response = await apiClient.get<ApiResponse<ProductResponse>>(
    `/Product/GetById/${encodeURIComponent(id)}`,
  );

  return getApiData(response.data);
};
export const updateProduct = async (
  id: string,
  updateData: ProductSaveRequest,
): Promise<ProductResponse> => {
  const response = await apiClient.post<ApiResponse<ProductResponse>>(
    "/Product/save",
    {
      ...updateData,
      id,
    },
  );

  return getApiData(response.data);
};

export const createProduct = async (
  productData: ProductCreateRequest,
): Promise<ProductResponse> => {
  const response = await apiClient.post<ApiResponse<ProductResponse>>(
    "/Product/save",
    productData,
  );

  return getApiData(response.data);
};

export const deleteProduct = async (
  id: string,
): Promise<boolean> => {
  const response = await apiClient.post<ApiResponse<boolean>>(
    `/Product/delete/${encodeURIComponent(id)}`,
  );

  return getApiData(response.data);
};
