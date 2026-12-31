import ProductCard from "@/features/products/components/ProductCard";
import { useProducts } from "@/hooks/products/useProducts";

export const TrendingSection = () => {
  const { data, isLoading, isError } = useProducts(1, 10, {
    minRating: 4,
    sortBy: "rating",
    sortOrder: "desc",
  });

  if (isLoading || isError || !data?.products.length) {
    return null;
  }

  return (
    <section className="mx-auto max-w-7xl px-5 pb-16 md:px-10">
      <div className="mb-6 border-b border-gray-200 pb-4">
        <h2 className="text-2xl font-medium tracking-tight">
          Top Rated Products
        </h2>
        <p className="mt-1 text-sm text-gray-500">
          Highly rated tech, selected by customer feedback.
        </p>
      </div>

      <div className="grid grid-cols-2 gap-3 md:grid-cols-5">
        {data.products.map((product) => (
          <ProductCard key={product.id} product={product} />
        ))}
      </div>
    </section>
  );
};
