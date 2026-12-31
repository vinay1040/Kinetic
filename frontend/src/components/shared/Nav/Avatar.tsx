import { Link } from "react-router";
import { useAuth } from "@/features/auth/context/AuthContext";

export const Avatar = () => {
  const { user } = useAuth();

  const userInitials =
    user?.name
      ?.split(" ")
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part[0].toUpperCase())
      .join("") || "U";

  return (
    <Link
      to="/profile"
      aria-label="Your account"
      className="flex size-10 shrink-0 bg-slate-400 items-center justify-center rounded-full text-xs font-semibold"
    >
      {userInitials}
    </Link>
  );
};

