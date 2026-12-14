import { removeWishlistItem } from "@/Services/wishlistService";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export const useRemoveWishlist = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (productId: string) => removeWishlistItem({ productId }),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ["wishlist"],
      });
    },
  });
};
