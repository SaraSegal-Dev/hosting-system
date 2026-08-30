import { Injectable, signal } from '@angular/core';
import { User } from '../../classes/user';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  
  
  private _currentUser = signal<User | null>(
    JSON.parse(localStorage.getItem('currentUser') || 'null')
  );

  public currentUser = this._currentUser.asReadonly();

  setCurrentUser(user: User) {
    localStorage.setItem('currentUser', JSON.stringify(user));
    this._currentUser.set(user);
  }

  logout() {
    localStorage.removeItem('currentUser');
    this._currentUser.set(null);
  }
}