
import { Link } from "react-router";
import { Package } from "lucide-react";
import type { CartItem } from "@/features/cart/context/CartContext";
import { formatCurrency } from "@/utils/formatCurrency";

interface CheckoutItemsProps {
  items: CartItem[];
}

export const CheckoutItems = ({ items }: CheckoutItemsProps) => {
  return (
    <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-7">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-slate-100 text-slate-700">
            <Package size={19} />
          </div>

          <div>
            <h2 className="text-lg font-bold text-slate-900">
              Order Items
            </h2>
            <p className="text-xs text-slate-500">
              {items.length} products in your cart
            </p>
          </div>
        </div>

        <Link
          to="/cart"
          className="text-xs font-semibold text-primary hover:underline"
        >
          Edit Cart
        </Link>
      </div>

      <div className="mt-6 divide-y divide-slate-100">
        {items.map(({ product, quantity }) => (
          <div
            key={product.id}
            className="flex gap-4 py-4 first:pt-0 last:pb-0"
          >
            <div className="flex h-20 w-20 shrink-0 items-center justify-center rounded-xl bg-slate-50 p-2">
              <img
                src={product.thumbnail}
                alt={product.title}
                className="h-full w-full object-contain"
              />
            </div>

            <div className="min-w-0 flex-1">
              <p className="line-clamp-2 text-sm font-semibold text-slate-800">
                {product.title}
              </p>

              <p className="mt-2 text-xs text-slate-500">
                Quantity: {quantity}
              </p>

              <p className="mt-2 text-sm font-bold text-slate-900">
                {formatCurrency(
                  product.price === null
                    ? null
                    : product.price * quantity,
                )}
              </p>
            </div>
          </div>
        ))}
      </div>
    </section>
  );
};
