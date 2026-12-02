import { apiClient } from "@/lib/api/apiClient";
import type {
  Category,
  ProductCreateRequest,
  ProductDeleteResponse,
  ProductFilters,
  ProductListResponse,
  ProductResponse,
  ProductUpdateRequest,
  ProductUpdateResponse,
} from "../features/products/types/product.types";

export const getCategory = async (): Promise<Category[]> => {
  const response = await apiClient.get<Category[]>("/Product/categories");
  return response.data;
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

  const response = await apiClient.get<ProductListResponse>(
    `/Product/GetAll?${params.toString()}`,
  );

  return response.data;
};

export const getProductById = async (id: string): Promise<ProductResponse> => {
  const response = await apiClient.get<ProductResponse>(
    `/Product/GetById/${encodeURIComponent(id)}`,
  );

  return response.data;
};

export const updateProduct = async (
  id: string,
  updateData: ProductUpdateRequest,
): Promise<ProductUpdateResponse> => {
  const response = await apiClient.patch<ProductUpdateResponse>(
    `/Product/${encodeURIComponent(id)}`,
    updateData,
  );

  return response.data;
};

export const createProduct = async (
  productData: ProductCreateRequest,
): Promise<ProductResponse> => {
  const response = await apiClient.post<ProductResponse>(
    "/Product/",
    productData,
  );
  return response.data;
};
export const deleteProduct = async (
  id: string,
): Promise<ProductDeleteResponse> => {
  const response = await apiClient.delete<ProductDeleteResponse>(
    `/Product/${encodeURIComponent(id)}`,
  );

  return response.data;
};
