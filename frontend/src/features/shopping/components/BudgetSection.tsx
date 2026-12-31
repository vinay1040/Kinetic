import { Link } from "react-router";
import { ArrowUpRight } from "lucide-react";

const budgets = [
  {
    title: "Under ₹10,000",
    description: "Everyday essentials",
    minPrice: 0,
    maxPrice: 10000,
  },
  {
    title: "₹10,000 – ₹25,000",
    description: "Smart upgrades",
    minPrice: 10000,
    maxPrice: 25000,
  },
  {
    title: "₹25,000 – ₹50,000",
    description: "Performance tech",
    minPrice: 25000,
    maxPrice: 50000,
  },
  {
    title: "Above ₹50,000",
    description: "Premium hardware",
    minPrice: 50000,
  },
];

export const BudgetSection = () => {
  return (
    <section className="mx-auto max-w-7xl px-5 pb-16 md:px-10">
      <div className="mb-6">
        <h2 className="text-2xl font-medium tracking-tight">Shop by Budget</h2>
        <p className="mt-1 text-sm text-gray-500">
          Find the right tech within your budget.
        </p>
      </div>

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
        {budgets.map((budget) => {
          const query = new URLSearchParams();

          query.set("minPrice", String(budget.minPrice));

          if (budget.maxPrice !== undefined) {
            query.set("maxPrice", String(budget.maxPrice));
          }

          return (
            <Link
              key={budget.title}
              to={`/store?${query.toString()}`}
              className="group flex min-h-36 flex-col justify-between rounded-xl border border-gray-200 bg-white p-5 transition-colors hover:border-blue-400"
            >
              <div>
                <h3 className="text-lg font-medium text-gray-900">
                  {budget.title}
                </h3>
                <p className="mt-1 text-sm text-gray-500">
                  {budget.description}
                </p>
              </div>

              <div className="flex justify-end">
                <ArrowUpRight
                  size={19}
                  className="text-gray-400 transition-colors group-hover:text-blue-600"
                />
              </div>
            </Link>
          );
        })}
      </div>
    </section>
  );
};
