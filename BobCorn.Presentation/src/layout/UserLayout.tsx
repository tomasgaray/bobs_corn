import { Outlet} from "react-router-dom";
import Navbar from "../components/Navbar";

function UserLayout(){
  
    return (        
        <>
            <Navbar/>
            <div className="min-h-[calc(100vh-300px)] px-6 py-6 justify-center content-center flex flex-col items-center">            
              <Outlet />
            </div>
        </>
    )
}
export default UserLayout;