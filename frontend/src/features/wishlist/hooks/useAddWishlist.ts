import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { WishlistItemRequest } from "../wishlist.types";
import { addWishlistItem } from "@/Services/wishlistService";

export const useAddWishlist = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (request: WishlistItemRequest) => addWishlistItem(request),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ["wishlist"],
      });
    },
  });
};