import { useAuth } from "@/features/auth/context/AuthContext";
import { getWishlist } from "@/Services/wishlistService";
import { useQuery } from "@tanstack/react-query";

export const useWishlist = () => {
  const { isAuthenticated } = useAuth();
  return useQuery({
    queryKey: ["wishlist"],
    queryFn: getWishlist,
    enabled: isAuthenticated,
  });
};