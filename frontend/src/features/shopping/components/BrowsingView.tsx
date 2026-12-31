import { HeroSection } from "./HeroSection";
import { CategorySection } from "./CategorySection";
import { TrendingSection } from "./TrendingSection";
import { BudgetSection } from "./BudgetSection";

export const BrowsingView = () => {
  return (
    <>
      <HeroSection />
      <CategorySection />
      <TrendingSection />
      <BudgetSection/>
    </>
  );
};