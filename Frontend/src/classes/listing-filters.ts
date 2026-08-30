export interface ListingFilters {
  type?: number;
  date?: string;
  sector?: number;
  guestType?: number;
  numOfGuests?: number;
  longitude?: number;
  latitude?: number;
  distanceInKm?: number;
  city?:string;
  userId?:number;
}