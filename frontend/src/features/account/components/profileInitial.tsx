import { useAuth } from "@/features/auth/context/AuthContext";

type ProfileInitialProps = {
  className?: string;
};

export const ProfileInitial = ({ className = "" }: ProfileInitialProps) => {
  const { user } = useAuth();
  const profileInitials =
    user?.name
      ?.split(" ")
      .filter(Boolean)
      .map((part) => part[0])
      .slice(0, 2)
      .join("")
      .toUpperCase() || "U";
  return (
    <div
      aria-label={`${user?.name || "User"} profile initials`}
      className={`flex shrink-0 items-center justify-center rounded-full bg-surface-container font-semibold text-primary ring-1 ring-inset ring-primary/10 ${className}`}
    >
      {profileInitials}
    </div>
  );
};
