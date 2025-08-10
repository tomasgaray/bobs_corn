import { useEffect } from 'react';
import { Outlet } from 'react-router-dom';
import { useClient } from '../hooks/clientAuth';

function WellcomeLayout(){
    const { logout } = useClient();

    useEffect(() => { 
       logout(); 
    }, []);
  
    return(
        <div className="min-h-[calc(100vh-300px)] px-6 py-6 justify-center content-center flex flex-col items-center">            
              <Outlet />
        </div>
    )
}

export default WellcomeLayout;