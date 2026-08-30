import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { User } from '../../classes/user';
import { SigninRequest } from '../../classes/signin-request';

@Injectable({
  providedIn: 'root',
})
export class UserService {
 
private url='https://localhost:7162/Users'; 
constructor(private http:HttpClient){}

getUser(id:Number):Observable<User>{
   return this.http.get<User>(`${this.url}/${id}`);
}
createUser(user:User):Observable<User>{
   return this.http.post<User>(`${this.url}/signup`,user);
}
signin(details:SigninRequest):Observable<User>{
   return this.http.post<User>(`${this.url}/signin`,details)
}
updateUser(user:User):Observable<void>{
   return this.http.put<void>(this.url,user)
}
  
}
