import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Listing } from '../../classes/listing';

export interface ConversationTurn {
  role: string;
  text: string;
}

export interface SmartSearchResponse {
  reply: string;
  listings: Listing[];
  inputTokens: number;
  outputTokens: number;
}

@Injectable({
  providedIn: 'root',
})
export class AiSearchService {
  private url = 'https://localhost:7162/api/AiSearch/search';
  private http = inject(HttpClient);

  private historySignal = signal<ConversationTurn[]>([]);
  history = this.historySignal.asReadonly();

  search(sentence: string): Observable<SmartSearchResponse> {
    return this.http.post<SmartSearchResponse>(this.url, {
      sentence,
      history: this.historySignal(),
    });
  }

  addToHistory(role: string, text: string): void {
    this.historySignal.update(h => [...h, { role, text }]);
  }

  clearHistory(): void {
    this.historySignal.set([]);
  }
}
