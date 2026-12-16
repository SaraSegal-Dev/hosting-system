import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, inject, signal } from '@angular/core';
import { HostingListingService } from '../../../services/listing_serv/hosting-listing';
import { FormsModule } from '@angular/forms';
import { ListingFilters } from '../../../classes/listing-filters';
import { Router } from '@angular/router'
import { AuthService } from '../../../services/auth_serv/auth-service';
import { AiSearchService } from '../../../services/ai-search/ai-search.service';

@Component({
  selector: 'app-listing-list',
  imports: [DatePipe, FormsModule],
  templateUrl: './listing-list.html',
  styleUrl: './listing-list.css',
})
export class ListingList {

  searchMode = signal<'regular' | 'smart'>('regular');

  // regular search
  showFilters: boolean = false;
  filters: ListingFilters = {};
  error: string = "";
  filter: ListingFilters = {}
  cities: Array<string> = []

  // smart search
  aiSentence = '';
  aiReply = signal('');
  aiLoading = signal(false);
  aiError = signal('');

  listingService = inject(HostingListingService);
  authService = inject(AuthService);
  aiSearchService = inject(AiSearchService);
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

  setMode(mode: 'regular' | 'smart'): void {
    this.searchMode.set(mode);
    this.error = '';
    this.aiReply.set('');
    this.aiError.set('');
    if (mode === 'regular') {
      this.listingService.getListings().subscribe({
        next: listings => this.listingService.setListings(listings),
        error: () => { this.error = "שגיאה בטעינה"; }
      });
    } else {
      this.listingService.setListings([]);
    }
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
    this.listingService.searchListings(this.filters).subscribe({
      next: (listings) => {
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

  onAiSearch(): void {
    if (!this.aiSentence.trim()) return;
    this.aiLoading.set(true);
    this.aiError.set('');
    this.aiReply.set('');

    this.aiSearchService.search(this.aiSentence).subscribe({
      next: res => {
        this.aiLoading.set(false);
        this.aiReply.set(res.reply);
        this.listingService.setListings(res.listings);
        this.aiSearchService.addToHistory('user', this.aiSentence);
        this.aiSearchService.addToHistory('model', res.reply);
      },
      error: () => {
        this.aiLoading.set(false);
        this.aiError.set('אירעה שגיאה בחיפוש. אנא נסה שוב מאוחר יותר.');
      },
    });
  }

  clearAiConversation(): void {
    this.aiSearchService.clearHistory();
    this.aiSentence = '';
    this.aiReply.set('');
    this.aiError.set('');
    this.listingService.setListings([]);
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
