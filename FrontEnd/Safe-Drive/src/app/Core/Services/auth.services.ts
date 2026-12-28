import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { AuthResponse, LoginRequest } from '../../Models/LoginRequest';
import { Router } from '@angular/router';
import{jwtDecode}from'jwt-decode';




@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private readonly baseUrl= `${environment.apiUrl}/auth`;
  private session=signal<AuthResponse|null>(typeof window!='undefined'?JSON.parse
    (localStorage.getItem('session')??'null'):null);
  readonly currentsession=this.session.asReadonly();
  private router=inject(Router);

  login(body:LoginRequest) {
  return this.http.post<AuthResponse>(`${this.baseUrl}/login`, body)
  .pipe(tap((res:AuthResponse)=>{
    this.session.set(res);
    localStorage.setItem('session',JSON.stringify(res))
  })) ;
  }
isLoggedIn(){
  const value=this.session();
 return !!value&&Date.parse(value.expiresA)>Date.now();
  
}
getToken():string|null{
  return this.isLoggedIn()?this.session()!.token:null;
}


logout():void{
  this.session.set(null);
  localStorage.removeItem('session');
  this.router.navigate(['/login']);

}
payload=computed(()=>{
const token=this.session()?.token;
if (!token) return null;
try{
  return jwtDecode<Record<string,unknown>>(token);
} catch {
  return null;
}
})
role=computed(()=>this.payload()?.['role']);

isAdmin=computed(()=>this.role()=='Admin');//true or false
isDriver=computed(()=> this.role()=='Driver');
isManager=computed(()=>this.role()=='SafetyManager')
}