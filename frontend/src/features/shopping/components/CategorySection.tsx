
import { ArrowUpRight } from "lucide-react";
import { Link } from "react-router";

import { useCategory } from "@/hooks/products/useCategory";

import phone from "@/assets/phone.png";
import tablet from "@/assets/tablet.png";
import laptop from "@/assets/laptop.png";
import pc from "@/assets/pc.png";
import ssd from "@/assets/ssd.png";
import headphones from "@/assets/headphones.png";
import earbuds from "@/assets/earbuds.png";
import speakers from "@/assets/speakers.png";
import camera from "@/assets/camera.png";
import smartwatch from "@/assets/watch.png";
import controller from "@/assets/controller.png";
import tv from "@/assets/tv.png";
import smartHome from "@/assets/smarthome.png";
import router from "@/assets/router.png";
import cable from "@/assets/cable.png";
import powerbank from "@/assets/powerbank.png";

const getCategoryImage = (name: string): string | undefined => {
  const category = name.toLowerCase();

  if (/mobile|phone/.test(category)) return phone;
  if (/tablet/.test(category)) return tablet;
  if (/laptop|computer/.test(category)) return laptop;
  if (/pc component|processor|hardware/.test(category)) return pc;
  if (/storage|memory/.test(category)) return ssd;
  if (/speaker|soundbar/.test(category)) return speakers;
  if (/audio|headphone/.test(category)) return headphones;
  if (/earbud/.test(category)) return earbuds;
  if (/camera|photography/.test(category)) return camera;
  if (/wearable|watch/.test(category)) return smartwatch;
  if (/gaming|game/.test(category)) return controller;
  if (/tv|entertainment/.test(category)) return tv;
  if (/network|router/.test(category)) return router;
  if (/home|smart living/.test(category)) return smartHome;
  if (/accessor|cable|charger/.test(category)) return cable;
  if (/power|battery/.test(category)) return powerbank;

  return undefined;
};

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

      <div className="grid grid-cols-2 gap-x-5 gap-y-10 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-6">
        {categories.map((category) => {
          const image = getCategoryImage(category.mainCategory);

          return (
            <Link
              key={category.mainCategory}
              to={`/store?mainCategories=${encodeURIComponent(category.mainCategory)}`}
              className="group flex min-w-0 flex-col items-center text-center"
            >
              <div className="flex h-32 w-full rounded-full items-center bg- justify-center sm:h-36">
                {image && (
                  <img
                    src={image}
                    alt={category.mainCategory}
                    loading="lazy"
                    draggable={false}
                    className="h-18 w-18 object-contain transition-transform duration-300 ease-out group-hover:-translate-y-1 group-hover:scale-105"
                  />
                )}
              </div>

              <h3 className="mt-3 text-sm font-semibold text-slate-800 transition-colors group-hover:text-blue-600">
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