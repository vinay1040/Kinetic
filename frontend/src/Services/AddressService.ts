import { apiClient, getApiData } from "@/lib/api/apiClient";
import type {
  Address,
  AddressRequest,
} from "../features/addresses/types/address.types";
import type { ApiResponse } from "./api.types";

export const getAddresses = async (): Promise<Address[]> => {
  const response = await apiClient.get<ApiResponse<Address[]>>(
    "/Address/GetAddress",
  );
  return getApiData(response.data);
};

export const addAdress = async (request: AddressRequest): Promise<Address> => {
  const response = await apiClient.post<ApiResponse<Address>>(
    "/Address/save",
    request,
  );
  return getApiData(response.data);
};

export const updateAddress = async (
  addressId: string,
  request: AddressRequest,
): Promise<Address> => {
  const response = await apiClient.post<ApiResponse<Address>>("/Address/save", {
    ...request,
    id: addressId,
  });

  return getApiData(response.data);
};

export const deleteAddress = async (addressId: string): Promise<boolean> => {
  const response = await apiClient.post<ApiResponse<boolean>>("/Address/Delete", null, {
    params: { addressId },
  });
  return getApiData(response.data);
};