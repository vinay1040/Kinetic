import { useMutation, useQueryClient } from "@tanstack/react-query";
import { message } from "antd";
import {  updateOrderStatus } from "@/Services/Order";
import { OrderStatus } from "@/features/orders/types/Order.types";

export const useCancelOrder = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => updateOrderStatus(id, OrderStatus.Cancelled),

    onSuccess: async () => {
      message.success("Order cancelled successfully.");

      // Refresh the order list and any cached order details.
      await queryClient.invalidateQueries({
        queryKey: ["orders"],
      });
    },

    onError: () => {
      message.error(
        "Unable to cancel this order. It may no longer be eligible for cancellation.",
      );
    },
  });
};
