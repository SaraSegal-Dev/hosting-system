import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { HostingListingService } from '../../../services/listing_serv/hosting-listing';
import { FormsModule } from '@angular/forms';
import { ListingFilters } from '../../../classes/listing-filters';
import { Router } from '@angular/router'
import { AuthService } from '../../../services/auth_serv/auth-service';

@Component({
  selector: 'app-listing-list',
  imports: [DatePipe, FormsModule],
  templateUrl: './listing-list.html',
  styleUrl: './listing-list.css',
})
export class ListingList {

  showFilters: boolean = false;
  filters: ListingFilters = {};
  error: string = "";
  filter: ListingFilters = {}
  cities: Array<string> = []
  listingService = inject(HostingListingService);
  authService = inject(AuthService);
  cdr = inject(ChangeDetectorRef);
  router = inject(Router)
  ngOnInit(): void {
    this.listingService.getListings().subscribe({

      next: (listings) => {
        this.listingService.setListings(listings);
      },
      error: (err) => {
        console.error(err);
        this.error = "שגיאה בטעינה";
      }
    });
    this.listingService.getCities().subscribe({
      next: (cities) => {
        this.cities = cities;
      },
      error: (err) => {
        console.error(err);
        this.error = "שגיאה בטעינת ערים";
      }
    })
  }
  onSearch() {
    const selectedDate = new Date(this.filters.date!);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    if (selectedDate < today) {
      this.error = "לא ניתן לבחור תאריך שעבר!";
      return;
    }
    this.error = "";
    console.log('Sending filters:', this.filters);
    this.listingService.searchListings(this.filters).subscribe({

      next: (listings) => {
        console.log('Sending filters:', this.filters);
        this.listingService.setListings(listings);
        if (this.listingService.listings().length == 0)
          this.error = "לא נמצאו אירוחים תואמים לחיפוש שלך";
      },
      error: (err) => {
        console.error(err);
      }
    })
  }
  resetFilters() {

    this.filters = {};
    this.listingService.getListings().subscribe({
      next: (listings) => {
        this.listingService.setListings(listings);
        this.error = "";
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        this.error = "שגיאה בטעינת הנתונים";
      }
    });
  }
  goToDetails(id: number) {
    if (!this.authService.currentUser()) {
      alert("אנא התחבר כדי לצפות בפרטי האירוח");
      this.router.navigate(['/signIn']);
      return;
    }
    this.router.navigate([`/listingDetail/${id}`]);

  }
  get minDate(): string {
    const now = new Date();
    const offset = now.getTimezoneOffset();
    const localDate = new Date(now.getTime() - (offset * 60 * 1000));
    return localDate.toISOString().split('T')[0];
  }
}
