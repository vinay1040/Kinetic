import { Heart } from "lucide-react";

import type { Product } from "@/features/products/types/product.types";
import { useAddWishlist } from "../hooks/useAddWishlist";
import { useRemoveWishlist } from "../hooks/useRemoveWishlist";
import { useWishlist } from "../hooks/useWishlist";

type AddToWishlistProps = {
  product: Product;
};

const AddToWishlist = ({ product }: AddToWishlistProps) => {
  // const { addToWishlist, removeFromWishlist, isInWishlist } = useWishlist();
  const { data:wishlist } = useWishlist();
  const addWishlist = useAddWishlist();
  const removeWishlist = useRemoveWishlist();

  const isWishlisted = wishlist?.productIds.includes(product.id) ?? false;

  const handleWishlist = (e: React.MouseEvent<HTMLButtonElement>) => {
    e.preventDefault();
    e.stopPropagation();

    if (isWishlisted) {
      removeWishlist.mutate(product.id);
    } else {
      addWishlist.mutate({ productId: product.id });
    }
  };

  return (
    <button
      onClick={handleWishlist}
      aria-label={isWishlisted ? "Remove from wishlist" : "Add to wishlist"}
      className="rounded-full bg-white p-2 shadow"
    >
      <Heart
        size={20}
        className={isWishlisted ? "fill-red-500 text-red-500" : "text-gray-700"}
      />
    </button>
  );
};

export default AddToWishlist;
