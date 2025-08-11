import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import './App.css';
import { ClientProvider } from './contexts/clientContext';
import WellcomeLayout from './layout/WellcomeLayout';
import WellcomePage from './pages/WellcomePage';
import PrivateRoute from './PrivateRoute';
import UserLayout from './layout/UserLayout';
import ProfilePage from './pages/ProfilePage';
import BuyItemPage from './pages/BuyItemPage';

function App() {
    return (
         <ClientProvider>
            <BrowserRouter>
                <Routes>
                    <Route path="/" element={<PrivateRoute component={<UserLayout />} />} > 
                        <Route path="/" element={<BuyItemPage/>} />
                        <Route path="/profile" element={<ProfilePage/>} />           
                        <Route path="/*" element={<Navigate state={{ from: "*" }}to="/" />} />
                    </Route>
                    <Route path="/wellcome" element={<WellcomeLayout />}> 
                        <Route path="signup" element={<WellcomePage />} />
                    </Route>
                    <Route path="/*" element={<Navigate state={{ from: "*" }}to="/" />} /> 
                </Routes>     
            </BrowserRouter>
        </ClientProvider>
    );
}

export default App;