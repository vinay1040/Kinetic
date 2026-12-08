import { Loader } from "@/components/shared/Loader";
import { useAuth } from "@/features/auth/context/AuthContext";
import { Navigate, Outlet } from "react-router";

export const GuestRoute = () => {
  const { user, isAuthenticated, isLoading } = useAuth();
  if (isLoading) {
    return <Loader label="loading..."/>
  }
  if (isAuthenticated && user) {
    return (
      <Navigate
        to={user.role === "admin" ? "/admin" : "/"}
        replace={true}
      ></Navigate>
    );
  }
  return <Outlet />;
};