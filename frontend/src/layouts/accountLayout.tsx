import { Outlet } from "react-router";
import AccountSidebar from "@/features/account/components/accountSideBar";

const AccountLayout = () => {
  return (
    <div className="min-h-screen bg-background m-2 max-w-7xl mx-auto px-4">
      <div className="mx-auto flex w-full max-w-screen flex-col lg:gap-4 gap-2 md:flex-row md:gap-1">
        {/* Desktop sidebar */}
        <aside className="hidden shrink-0 self-start md:sticky md:top-20 md:block md:w-60">
          {" "}
          <AccountSidebar />
        </aside>

        {/* Account page content */}
        <main className="min-w-0 flex-1">
          <Outlet />
        </main>
      </div>
    </div>
  );
};

export default AccountLayout;
