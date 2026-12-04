import { useEffect, useRef, useState } from "react";
import { SideBar } from "@/components/SideBar";
import { ChevronDown, SlidersHorizontal, X } from "lucide-react";
import { Button, Spin } from "antd";
import { useProduct } from "@/features/products/context/ProductContext";
import ProductCard from "@/features/products/components/ProductCard";
import { useCategory } from "@/hooks/products/useCategory";
import { useStoreHook } from "@/hooks/products/useStoreHook";
import { SortBy } from "./SortBy";

export const DiscoveryView = () => {
  const [isSortOpen, setIsSortOpen] = useState(false);
  const [isFilterOpen, setIsFilterOpen] = useState(false);

  const sortDropdownRef = useRef<HTMLDivElement>(null);

  const { filters, setFilters } = useProduct();

  const { products, page, totalPages, setPage, isPending, isError, refetch } =
    useStoreHook();

  const { data: categories = [] } = useCategory();

  const selectCategories = filters.categories ?? [];
  const selectMainCategories = filters.mainCategories ?? [];
  const minPrice = filters.minPrice ?? 0;
  const maxPrice = filters.maxPrice ?? Infinity;
  const minRating = filters.minRating ?? 0;

  const renderSidebar = () => (
    <SideBar
      categories={categories}
      selectCategories={selectCategories}
      setSelectCategories={(selected) =>
        setFilters((current) => ({
          ...current,
          categories: selected.length ? selected : undefined,
        }))
      }
      selectMainCategories={selectMainCategories}
      setSelectMainCategories={(selected) =>
        setFilters((current) => ({
          ...current,
          mainCategories: selected.length ? selected : undefined,
        }))
      }
      minPrice={minPrice}
      setMinPrice={(price) =>
        setFilters((current) => ({
          ...current,
          minPrice: price > 0 ? price : undefined,
        }))
      }
      maxPrice={maxPrice}
      setMaxPrice={(price) =>
        setFilters((current) => ({
          ...current,
          maxPrice: Number.isFinite(price) ? price : undefined,
        }))
      }
      minRating={minRating}
      setMinRating={(rating) =>
        setFilters((current) => ({
          ...current,
          minRating: rating > 0 ? rating : undefined,
        }))
      }
    />
  );

  useEffect(() => {
    const handleOutsideClick = (event: MouseEvent) => {
      if (
        sortDropdownRef.current &&
        !sortDropdownRef.current.contains(event.target as Node)
      ) {
        setIsSortOpen(false);
      }
    };

    const handleEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsSortOpen(false);
        setIsFilterOpen(false);
      }
    };

    document.addEventListener("mousedown", handleOutsideClick);
    document.addEventListener("keydown", handleEscape);

    return () => {
      document.removeEventListener("mousedown", handleOutsideClick);
      document.removeEventListener("keydown", handleEscape);
    };
  }, []);

  useEffect(() => {
    const handleResize = () => {
      if (window.innerWidth >= 1024) {
        setIsFilterOpen(false);
      }
    };

    window.addEventListener("resize", handleResize);

    return () => window.removeEventListener("resize", handleResize);
  }, []);

  const pageNumbers = Array.from(
    { length: totalPages },
    (_, index) => index + 1,
  );

  return (
    <main className="min-h-screen">
      <div className="mx-auto max-w-7xl mt-3">
        <div className="lg:hidden sm:w-full flex gap-2 justify-end px-4">
          <div className=" ">
            <button
              onClick={() => setIsFilterOpen(true)}
              className="bg-white p-2 flex items-center sm:w-50 rounded-lg border gap-2 "
            >
              <SlidersHorizontal size={14} />{" "}
              <span className="text-sm">FILTERS</span>
            </button>
          </div>
          <div ref={sortDropdownRef} className="relative w-40 sm:w-48">
            <button
              type="button"
              onClick={() => setIsSortOpen((open) => !open)}
              className="flex h-9 w-full items-center justify-between rounded-lg border border-slate-200 bg-white px-3 text-sm"
            >
              Sort by
              <ChevronDown size={16} />
            </button>

            <SortBy isSortOpen={isSortOpen} setIsSortOpen={setIsSortOpen} />
          </div>
        </div>
        {/* Mobile and tablet filter drawer */}
        {isFilterOpen && (
          <div
            className="fixed inset-0 z-[1000] bg-black/40 lg:hidden"
            onClick={() => setIsFilterOpen(false)}
          >
            <aside
              role="dialog"
              aria-modal="true"
              aria-label="Product filters"
              onClick={(event) => event.stopPropagation()}
              className="absolute inset-y-0 left-0 w-[min(88vw,360px)] overflow-y-auto bg-white p-4 shadow-xl"
            >
              <div className="mb-4 flex items-center justify-between border-b border-slate-200 pb-3">
                <h2 className="text-lg font-semibold text-slate-900">
                  Filters
                </h2>

                <button
                  type="button"
                  aria-label="Close filters"
                  onClick={() => setIsFilterOpen(false)}
                >
                  <X size={22} />
                </button>
              </div>

              {renderSidebar()}
            </aside>
          </div>
        )}

        {/* Main layout */}
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[260px_minmax(0,1fr)]">
          {/* Desktop sidebar - only large screens */}
          <aside className="hidden lg:block">
            <div className="sticky top-6 max-h-[calc(100vh-3rem)] overflow-y-auto">
              {renderSidebar()}
            </div>
          </aside>

          {/* Products */}
          <section className="min-w-0">
            {isPending ? (
              <div className="flex min-h-80 items-center justify-center">
                <Spin size="large" />
              </div>
            ) : isError ? (
              <div className="flex min-h-80 flex-col items-center justify-center gap-3">
                <p className="text-sm text-red-600">
                  Unable to load products. Please try again.
                </p>

                <Button onClick={() => void refetch()}>Retry</Button>
              </div>
            ) : products.length > 0 ? (
              <div className="grid grid-cols-2 gap-2 sm:grid-cols-3 xl:grid-cols-4">
                {products.map((product) => (
                  <ProductCard key={product.id} product={product} />
                ))}
              </div>
            ) : (
              <div className="flex min-h-80 flex-col items-center justify-center rounded-2xl border border-dashed border-slate-300 p-8 text-center">
                <h2 className="text-lg font-semibold text-slate-900">
                  No products found
                </h2>

                <p className="mt-2 text-sm text-slate-500">
                  Try changing your filters or search term.
                </p>
              </div>
            )}

            {totalPages > 1 && (
              <div className="mt-6 overflow-x-auto pb-2">
                <div className="flex w-max min-w-full items-center justify-center gap-2">
                  <Button
                    disabled={page <= 1}
                    onClick={() => setPage((current) => current - 1)}
                  >
                    Previous
                  </Button>

                  {pageNumbers.map((pageNumber) => (
                    <Button
                      key={pageNumber}
                      type={pageNumber === page ? "primary" : "default"}
                      onClick={() => setPage(pageNumber)}
                    >
                      {pageNumber}
                    </Button>
                  ))}

                  <Button
                    disabled={page >= totalPages}
                    onClick={() => setPage((current) => current + 1)}
                  >
                    Next
                  </Button>
                </div>
              </div>
            )}
          </section>
        </div>
      </div>
    </main>
  );
};
