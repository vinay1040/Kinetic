import { apiClient } from "@/lib/api/apiClient";
import type {
  Address,
  AddressRequest,
} from "../features/addresses/types/address.types";

export const getAddresses = async (): Promise<Address[]> => {
  const response = await apiClient.get<Address[]>("/Address/GetAddress");
  return response.data;
};

export const addAdress = async (
  request: AddressRequest,
): Promise<Address> => {
  const response = await apiClient.post<Address>("/Address/save", request);
  return response.data;
};

export const updateAddress = async (
  addressId: string,
  request: AddressRequest,
): Promise<Address> => {
  const response = await apiClient.post<Address>("/Address/save", {
    ...request,
    id: addressId,
  });

  return response.data;
};

export const deleteAddress = async (addressId: string): Promise<void> => {
  await apiClient.post("/Address/Delete", null, {
    params: { addressId },
  });
};