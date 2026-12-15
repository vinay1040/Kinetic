
import { useProductFilters } from "@/hooks/products/useProductFilters";
import { Check } from "lucide-react";

type SortbyProp = {
  isSortOpen: boolean;
  setIsSortOpen: (open: boolean) => void;
};

export const SortBy = ({
  isSortOpen,
  setIsSortOpen,
}: SortbyProp) => {
  const { filters, setFilters } = useProductFilters();

  const sortByValue = [
    ["default", "Default"],
    ["price-asc", "Price: Low to High"],
    ["price-desc", "Price: High to Low"],
    ["rating-desc", "Rating: Highest First"],
    ["rating-asc", "Rating: Lowest First"],
    ["title-asc", "Title: A to Z"],
    ["title-desc", "Title: Z to A"],
  ];

  const selectedSort =
    filters.sortBy && filters.sortOrder
      ? `${filters.sortBy}-${filters.sortOrder}`
      : "";

  const handleSort = (value: string) => {
    if (value === "default") {
      setFilters((current) => ({
        ...current,
        sortBy: undefined,
        sortOrder: undefined,
      }));

      setIsSortOpen(false);
      return;
    }

    const [sortBy, sortOrder] = value.split("-") as [
      "price" | "rating" | "title",
      "asc" | "desc"
    ];

    setFilters((current) => ({
      ...current,
      sortBy,
      sortOrder,
    }));

    setIsSortOpen(false);
  };

  if (!isSortOpen) return null;

  return (
    <div
      role="listbox"
      aria-label="Sort products"
      className="absolute right-0 z-20 mt-2 w-full overflow-hidden rounded-xl border border-slate-200 bg-white p-1.5 shadow-xl shadow-slate-900/10"
    >
      <p className="px-2.5 pb-1.5 pt-1 text-[10px] font-semibold uppercase tracking-[0.12em] text-slate-400">
        Sort products
      </p>

      {sortByValue.map(([value, label]) => (
        <button
          key={value}
          type="button"
          role="option"
          aria-selected={selectedSort === value}
          onClick={() => handleSort(value)}
          className={`flex w-full items-center justify-between rounded-lg px-2.5 py-2 text-left text-sm transition ${
            selectedSort === value
              ? "bg-slate-100 font-medium text-slate-900"
              : "text-slate-600 hover:bg-slate-50 hover:text-slate-900"
          }`}
        >
          {label}

          {selectedSort === value && (
            <Check size={15} className="text-slate-700" />
          )}
        </button>
      ))}
    </div>
  );
};