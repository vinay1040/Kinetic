import { Loader } from "@/components/shared/Loader";
import { useAddress } from "@/features/addresses/hooks/useAddress";
import { useWishlist } from "@/features/wishlist/hooks/useWishlist";
import { useMyOrder } from "@/hooks/orders/useMyOrder";
import { ArrowRight, Heart, MapPin, Settings, ShoppingBag } from "lucide-react";
import { Link } from "react-router";
const formatStat = (count: number, isLoading?: boolean, isError?: boolean) => {
  if (isLoading) return <Loader />;
  if (isError) return "—";
  return count;
};
export const AccountStatistics = () => {
  const {
    data: orders = [],
    isError: ordersError,
    isLoading: ordersLoading,
  } = useMyOrder();
  const {
    data: addresses = [],
    isLoading: addressesLoading,
    isError: addressesError,
  } = useAddress();
  const { data: wishlist } = useWishlist();
  const stats = [
    {
      label: "Orders",
      value: formatStat(orders.length, ordersLoading, ordersError),
      description: "Total purchases",
      linkText: "View orders",
      to: "/profile/orders",
      icon: ShoppingBag,
    },
    {
      label: "Wishlist",
      value: wishlist?.length ?? 0,
      description: "Saved products",
      linkText: "View wishlist",
      to: "/profile/wishlist",
      icon: Heart,
    },
    {
      label: "Addresses",
      value: formatStat(addresses.length, addressesLoading, addressesError),
      description: "Saved delivery addresses",
      linkText: "Manage account",
      to: "/profile/settings",
      icon: MapPin,
    },
    {
      label: "Settings",
      value: "Manage",
      description: "Profile and preferences",
      to: "/profile/settings",
      icon: Settings,
    },
  ];
  return (
    <section
      aria-label="Account shortcuts"
      className="grid  gap-3 grid-cols-2 xl:grid-cols-4"
    >
      {stats.map(
        ({ label, value, description, to, icon: Icon }) => (
          <Link
            key={label}
            to={to}
            className="group rounded-2xl border border-border/70 bg-card p-4 transition duration-200 hover:-translate-y-0.5 hover:border-primary/25 hover:shadow-md focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
          >
            <div className="flex items-center justify-between">
              <div className="rounded-xl bg-surface-low p-3 text-primary transition-colors group-hover:bg-surface-container">
                <Icon size={20} strokeWidth={1.8} />
              </div>
              <span className="text-sm text-muted-foreground">{label}</span>
            </div>
            <div className="mt-5 flex items-end justify-between gap-2">
              <div className="min-w-0">
                <p className="text-2xl font-semibold tracking-tight text-foreground">
                  {value}
                </p>
                <p className="mt-1 truncate text-xs text-muted-foreground">
                  {description}
                </p>
              </div>

              <ArrowRight
                size={16}
                className="mb-1 shrink-0 text-muted-foreground transition-transform group-hover:translate-x-0.5 group-hover:text-primary"
              />
            </div>
          </Link>
        ),
      )}
    </section>
  );
};
