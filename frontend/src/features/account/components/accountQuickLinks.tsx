
import { Link } from "react-router";
import {
  UserRound,
  MapPin,
  ShieldCheck,
  ChevronRight,
} from "lucide-react";

const accountLinks = [
  {
    label: "Personal Information",
    description: "Manage your name and contact details",
    icon: UserRound,
  },
  {
    label: "Saved Addresses",
    description: "Manage your delivery addresses",
    icon: MapPin,
  },
  {
    label: "Account Security",
    description: "Manage your account security",
    icon: ShieldCheck,
  },
];

const AccountQuickLinks = () => {
  return (
    <section className="space-y-3 md:hidden">
      <h2 className="text-lg font-semibold text-foreground">
        My Account
      </h2>

      <div className="overflow-hidden rounded-xl border border-border bg-card divide-y divide-border">
        {accountLinks.map((item) => {
          const Icon = item.icon;

          return (
            <Link
              key={item.label}
              to="/profile/settings"
              className="flex items-center gap-3 p-4 transition-colors hover:bg-muted"
            >
              <div className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                <Icon size={20} />
              </div>

              <div className="min-w-0 flex-1">
                <h3 className="text-sm font-medium text-foreground">
                  {item.label}
                </h3>

                <p className="mt-1 text-xs text-muted-foreground">
                  {item.description}
                </p>
              </div>

              <ChevronRight
                size={18}
                className="shrink-0 text-muted-foreground"
              />
            </Link>
          );
        })}
      </div>
    </section>
  );
};

export default AccountQuickLinks;