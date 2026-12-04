
import {
  ArrowUpRight,
  Monitor,
  Headphones,
  House,
  Watch,
  Camera,
  Smartphone,
  Tablet,
  Laptop,
  Cpu,
  HardDrive,
  Gamepad2,
  Tv,
  Speaker,
  Cable,
  BatteryCharging,
  type LucideIcon,
} from "lucide-react";

import { Link } from "react-router";
import { useCategory } from "@/hooks/products/useCategory";

const getCategoryIcon = (name: string): LucideIcon => {
  const category = name.toLowerCase();

  if (/mobile|phone/.test(category)) return Smartphone;
  if (/tablet/.test(category)) return Tablet;
  if (/laptop|computer|computing/.test(category)) return Laptop;
  if (/pc component|processor|hardware/.test(category)) return Cpu;
  if (/storage|memory/.test(category)) return HardDrive;
  if (/audio|headphone|earbud/.test(category)) return Headphones;
  if (/speaker|soundbar/.test(category)) return Speaker;
  if (/camera|photography/.test(category)) return Camera;
  if (/wearable|watch/.test(category)) return Watch;
  if (/gaming|game/.test(category)) return Gamepad2;
  if (/tv|entertainment/.test(category)) return Tv;
  if (/home/.test(category)) return House;
  if (/accessor|cable|charger/.test(category)) return Cable;
  if (/power|battery/.test(category)) return BatteryCharging;

  return Monitor;
};

const colorStyles = [
  "bg-blue-50 text-blue-600 group-hover:bg-blue-100",
  "bg-orange-50 text-orange-600 group-hover:bg-orange-100",
  "bg-violet-50 text-violet-600 group-hover:bg-violet-100",
  "bg-emerald-50 text-emerald-600 group-hover:bg-emerald-100",
  "bg-rose-50 text-rose-600 group-hover:bg-rose-100",
  "bg-amber-50 text-amber-600 group-hover:bg-amber-100",
];

export const CategorySection = () => {
  const { data: categories = [], isLoading } = useCategory();

  if (isLoading || categories.length === 0) return null;

  return (
    <section className="mx-auto max-w-7xl px-5 py-16 md:px-10">
      <div className="mb-10 flex items-end justify-between">
        <div>
          <p className="mb-2 text-[10px] font-semibold uppercase tracking-[0.2em] text-blue-600">
            Find your favourites
          </p>

          <h2 className="text-2xl font-semibold tracking-tight text-slate-900 md:text-3xl">
            Explore Categories
          </h2>

          <p className="mt-2 text-sm text-slate-500">
            Everything you need, all in one place.
          </p>
        </div>

        <span className="hidden text-sm text-slate-400 sm:block">
          {categories.length} categories
        </span>
      </div>

      <div className="grid grid-cols-2 gap-x-4 gap-y-10 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-6">
        {categories.map((category, index) => {
          const Icon = getCategoryIcon(category.mainCategory);
          const color = colorStyles[index % colorStyles.length];

          return (
            <Link
              key={category.mainCategory}
              to={`/store?mainCategories=${encodeURIComponent(category.mainCategory)}`}
              className="group flex flex-col items-center text-center"
            >
              <div
                className={`mb-4 flex h-20 w-20 items-center justify-center rounded-full transition-all duration-300 group-hover:-translate-y-1 group-hover:scale-105 sm:h-24 sm:w-24 ${color}`}
              >
                <Icon size={34} strokeWidth={1.4} />
              </div>

              <h3 className="text-sm font-semibold text-slate-800 transition-colors group-hover:text-blue-600">
                {category.mainCategory}
              </h3>

              <span className="mt-1 inline-flex items-center gap-1 text-xs text-slate-400 transition-colors group-hover:text-blue-500">
                Explore
                <ArrowUpRight
                  size={12}
                  className="transition-transform group-hover:-translate-y-0.5 group-hover:translate-x-0.5"
                />
              </span>
            </Link>
          );
        })}
      </div>
    </section>
  );
};
