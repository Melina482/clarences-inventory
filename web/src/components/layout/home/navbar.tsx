import GradientText from "@/components/ui/gradient-text";
import { protectedRoutes, unprotectedRoutes } from "@/config/routes";
import { useAuth } from "@/contexts/auth.context";
import { useLocation, useNavigate } from "react-router";

const HomeNavbar: React.FC = () => {

  const location = useLocation()
  const navigate = useNavigate();
  const { clearAuth } = useAuth();
  
  const isHomeActive = location.pathname == protectedRoutes.ROOT;
  const isProfileActive = location.pathname.includes(protectedRoutes.PROFILE);

  const handleLogout = () => {
    clearAuth();
    navigate(
      `${unprotectedRoutes.ROOT + unprotectedRoutes.LOGIN}`, 
      { replace: true }
    );
  }

  return (
    <div className="pt-7 p-10 w-full flex flex-row items-center justify-between">
      <GradientText
        colors={["#c471ed", "#4079ff", "#c471ed", "#4079ff", "#c471ed"]}
        animationSpeed={8}
        showBorder={false}
        className="text-2xl"
      >
        Clarence's Inventory
      </GradientText>
      <button 
        type="button" 
        className="hidden sm:block rounded-md py-2 px-5 button-gradient cursor-pointer hover:opacity-70 duration-300"
        onClick={handleLogout}
      >
        Logout
      </button>
    </div>
  )
}

export default HomeNavbar;