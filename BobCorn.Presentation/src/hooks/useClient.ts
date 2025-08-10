import { useContext } from "react";
import { ClientContext } from "../contexts/clientContext";

export const useClient = () => {
  const context = useContext(ClientContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
};