import Footer from "@/components/shared/Footer";
import MobileBottomNav from "@/components/shared/Nav/MobileBottomNav";
import { NavBar } from "@/components/shared/Nav/NavBar";
import { Outlet, useLocation } from "react-router";

export const MainLayout = () => {
  const { pathname } = useLocation();
  const isAccountPage = pathname.startsWith("/profile")
  return (
    <div className=" flex max-w-7xl min-h-dvh flex-col bg-white ">
      <NavBar />

      <main className="min-w-0 flex-1 pb-16 md:pb-0">
        <Outlet />
      </main>

      {!isAccountPage && <Footer />}
      <MobileBottomNav />
    </div>
  );
};
