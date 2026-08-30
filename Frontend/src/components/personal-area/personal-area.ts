import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';

// Services
import { AuthService } from '../../services/auth_serv/auth-service';
import { HostingListingService } from '../../services/listing_serv/hosting-listing';

// Classes
import { ListingFilters } from '../../classes/listing-filters';
import { BookingService } from '../../services/booking-serv/booking-service';
import { Booking } from '../../classes/booking';


@Component({
  selector: 'app-personal-area',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './personal-area.html',
  styleUrl: './personal-area.css',
})
export class PersonalArea implements OnInit {

  listingService = inject(HostingListingService);
  bookingService = inject(BookingService);
  authService = inject(AuthService);
  router = inject(Router);
  cdr = inject(ChangeDetectorRef);
  selectedStatus: number | null = null;
  activityMode: 'sent' | 'received' = 'received';
  viewMode: 'listings' | 'activity' = 'listings';
  cities: string[] = [];
  error: string = "";
  filters: ListingFilters = {};

  mySentInteractions: Booking[] = [];
  myReceivedInteractions: Booking[] = [];

  ngOnInit() {
    this.loadListingsData();
    this.loadActivityData();
    this.loadCities();
  }


  loadListingsData() {
    const user = this.authService.currentUser();
    if (user?.id) {
      this.listingService.getByUserId(user.id).subscribe({
        next: (listings) => this.listingService.setListings(listings),
        error: (err) => console.error('שגיאה בטעינת האירוחים:', err)
      });
    }
  }

  loadCities() {
    this.listingService.getCities(this.authService.currentUser()?.id).subscribe({
      next: (cities) => this.cities = cities,
      error: (err) => console.error(err)
    });
  }

  onSearch() {
    this.error = "";
    this.filters.userId = this.authService.currentUser()?.id;
    this.listingService.searchListings(this.filters).subscribe({
      next: (listings) => {
        this.listingService.setListings(listings);
        if (this.listingService.listings().length == 0)
          this.error = "לא נמצאו אירוחים תואמים לחיפוש שלך";
      },
      error: (err) => console.error(err)
    });
  }

  resetFilters() {
    this.filters = {};
    this.onSearch();
  }


  loadActivityData() {
    const userId = this.authService.currentUser()?.id;
    if (!userId) return;


    this.bookingService.getBookingsAsInitiator(userId, this.selectedStatus ?? undefined)
      .subscribe(data => {
        this.mySentInteractions = data
        console.log("נתונים שהתקבלו מהשרת:", data);
      }
      );

    this.bookingService.getBookingsAsOwner(userId, this.selectedStatus ?? undefined)
      .subscribe(data => this.myReceivedInteractions = data);
  }

  updateStatus(booking: Booking, status: number) {
  this.bookingService.updateStatus({ ...booking, status: status }).subscribe({
    next: () => {
      const userId = this.authService.currentUser()?.id;
      if (!userId) return;

      forkJoin({
        sent: this.bookingService.getBookingsAsInitiator(userId),
        received: this.bookingService.getBookingsAsOwner(userId)
      }).subscribe(results => {
        this.mySentInteractions = results.sent;
        this.myReceivedInteractions = results.received;
        this.cdr.detectChanges();
      });
      this.loadListingsData();
    },
    error: (err) => console.error('שגיאה בעדכון:', err)
  });
}

  goToDetails(id: number) {
    this.router.navigate([`/listingDetail/${id}`]);
  }


  delete(id: number | undefined) {
    if (!id) {
      console.error("לא ניתן למחוק: ID חסר");
      return;
    }
    if (confirm("האם את בטוחה שברצונך למחוק את הבקשה?")) {
      this.bookingService.deleteBooking(id).subscribe({
        next: () => {
          this.mySentInteractions = this.mySentInteractions.filter(item => item.id !== id);
          alert("הבקשה נמחקה בהצלחה");
          this.loadActivityData();
        },
        error: (err) => {
          console.error('שגיאה במחיקה:', err);
          alert("אירעה שגיאה בעת המחיקה, אנא נסי שנית.");
        }
      });
    }
  }
  get minDate(): string {
    const now = new Date();
    const offset = now.getTimezoneOffset();
    const localDate = new Date(now.getTime() - (offset * 60 * 1000));
    return localDate.toISOString().split('T')[0];
  }

}