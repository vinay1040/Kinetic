import { Link } from "react-router";
import { Trash2 } from "lucide-react";
import { useQueries } from "@tanstack/react-query";

import ProductCard from "@/features/products/components/ProductCard";
import { getProductById } from "@/Services/productApi";
import { useClearWishlist } from "@/features/wishlist/hooks/useClearWishlist";
import { useWishlist } from "@/features/wishlist/hooks/useWishlist";
import { Back } from "@/components/shared/Back";

const Wishlist = () => {
  const { data: wishlist, isLoading } = useWishlist();
  const clearWishlist = useClearWishlist();

  const productIds = wishlist ?? [];

  const productQueries = useQueries({
    queries: productIds.map((id) => ({
      queryKey: ["product", id],
      queryFn: () => getProductById(id),
    })),
  });

  const products = productQueries.flatMap((query) =>
    query.data ? [query.data] : [],
  );
  if (isLoading) {
    return <main className="p-10 text-center">Loading wishlist...</main>;
  }

  if (productIds.length === 0) {
    return (
      <main className="mx-auto max-w-7xl px-4 py-4">
        <Back className="lg:hidden" />
        <div className="mb-8">
          <h1 className="text-3xl font-bold">Wishlist</h1>
          <p className="mt-2 text-gray-500">Products you saved for later.</p>
        </div>

        <div className="flex min-h-[400px] flex-col items-center justify-center rounded-xl border p-8 text-center">
          <div className="mb-4 text-5xl">♡</div>
          <h2 className="text-2xl font-semibold">Your wishlist is empty</h2>
          <p className="mt-2 text-gray-500">
            Save products you love and find them here later.
          </p>

          <Link
            to="/store"
            className="mt-6 rounded-lg bg-black px-6 py-3 text-sm font-medium text-white"
          >
            Browse Products
          </Link>
        </div>
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-7xl px-4 py-4">
      <div>
        <Back className="lg:hidden" />
      </div>
      <div className="mb-2 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Wishlist</h1>
          <p className="mt-2 text-gray-500">
            {productIds.length} {productIds.length === 1 ? "item" : "items"}{" "}
            saved
          </p>
        </div>

        <button
          onClick={() => clearWishlist.mutate()}
          disabled={clearWishlist.isPending}
          className="flex items-center gap-2 text-sm text-red-500 disabled:opacity-50"
        >
          <Trash2 size={17} />
          Clear Wishlist
        </button>
      </div>

      <div className="grid gap-3 grid-cols-2 sm:grid-cols-2 lg:grid-cols-4 xl:grid-cols-4">
        {products.map((product) => (
          <ProductCard key={product.id} product={product} />
        ))}
      </div>
    </main>
  );
};

export default Wishlist;
