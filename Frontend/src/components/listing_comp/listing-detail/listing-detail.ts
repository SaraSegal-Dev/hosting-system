import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Listing } from '../../../classes/listing';
import { HostingListingService } from '../../../services/listing_serv/hosting-listing';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../services/auth_serv/auth-service';
import { EditListing } from '../../edit-listing/edit-listing';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-listing-detail',
  imports: [DatePipe, RouterModule,EditListing],
  templateUrl: './listing-detail.html',
  styleUrl: './listing-detail.css',
})
export class ListingDetail {
  showContactDetails = false
  isEditing = false;
  currentUserId?: number;
  private route = inject(ActivatedRoute);
  private listingService = inject(HostingListingService);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);
  private router=inject(Router);
  listing?: Listing
  ngOnInit() {
    const user = this.authService.currentUser()
    if (user)
      this.currentUserId = user.id
    this.route.params.subscribe(params => {
      const id = params['id'];
      if (id) {
        this.listingService.getListing(id).subscribe({
          next: (listing) => {
            console.log("Listing received from server:", listing);
            this.listing = listing;
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error("Error fetching listing:", err);
          }
        });
      }
    });
  }
  delete() {
  const id = this.listing?.id;
  if (id) {
    console.log("entered delete with id:", id);
  
    this.listingService.delete(id).subscribe({
      next: () => {
        alert("המודעה נמחקה בהצלחה");
        this.router.navigate(['/personalArea']);

      },
      error: (err) => {
        console.error("שגיאה במחיקה:", err);
        alert("ארעה שגיאה במחיקה, אנא נסה שנית");
      }
    });
  }
}
  changeStatus() {
    const newStatus = (this.listing?.status === 1) ? 3 : 1;
    if (this.listing) {
      this.listing.status = newStatus;
    }

    this.listingService.updateListing(this.listing!).subscribe({
      next: () => {
        alert("סטטוס שונה בהצלחה ")
      },
      error: (err) => {
        console.error("שגיאה בשינוי סטטוס :", err);
        alert("שגיאה בשינוי סטטוס. אנא נסו שוב מאוחר יותר.");
      }
    })
  }
  onUpdateSuccess(updatedListing: Listing) {
    this.listing = updatedListing;
    this.isEditing = false;       
    alert("העדכון הצליח!");
  }
}
