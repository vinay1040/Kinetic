
import { useState } from "react";
import { ChevronLeft, ChevronRight, ArrowRight } from "lucide-react";
import { useNavigate } from "react-router";

import { useCategory } from "@/hooks/products/useCategory";

import heroImg from "@/assets/heroImg.png";
import workstation from "@/assets/workstation.png";
import headphones from "@/assets/headphones.png";
import smartHome from "@/assets/smarthome.png";
import smartwatch from "@/assets/watch.png";
import { useProductFilters } from "@/hooks/products/useProductFilters";

export const HeroSection = () => {
  const [activeIndex, setActiveIndex] = useState(0);

  const navigate = useNavigate();
  const { setFilters } = useProductFilters();
  const { data: categories = [] } = useCategory();

  const featuredCategories = categories
    .filter(({ mainCategory }) =>
      /gaming|computer|laptop|audio|camera|mobile|tablet|wearable/i.test(
        mainCategory,
      ),
    )
    .slice(0, 4);

  // Get image according to category
  const getCategoryImage = (name: string) => {
    if (/audio|headphone|speaker/i.test(name)) return headphones;
    if (/gaming|computer|laptop|pc/i.test(name)) return workstation;
    if (/wearable|watch/i.test(name)) return smartwatch;
    if (/home/i.test(name)) return smartHome;

    return heroImg;
  };

  // Create slider content
  const slides = [
    {
      title: "Technology, thoughtfully selected.",
      eyebrow: "Welcome to Kinetic",
      description:
        "Discover technology that fits your lifestyle. Explore devices, accessories and innovations worth bringing home.",
      image: heroImg,
      buttonText: "Explore collection",
      category: null as string | null,
    },
    ...featuredCategories.map(({ mainCategory }) => ({
      title: mainCategory,
      eyebrow: "Explore our collection",
      description: `Discover our collection of ${mainCategory.toLowerCase()} products, selected to bring more to your everyday technology experience.`,
      image: getCategoryImage(mainCategory),
      buttonText: `Explore ${mainCategory}`,
      category: mainCategory,
    })),
  ];

  const activeSlide = slides[activeIndex] ?? slides[0];

  // Navigate between slides
  const showPrevious = () => {
    setActiveIndex((current) =>
      current === 0 ? slides.length - 1 : current - 1,
    );
  };

  const showNext = () => {
    setActiveIndex((current) =>
      current === slides.length - 1 ? 0 : current + 1,
    );
  };

  // Navigate to store with selected category
const handleExplore = () => {
  if (activeSlide.category) {
    setFilters(
      (prev) => ({
        ...prev,
        mainCategories: [activeSlide.category!],
        categories: [],
      }),
      { replace: false },
    );
  }

  navigate("/store");
};

  return (
    <section
      aria-label="Featured collections"
      className="relative mx-auto h-[420px] w-full overflow-hidden bg-slate-900 sm:h-[480px] lg:h-[520px]"
    >
      <img
        key={activeSlide.image}
        src={activeSlide.image}
        alt=""
        className="absolute inset-0 h-full w-full object-cover"
      />

      <div className="absolute inset-0 bg-gradient-to-r from-black/80 via-black/45 to-black/10" />

      <div className="relative z-10 mx-auto flex h-full max-w-7xl items-center px-6 md:px-10">
        <div className="max-w-xl text-white">
          <p className="mb-4 text-[10px] font-medium uppercase tracking-[0.3em] text-blue-300">
            {activeSlide.eyebrow}
          </p>

          <h1 className="mb-5 text-4xl font-semibold leading-tight tracking-tight sm:text-5xl lg:text-6xl">
            {activeSlide.title}
          </h1>

          <p className="mb-8 max-w-md text-sm leading-7 text-gray-200 sm:text-base">
            {activeSlide.description}
          </p>

          <button
            type="button"
            onClick={handleExplore}
            className="inline-flex items-center gap-3 rounded-full bg-blue-600 px-6 py-3 text-xs font-semibold text-white transition hover:bg-blue-700"
          >
            {activeSlide.buttonText}
            <ArrowRight size={16} />
          </button>
        </div>
      </div>

      {slides.length > 1 && (
        <>
          {/* Slide navigation */}
          <div className="absolute bottom-7 right-6 z-20 flex items-center gap-3 sm:right-10">
            <span className="mr-2 text-xs tabular-nums text-white/80">
              {String(activeIndex + 1).padStart(2, "0")} /{" "}
              {String(slides.length).padStart(2, "0")}
            </span>

            <button
              type="button"
              onClick={showPrevious}
              aria-label="Previous slide"
              className="flex h-10 w-10 items-center justify-center rounded-full border border-white/40 text-white transition hover:bg-white hover:text-slate-900"
            >
              <ChevronLeft size={20} />
            </button>

            <button
              type="button"
              onClick={showNext}
              aria-label="Next slide"
              className="flex h-10 w-10 items-center justify-center rounded-full border border-white/40 text-white transition hover:bg-white hover:text-slate-900"
            >
              <ChevronRight size={20} />
            </button>
          </div>

          {/* Slide indicators */}
          <div className="absolute bottom-9 left-6 z-20 flex gap-2 sm:left-10">
            {slides.map((slide, index) => (
              <button
                key={slide.title}
                type="button"
                onClick={() => setActiveIndex(index)}
                aria-label={`Go to slide ${index + 1}`}
                aria-current={activeIndex === index}
                className={`h-1.5 rounded-full transition-all ${
                  activeIndex === index
                    ? "w-8 bg-white"
                    : "w-3 bg-white/40 hover:bg-white/70"
                }`}
              />
            ))}
          </div>
        </>
      )}
    </section>
  );
}