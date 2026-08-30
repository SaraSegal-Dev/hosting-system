export interface Booking {
    id?: number;
    listingId: number;
    initiatorId: number;
    note: string;
    status: number; 
    createdAt: Date;
    date?: Date;
    fullAddress?: string;
    listing?: number;
    initiatorName?: string;
    receiverName?: string;
}