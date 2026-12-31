import { useState } from "react";
import { Pencil, Phone, UserRound } from "lucide-react";

import { useAuth } from "@/features/auth/context/AuthContext";
import { ProfileForm } from "@/features/auth/components/profile-form";
import { ProfileInitial } from "../components/profileInitial";

const ProfilePage = () => {
  const { user } = useAuth();
  const [isEditing, setIsEditing] = useState(false);

  if (!user) return null;

  return (
    <div className="space-y-8">
      <div>
        <h1 className="text-2xl font-semibold tracking-tight text-foreground">
          Personal Profile
        </h1>
        <p className="mt-2 text-sm text-muted-foreground">
          Manage your personal information and account details.
        </p>
      </div>

      <section className="rounded-xl border border-border bg-card p-6 sm:p-8">
        <div className="flex flex-col gap-5 sm:flex-row sm:items-center">
          <ProfileInitial className="size-16 text-lg" />

          <div className="min-w-0 flex-1">
            <h2 className="text-lg font-semibold text-foreground">
              {user.name}
            </h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Your Kinetic account
            </p>
          </div>

          {!isEditing && (
            <button
              type="button"
              onClick={() => setIsEditing(true)}
              className="inline-flex items-center justify-center gap-2 rounded-lg border border-border px-4 py-2 text-sm font-medium text-foreground transition-colors hover:bg-muted"
            >
              <Pencil size={15} />
              Edit Profile
            </button>
          )}
        </div>

        <div className="my-7 border-t border-border" />

        {isEditing ? (
          <div className="max-w-lg">
            <h3 className="mb-5 text-base font-semibold text-foreground">
              Edit personal information
            </h3>

            <ProfileForm onCancel={() => setIsEditing(false)} />
          </div>
        ) : (
          <div className="grid gap-6 sm:grid-cols-2">
            <div>
              <div className="mb-2 flex items-center gap-2 text-sm text-muted-foreground">
                <UserRound size={16} />
                Full name
              </div>
              <p className="text-sm font-medium text-foreground">{user.name}</p>
            </div>

            <div>
              <div className="mb-2 flex items-center gap-2 text-sm text-muted-foreground">
                <Phone size={16} />
                Phone number
              </div>
              <p className="text-sm font-medium text-foreground">
                {user.phone}
              </p>
            </div>
          </div>
        )}
      </section>
    </div>
  );
};

export default ProfilePage;
