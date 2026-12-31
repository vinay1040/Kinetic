import { Outlet } from "react-router";
import AccountSidebar from "@/features/account/components/accountSideBar";

const AccountLayout = () => {
  return (
    <div className="min-h-screen bg-background">
      <div className="mx-auto flex w-full max-w-7xl flex-col gap-3 px-4 py-6 sm:px-6 md:flex-row md:gap-4 md:py-4">
        <aside className="hidden w-60 shrink-0 md:sticky md:top-24 md:block md:self-start">
          <AccountSidebar />
        </aside>

        <main className="min-w-0 flex-1">
          <Outlet />
        </main>
      </div>
    </div>
  );
};

export default AccountLayout;
