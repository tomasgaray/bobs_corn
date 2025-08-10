import { createContext, useState, type ReactNode } from 'react';
import type { ClientContextType } from '../interfaces/client-context-type';
import type { Client } from '../interfaces/client';

let localStorageClient = localStorage.getItem('client') != null ? JSON.parse(localStorage.getItem('client')?? ""): null;

export const ClientContext = createContext<ClientContextType | undefined>(undefined);

export const ClientProvider = ({ children }: { children: ReactNode }) => {
  const [client, setClient] = useState<Client | null>(localStorageClient);
  const [loggedIn, setloggedIn] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);

  const logout = () => {
    localStorage.removeItem("client");
    setClient(null)
  };

  async function signup(email:string) {
      setLoading(true);
      const response = await fetch(`/api/client/signup?email=${email}`);
      if (response.ok) {
          const data = await response.json();
          localStorage.setItem("client", JSON.stringify(data));
          setClient(data);
          setloggedIn(true);
      }      
      setLoading(false);
  }

  return (
    <ClientContext.Provider value={{ client, signup: signup, logout, loggedIn : loggedIn, loading: loading }}>
      {children}
    </ClientContext.Provider>
  );
};
