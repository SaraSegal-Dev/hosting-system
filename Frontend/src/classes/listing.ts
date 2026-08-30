export interface Listing {
    id?: number;
    date: Date;
    name?: string;
    telephone?: string;
    email?: string;
    latitude: number;
    longitude: number;
    fullAddress: string;
    city?:string;
    guestCount: number;
    targetType: number;
    status: number;
    hostingSector: number;
    listing: number;
    description?: string;
    userId: number;
}