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
    <div>
      <div className={`flex items-center justify-center bg- rounded-full border-4 border-white bg-[#DAE2FD] font-semibold text-[#004AC6] shadow-sm ${className}`}>
        {profileInitials}
      </div>

    </div>
  );
};
