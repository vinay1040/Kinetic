import { useMutation, useQueryClient } from "@tanstack/react-query";
import { message } from "antd";

import { adminKeys } from "@/features/admin/admin.keys";
import axios from "axios";
import { updateOrderStatus } from "@/Services/Order";
import { OrderStatus } from "@/features/orders/types/Order.types";

export const useConfirmOrder = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => updateOrderStatus(id, OrderStatus.Confirmed),

    onSuccess: async (data) => {
      message.success(data.message);

      await queryClient.invalidateQueries({
        queryKey: adminKeys.orders(),
      });
    },

    onError: (error: unknown) => {
      if (axios.isAxiosError<{ message?: string }>(error)) {
        const serverMessage = error.response?.data?.message;

        message.error(
          serverMessage || "Unable to confirm order. Please try again.",
        );

        return;
      }

      message.error("An unexpected error occurred.");
    },
  });
};
