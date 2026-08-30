import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { Listing } from '../../classes/listing';
import { ListingFilters } from '../../classes/listing-filters';


@Injectable({
  providedIn: 'root'
})
export class HostingListingService {
  private url = 'https://localhost:7162/HostingListing';

  private listingsSubject = signal<Listing[]>([]);
  public listings = this.listingsSubject.asReadonly();

  private http = inject(HttpClient)

  setListings(listings: Listing[]): void {
    this.listingsSubject.set(listings);
  }

  getListing(id: number): Observable<Listing> {
    console.log("entered getListing :" + id);
    return this.http.get<Listing>(`${this.url}/${id}`);
  }

  getListings(): Observable<Listing[]> {
    return this.http.get<Listing[]>(this.url);
  }
  getCities(id?: number): Observable<string[]> {
    console.log("at getCities");
    let params = new HttpParams();
    if (id !== undefined && id !== null) {
      params = params.set('id', id.toString());
    }
    return this.http.get<string[]>(`${this.url}/cities`, { params });
  }
  createListing(listing: Listing): Observable<Listing> {
    return this.http.post<Listing>(this.url, listing);
  }

  delete(id: number): Observable<void> {
    console.log("entered delete with id:", id);
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getByUserId(id: number): Observable<Listing[]> {

    return this.http.get<Listing[]>(`${this.url}/user/${id}`);
  }

  searchListings(filters: ListingFilters): Observable<Listing[]> {
    let params = new HttpParams();
    (Object.keys(filters) as Array<keyof ListingFilters>).forEach(key => {
      if (filters[key] !== null && filters[key] !== undefined && filters[key] !== '') {
        params = params.set(key, filters[key]!.toString());
      }
    });

    return this.http.get<Listing[]>(`${this.url}/search`, { params });
  }
  updateListing(listing: Listing): Observable<void> {
    return this.http.put<void>(this.url, listing);
  }


}
