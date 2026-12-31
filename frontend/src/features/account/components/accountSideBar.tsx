
import { NavLink } from "react-router";
import {
  User,
  ShoppingBag,
  Heart,
  Settings,
  LogOut,
} from "lucide-react";
import { Popconfirm } from "antd";

import { useAuth } from "@/features/auth/context/AuthContext";
import { ProfileInitial } from "./profileInitial";

type AccountSidebarProps = {
  onNavigate?: () => void;
};

const accountMenuItems = [
  {
    label: "Overview",
    path: "/profile",
    icon: User,
    end: true,
  },
  {
    label: "Orders",
    path: "/profile/orders",
    icon: ShoppingBag,
    end: false,
  },
  {
    label: "Wishlist",
    path: "/profile/wishlist",
    icon: Heart,
    end: true,
  },
  {
    label: "Settings",
    path: "/profile/settings",
    icon: Settings,
    end: true,
  },
];

const AccountSidebar = ({ onNavigate }: AccountSidebarProps) => {
  const { user, logout } = useAuth();

  return (
    <div className="w-full rounded-2xl  border-border/70 bg-card p-3 shadow-sm">
      {/* Profile Information */}
      <div className="mb-4 flex items-center gap-3 border-b border-border/70 px-2 pb-4 pt-1">
        <ProfileInitial className="size-11 text-sm" />

        <div className="min-w-0">
          <h2 className="truncate text-sm font-semibold text-foreground">
            {user?.name || "My Account"}
          </h2>

          <p className="mt-1 text-xs text-muted-foreground">
            Personal account
          </p>
        </div>
      </div>

      {/* Navigation */}
      <nav className="space-y-1">
        <p className="mb-2 px-3 text-[11px] font-semibold uppercase tracking-[0.14em] text-muted-foreground">
          Menu
        </p>

        {accountMenuItems.map((item) => {
          const Icon = item.icon;

          return (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.end}
              onClick={onNavigate}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-lg px-3 py-3 text-sm transition-colors ${
                  isActive
                    ? "bg-surface-low font-semibold text-primary"
                    : "font-medium text-muted-foreground hover:bg-muted/60 hover:text-foreground"
                }`
              }
            >
              <Icon size={18} strokeWidth={1.8} />
              <span>{item.label}</span>
            </NavLink>
          );
        })}

        {/* Logout */}
        <div className="mt-5 border-t border-border pt-4">
          <Popconfirm
            title="Are you sure?"
            description="Do you want to log out?"
            onConfirm={logout}
          >
            <button
              type="button"
              className="flex w-full items-center gap-3 rounded-lg px-3 py-3 text-sm font-medium text-muted-foreground transition-colors hover:bg-red-50 hover:text-red-600"
            >
              <LogOut size={18} strokeWidth={1.8} />
              <span>Logout</span>
            </button>
          </Popconfirm>
        </div>
      </nav>
    </div>
  );
};

export default AccountSidebar;
