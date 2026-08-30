import { Component, OnInit, inject } from '@angular/core'; // 1. ייבוא inject
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Booking } from '../../../classes/booking';
import { BookingService } from '../../../services/booking-serv/booking-service';


@Component({
  selector: 'app-create-booking',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './create-booking.html',
  styleUrl: './create-booking.css',
})
export class CreateBooking implements OnInit {
  
  
  private route = inject(ActivatedRoute);
  private bookingService = inject(BookingService);
  private router = inject(Router);

  booking: Booking = {
    id: 0,
    listingId: 0,
    initiatorId: 0,
    note: '',
    status: 0,
    createdAt: new Date()
  };

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
    const listingId = params.get('listingId');
    const initiatorId = params.get('initiatorId');
    const listing = params.get('listing');

    if (listingId && initiatorId&&listing) {
      this.booking.listingId = Number(listingId);
      this.booking.initiatorId = Number(initiatorId);
      this.booking.listing = Number(listing);
    }
  });
  }

  onSubmit(): void {
    console.log(this.booking);
    this.bookingService.createBooking(this.booking).subscribe({
      next: () => {
        alert('הזמנה נוצרה בהצלחה!');
        this.router.navigate(['/personalArea']);
      },
      error: (err) => {
        console.error('שגיאה ביצירת הזמנה:', err);
        alert('אירעה שגיאה ביצירת ההזמנה.');
      }
    });
  }
}