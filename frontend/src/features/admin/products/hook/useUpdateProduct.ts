import { useMutation, useQueryClient } from "@tanstack/react-query";
import { message } from "antd";
import type {
  Product,
  ProductSaveRequest,
  ProductResponse,
} from "../../../products/types/product.types";
import { updateProduct } from "../../../../Services/productApi";
import { productKeys } from "../../../products/product.keys";

type UpdateProductVariables = {
  id: string;
  updateData: ProductSaveRequest;
};

type RollbackContext = {
  previousProduct: Product | undefined;
};

export const useUpdateProduct = () => {
  const queryClient = useQueryClient();

  return useMutation<
    ProductResponse,
    Error,
    UpdateProductVariables,
    RollbackContext
  >({
    mutationFn: ({ id, updateData }) => updateProduct(id, updateData),

    onMutate: async ({ id, updateData }) => {
      const queryKey = productKeys.detail(id);

      await queryClient.cancelQueries({ queryKey });

      const previousProduct = queryClient.getQueryData<Product>(queryKey);

      queryClient.setQueryData<Product>(queryKey, (oldProduct) =>
        oldProduct ? { ...oldProduct, ...updateData } : oldProduct,
      );

      return { previousProduct };
    },

    onError: (_error, variables, context) => {
      const queryKey = productKeys.detail(variables.id);
      if (context?.previousProduct !== undefined) {
        queryClient.setQueryData(queryKey, context.previousProduct);
      }

      message.error("Failed to update product");
    },

    onSuccess: () => {
      message.success("Product updated successfully");
    },

    onSettled: async (_data, _error, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: productKeys.detail(variables.id),
        }),

        queryClient.invalidateQueries({
          queryKey: productKeys.all,
        }),
      ]);
    },
  });
};
