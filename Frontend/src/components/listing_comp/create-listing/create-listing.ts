import { Component, inject, ViewChild, ElementRef, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Listing } from '../../../classes/listing';
import { HostingListingService } from '../../../services/listing_serv/hosting-listing';
import { GoogleMapsModule } from '@angular/google-maps';
import { UserService } from '../../../services/user_serv/userService';
import { AuthService } from '../../../services/auth_serv/auth-service';
import { Router } from '@angular/router';
@Component({
  selector: 'app-create-listing',
  imports: [FormsModule, GoogleMapsModule],
  templateUrl: './create-listing.html',
  styleUrl: './create-listing.css',
})
export class CreateListing {



  authService = inject(AuthService);
  listingService = inject(HostingListingService);
  cdr = inject(ChangeDetectorRef);
  router = inject(Router);
  listing: Listing = {
    date: new Date(),
    name: '',
    telephone: '',
    email: '',
    latitude: 0,
    longitude: 0,
    fullAddress: '',
    guestCount: 0,
    targetType: 0,
    status: 1,
    hostingSector: 0,
    listing: 0,
    description: '',
    userId: 0
  };
  private _addressInput!: ElementRef;

  @ViewChild('addressInput') set addressInput(content: ElementRef) {
    if (content) {
      this._addressInput = content;
      this.initAutocomplete();
    }
  }

  initAutocomplete() {
    if (!this._addressInput || !this._addressInput.nativeElement) return;

    const autocomplete = new google.maps.places.Autocomplete(this._addressInput.nativeElement, {
      types: ['address'],
      componentRestrictions: { country: 'IL' }
    });

    autocomplete.addListener('place_changed', () => {
      const place = autocomplete.getPlace();
      if (place.formatted_address) {
        this.listing.fullAddress = place.formatted_address;

        const cityComponent = place.address_components?.find(component =>
          component.types.includes('locality') ||
          component.types.includes('sublocality')
        );

        if (cityComponent) {
          this.listing.city = cityComponent.long_name;
        }

        if (place.geometry?.location) {
          this.listing.latitude = place.geometry.location.lat();
          this.listing.longitude = place.geometry.location.lng();
        }
        this.cdr.detectChanges();
      }
    });
  }

  ngOnInit() {
    const loggedInUser = this.authService.currentUser();
    if (!loggedInUser) {
      alert('עליך להיות מחובר למערכת כדי לפרסם מודעה!');
      this.router.navigate(['/signIn']);
      return;
    }
    this.listing.userId = loggedInUser.id!;
  }
  onSubmit() {
    this.listingService.createListing(this.listing).subscribe({
      next: (response) => {
        console.log('אירוח נוצר בהצלחה:', response);
        alert('אירוח נוצר בהצלחה')
        this.router.navigate(['/listingList']);
      },
      error: (err) => {
        console.error('שגיאה ביצירת אירוח:', err);
        alert('שגיאה ביצירת אירוח')
      }
    });
  }
  get minDate(): string {
    const now = new Date();
    const offset = now.getTimezoneOffset();
    const localDate = new Date(now.getTime() - (offset * 60 * 1000));
    return localDate.toISOString().split('T')[0];
  }
}
