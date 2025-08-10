import type { Client } from "./client";

export interface ClientContextType {
  client: Client | null;
  loggedIn: boolean;
  loading: boolean;
  signup: (email:string) => void;
  logout: () => void;
};