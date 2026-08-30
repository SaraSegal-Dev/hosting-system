import { ChangeDetectorRef, Component, ElementRef, EventEmitter, inject, Input, Output, ViewChild } from '@angular/core';
import { Listing } from '../../classes/listing';
import { HostingListingService } from '../../services/listing_serv/hosting-listing';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-edit-listing',
  imports: [FormsModule],
  templateUrl: './edit-listing.html',
  styleUrl: './edit-listing.css',
})
export class EditListing {
  @Input() listing!: Listing;
  @Output() saveSuccess = new EventEmitter<Listing>();
  @Output() cancel = new EventEmitter<void>();


  localListing!: Listing;
  private service = inject(HostingListingService);
  private cdr = inject(ChangeDetectorRef);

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
        // השתמשי ב-localListing במקום ב-listing
        this.localListing.fullAddress = place.formatted_address;

        const cityComponent = place.address_components?.find(component =>
          component.types.includes('locality') ||
          component.types.includes('sublocality')
        );

        if (cityComponent) {
          this.localListing.city = cityComponent.long_name;
        }

        if (place.geometry?.location) {
          this.localListing.latitude = place.geometry.location.lat();
          this.localListing.longitude = place.geometry.location.lng();
        }
        this.cdr.detectChanges();
      }
    });
  }
  ngOnInit() {
    this.localListing = { ...this.listing };
  }

  save() {
    this.service.updateListing(this.localListing).subscribe({
      next: () => this.saveSuccess.emit(this.localListing),
      error: () => alert("שגיאה בעדכון")
    });
  }
}
