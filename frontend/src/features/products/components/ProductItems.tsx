
import { Star } from "lucide-react";
import type { Product } from "../types/product.types";
import { formatCurrency } from "@/utils/formatCurrency";

interface ProductItemProps {
  product: Product;
  quantity?: number;
  showCategory?: boolean;
}

export const ProductItem = ({
  product,
  quantity,
  showCategory = false,
}: ProductItemProps) => {
  const displayPrice =
    product.price === null
      ? null
      : product.price * (quantity ?? 1);

  return (
    <div className="flex gap-4">
      <div className="flex h-20 w-20 shrink-0 items-center justify-center rounded-xl bg-slate-50 p-2">
        <img
          src={product.thumbnail}
          alt={product.title}
          className="h-full w-full object-contain"
          loading="lazy"
        />
      </div>

      <div className="min-w-0 flex-1">
        {showCategory && (
          <p className="text-xs font-medium uppercase tracking-wide text-slate-400">
            {product.category.replaceAll("-", " ")}
          </p>
        )}

        <p className="line-clamp-2 text-sm font-semibold text-slate-800">
          {product.title}
        </p>

        {product.rating !== null && (
          <div className="mt-1 flex items-center gap-1 text-xs text-slate-500">
            <Star size={13} className="fill-amber-400 text-amber-400" />
            {product.rating.toFixed(1)}
          </div>
        )}

        {quantity !== undefined && (
          <p className="mt-2 text-xs text-slate-500">
            Quantity: {quantity}
          </p>
        )}

        <p className="mt-2 text-sm font-bold text-slate-900">
          {formatCurrency(displayPrice)}
        </p>
      </div>
    </div>
  );
};
