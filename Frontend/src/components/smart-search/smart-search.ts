import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth_serv/auth-service';
import { AiSearchService } from '../../services/ai-search/ai-search.service';
import { Listing } from '../../classes/listing';

@Component({
  selector: 'app-smart-search',
  imports: [FormsModule, DatePipe],
  templateUrl: './smart-search.html',
  styleUrl: './smart-search.css',
})
export class SmartSearch {
  sentence = '';
  isLoading = signal(false);
  reply = signal('');
  results = signal<Listing[]>([]);
  error = signal('');

  aiSearchService = inject(AiSearchService);
  authService = inject(AuthService);
  router = inject(Router);

  onSearch(): void {
    if (!this.sentence.trim()) return;

    this.isLoading.set(true);
    this.error.set('');
    this.reply.set('');

    this.aiSearchService.search(this.sentence).subscribe({
      next: res => {
        this.isLoading.set(false);
        this.reply.set(res.reply);
        this.results.set(res.listings);
        this.aiSearchService.addToHistory('user', this.sentence);
        this.aiSearchService.addToHistory('model', res.reply);
      },
      error: () => {
        this.isLoading.set(false);
        this.error.set('אירעה שגיאה בחיפוש. אנא נסה שוב מאוחר יותר.');
      },
    });
  }

  clearConversation(): void {
    this.aiSearchService.clearHistory();
    this.sentence = '';
    this.reply.set('');
    this.results.set([]);
    this.error.set('');
  }

  goToDetails(id: number): void {
    if (!this.authService.currentUser()) {
      alert('אנא התחבר כדי לצפות בפרטי האירוח');
      this.router.navigate(['/signIn']);
      return;
    }
    this.router.navigate([`/listingDetail/${id}`]);
  }
}
