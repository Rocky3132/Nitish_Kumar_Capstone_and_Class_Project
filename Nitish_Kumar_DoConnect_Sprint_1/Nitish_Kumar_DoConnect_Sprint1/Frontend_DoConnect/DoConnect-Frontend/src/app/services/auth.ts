import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class Auth {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7019/api/User'; 

  
  isLoggedIn = signal<boolean>(!!localStorage.getItem('token'));
  userName = signal<string | null>(localStorage.getItem('username'));
  userRole = signal<string | null>(localStorage.getItem('role'));
login(credentials: any): Observable<any> {
  return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
    tap((res: any) => {
       
      const token = res.Token || res.token;
      const userRole = res.Role || res.role;
      const userName = res.Username || res.username;

      if (token) {
        localStorage.setItem('token', token);
        localStorage.setItem('role', userRole);
        localStorage.setItem('username', userName);

        
        this.isLoggedIn.set(true);
        this.userRole.set(userRole);
        this.userName.set(userName);
      }
    })
  );
}
  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData);
  }

  logout() {
    localStorage.clear();
    this.isLoggedIn.set(false);
    this.userName.set(null);
    this.userRole.set(null);
  }
}