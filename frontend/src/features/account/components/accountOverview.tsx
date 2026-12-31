import { Link } from "react-router";
import { ArrowRight, ShoppingBag } from "lucide-react";

import { useMyOrder } from "@/hooks/orders/useMyOrder";
import OrderCard from "../../orders/components/OrderCard";
import { AccountStatistics } from "./AccountStatistics";
import { Loader } from "@/components/shared/Loader";
import { AccountProfileHeader } from "./accountProfileHeader";
import { useAuth } from "@/features/auth/context/AuthContext";

const AccountOverview = () => {
  const { user } = useAuth();
  const {
    data: orders = [],
    isLoading: ordersLoading,
    isError: ordersError,
  } = useMyOrder();

  const recentOrders = [...orders]
    .sort(
      (firstOrder, secondOrder) =>
        new Date(secondOrder.createdAt).getTime() -
        new Date(firstOrder.createdAt).getTime(),
    )
    .slice(0, 3);

  return (
    <div className="space-y-6 sm:space-y-8">
      <AccountProfileHeader />

      <header className="hidden items-end justify-between gap-4 md:flex">
        <div>
          <p className="text-sm font-medium text-primary">Your account</p>
          <h1 className="mt-1 text-2xl font-semibold tracking-tight text-foreground">
            Welcome back{user?.name ? `, ${user.name.split(" ")[0]}` : ""}
          </h1>
          <p className="mt-2 text-sm text-muted-foreground">
            Here’s a quick look at your account and recent activity.
          </p>
        </div>
      </header>

      <AccountStatistics />

      {/* Recent Orders */}
      <section className="rounded-2xl  bg-card p-4 shadow-sm sm:p-6">
        <div className="mb-5 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2 className="text-lg font-semibold text-foreground">
              Recent Orders
            </h2>

            <p className="mt-1 text-sm text-muted-foreground">
              Keep track of your latest purchases.
            </p>
          </div>

          <Link
            to="/profile/orders"
            className="inline-flex items-center gap-2 text-sm font-medium text-primary transition-colors hover:text-primary/75"
          >
            View all orders
            <ArrowRight size={16} />
          </Link>
        </div>

        {/* Loading */}
        {ordersLoading && <Loader />}

        {/* Error */}
        {ordersError && (
          <div className="rounded-lg bg-red-50 p-5 text-center">
            <p className="font-medium text-red-700">
              Unable to load your orders.
            </p>

            <p className="mt-1 text-sm text-red-600">Please try again later.</p>
          </div>
        )}

        {/* Empty */}
        {!ordersLoading && !ordersError && recentOrders.length === 0 && (
          <div className="flex flex-col items-center rounded-xl border border-border px-4 py-12 text-center">
            <div className="rounded-full bg-muted p-4">
              <ShoppingBag size={28} className="text-muted-foreground" />
            </div>

            <h3 className="mt-4 font-semibold text-foreground">
              No orders yet
            </h3>

            <p className="mt-2 max-w-sm text-sm text-muted-foreground">
              You haven't placed any orders yet. Explore our store and find
              something you like.
            </p>

            <Link
              to="/store"
              className="mt-5 inline-flex items-center gap-2 rounded-lg bg-primary px-5 py-2.5 text-sm font-medium text-primary-foreground transition-opacity hover:opacity-90"
            >
              Explore Store
              <ArrowRight size={16} />
            </Link>
          </div>
        )}

        {/* Recent Order List */}
        {!ordersLoading && !ordersError && recentOrders.length > 0 && (
          <div className="space-y-4">
            {recentOrders.map((order) => (
              <OrderCard key={order.id} order={order} />
            ))}
          </div>
        )}
      </section>
    </div>
  );
};

export default AccountOverview;
