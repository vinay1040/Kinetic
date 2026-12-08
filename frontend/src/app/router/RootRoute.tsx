import { Loader } from "@/components/shared/Loader";
import { useAuth } from "@/features/auth/context/AuthContext";
import Home from "@/pages/Home";
import { Navigate } from "react-router";

export const RootRoute = () => {
  const { user, isAuthenticated, isLoading } = useAuth();
  if (isLoading) {
    return <Loader/>;
  }
  if (isAuthenticated && user?.role === "admin") {
    return <Navigate to={"/admin"} replace />;
  }
  return <Home />;
};