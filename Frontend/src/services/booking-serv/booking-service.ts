import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Booking } from '../../classes/booking';



@Injectable({
  providedIn: 'root',
})
export class BookingService {


  private url = 'https://localhost:7162/api/Booking';

  constructor(private http: HttpClient) { }


  createBooking(resource: Booking): Observable<Booking> {
    return this.http.post<Booking>(this.url, resource);
  }

  updateStatus(resource: Booking): Observable<void> {
    console.log("entered updateStatus with status: " + status);

    return this.http.put<void>(`${this.url}/status`, resource);
  }


  deleteBooking(bookingId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${bookingId}`);
  }

  getBookingsAsInitiator(userId: number, status?: number): Observable<Booking[]> {
    let params = new HttpParams();
    if (status !== undefined && status !== null) {
      params = params.set('status', status.toString());
    }

    return this.http.get<Booking[]>(`${this.url}/initiator/${userId}`, { params });
  }

  getBookingsAsOwner(userId: number, status?: number): Observable<Booking[]> {
    let params = new HttpParams();
    if (status !== undefined && status !== null) {
      params = params.set('status', status.toString());
    }

    return this.http.get<Booking[]>(`${this.url}/owner/${userId}`, { params });
  }
}