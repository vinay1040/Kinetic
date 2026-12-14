import { clearWishlist } from "@/Services/wishlistService";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export const useClearWishlist = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: clearWishlist,

    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ["wishlist"],
      });
    },
  });
};