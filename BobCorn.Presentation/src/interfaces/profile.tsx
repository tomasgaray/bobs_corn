import type { ProfilePurchaseLine } from "./profile-purchase-line";

export interface Profile{
    clientId:string;
    email:string;
    lines: ProfilePurchaseLine[];
}