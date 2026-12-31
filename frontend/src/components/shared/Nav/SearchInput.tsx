
import { useLocation, useNavigate } from "react-router";
import { Search } from "lucide-react";

import { useProductFilters } from "@/hooks/products/useProductFilters";

const SearchInput = () => {
  const { filters, setFilters } = useProductFilters();
  const navigate = useNavigate();
  const location = useLocation();

  const search = filters.search ?? "";

  const updateSearch = (value: string) => {
    // If the user searches outside the store, open the store with that search.
    if (location.pathname !== "/store" && value.trim()) {
      navigate(`/store?search=${encodeURIComponent(value)}`);
      return;
    }

    setFilters((current) => ({
      ...current,
      search: value,
    }));
  };

  return (
    <label className="flex h-11 min-w-0 w-full max-w-105 items-center gap-3 rounded-full shadow bg-surface-low px-4 ">
      <Search
        size={19}
        className="shrink-0"
        aria-hidden="true"
      />

      <input
        type="search"
        placeholder="Search products..."
        aria-label="Search products"
        value={search}
        onChange={(event) => updateSearch(event.target.value)}
        className="h-full min-w-0 flex-1 bg-transparent text-sm text-foreground outline-none placeholder:text-muted-foreground"
      />
    </label>
  );
};

export default SearchInput;
