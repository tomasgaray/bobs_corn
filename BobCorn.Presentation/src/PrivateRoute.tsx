import { Navigate, useLocation } from 'react-router-dom';
import { type ReactNode } from 'react';
import { useClient } from './hooks/clientAuth';

interface PrivateRouteProps {
    component: ReactNode;
}

const PrivateRoute = (props: PrivateRouteProps) => {
    const { client } = useClient();
    const { pathname } = useLocation();
    return (
            client? 
                props.component 
                : <Navigate to= '/wellcome/signup' replace={true} state={{ from: pathname }}/>
            );
};

export default PrivateRoute;
