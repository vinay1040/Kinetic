import { Link } from "react-router";
import { Heart, Star } from "lucide-react";
import { formatCurrency } from "@/utils/formatCurrency";
import type { Product } from "../types/product.types";
import { AddToCart } from "./AddToCart";
import { useAddWishlist } from "@/features/wishlist/hooks/useAddWishlist";
import { useRemoveWishlist } from "@/features/wishlist/hooks/useRemoveWishlist";
import { useWishlist } from "@/features/wishlist/hooks/useWishlist";

type ProductCardProps = {
  product: Product;
};

const ProductCard = ({ product }: ProductCardProps) => {
  const { data: wishlist } = useWishlist();
  const addWishlist = useAddWishlist();
  const removeWishlist = useRemoveWishlist();

  const saved = wishlist?.productIds.includes(product.id) ?? false;

  const handleWishlist = () => {
    if (saved) {
      removeWishlist.mutate(product.id);
    } else {
      addWishlist.mutate({ productId: product.id });
    }
  };
  const hasDiscount =
    product.price !== null &&
    product.originalPrice !== null &&
    product.originalPrice > product.price;

  const discountPercentage = hasDiscount
    ? Math.round(
        ((product.originalPrice! - product.price!) / product.originalPrice!) *
          100,
      )
    : 0;

  return (
    <article className="group flex h-full flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white transition-all duration-300 hover:-translate-y-1 hover:border-slate-300 hover:shadow-xl">
      {/* Product Image */}
      <div className="relative overflow-hidden bg-slate-50">
        <Link
          to={`/product/${product.id}`}
          aria-label={`View ${product.title}`}
          className="block"
        >
          <div className="flex aspect-[4/3] items-center justify-center p-3 sm:aspect-square">
            <img
              src={product.thumbnail}
              alt={product.title}
              loading="lazy"
              className="h-full w-full object-contain transition-transform duration-500 group-hover:scale-105"
            />
          </div>
        </Link>

        {/* Discount Badge */}
        {discountPercentage > 0 && (
          <span className="absolute left-3 top-3 rounded-md bg-red-500 px-2.5 py-1 text-xs font-semibold text-white">
            {discountPercentage}% OFF
          </span>
        )}

        {/* Wishlist Button */}
        <button
          type="button"
          aria-label={saved ? "Remove from wishlist" : "Add to wishlist"}
          aria-pressed={saved}
          onClick={handleWishlist}
          className="absolute right-3 top-3 flex h-10 w-10 items-center justify-center rounded-full border border-slate-200 bg-white text-slate-600 shadow-sm transition hover:scale-105 hover:text-red-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-900"
        >
          <Heart
            size={19}
            className={
              saved ? "fill-red-500 text-red-500" : "transition-colors"
            }
          />
        </button>

        {/* Quick View Indicator */}
      </div>

      {/* Product Information */}
      <div className="flex flex-1 flex-col p-2">
        {/* Category */}
        <p className="line-clamp-1 text-xs font-medium uppercase tracking-wider text-slate-400">
          {product.category.replaceAll("-", " ")}
        </p>

        {/* Product Title */}
        <Link
          to={`/product/${product.id}`}
          className="line-clamp-2 text-sm font-semibold leading-6 text-slate-800 transition-colors hover:text-primary sm:text-base"
        >
          {product.title}
        </Link>

        {/* Rating */}
        <div className="mt-1 flex items-center gap-1">
          {product.rating !== null ? (
            <>
              <Star size={15} className="fill-amber-400 text-amber-400" />
              <span className="text-sm font-semibold text-slate-700">
                {product.rating.toFixed(1)}
              </span>

              {product.numberOfRatings !== null && (
                <span className="text-xs text-slate-400">
                  ({product.numberOfRatings.toLocaleString("en-IN")})
                </span>
              )}
            </>
          ) : (
            <span className="text-xs text-slate-400">No ratings yet</span>
          )}
        </div>

        {/* Price and Add to Cart */}
        <div className="mt-auto flex flex-col gap-2 pt-2">
          <div className="flex flex-wrap items-center gap-2">
            <span className="text-lg font-bold text-slate-900">
              {formatCurrency(product.price)}
            </span>

            {hasDiscount && (
              <span className="text-sm text-slate-400 line-through">
                {formatCurrency(product.originalPrice)}
              </span>
            )}
          </div>

          <AddToCart product={product} variant="card" />
        </div>
      </div>
    </article>
  );
};

export default ProductCard;
