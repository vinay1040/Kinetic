
import { useAuth } from "@/features/auth/context/AuthContext";
import { ProfileInitial } from "./profileInitial";

export const AccountProfileHeader = () => {
  const { user } = useAuth();

  return (
    <section className="flex items-center gap-4 rounded-2xl border border-border/70 bg-card p-4 shadow-sm md:hidden">
      <ProfileInitial className="size-14 text-lg" />

      <div className="min-w-0">
        <p className="text-xs font-medium uppercase tracking-wider text-muted-foreground">
          My account
        </p>
        <h1 className="mt-1 truncate text-lg font-semibold text-foreground">
          {user?.name || "My Account"}
        </h1>
        {user?.phone && (
          <p className="mt-0.5 text-sm text-muted-foreground">{user.phone}</p>
        )}
      </div>
    </section>
  );
};
