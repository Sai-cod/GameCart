
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  username: string;
  role: 'Admin' | 'Customer';
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5019/api/auth';

  private readonly tokenKey = 'gamecart_access_token';
  private readonly userKey = 'gamecart_user';
  private readonly roleKey = 'gamecart_role';

  // Authenticate using Windows Authentication
  login(): Observable<AuthResponse> {

    return this.http.get<AuthResponse>(
      `${this.apiUrl}/windows-token`,
      {
        withCredentials: true
      }
    ).pipe(
      tap(response => {
        localStorage.setItem(
          this.tokenKey,
          response.accessToken
        );

        localStorage.setItem(
          this.userKey,
          response.username
        );

        localStorage.setItem(
          this.roleKey,
          response.role
        );
      })
    );
  }

  // Get stored JWT token
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  // Get logged-in username
  getUsername(): string | null {
    return localStorage.getItem(this.userKey);
  }

  // Get logged-in user's role
  getRole(): string | null {
    return localStorage.getItem(this.roleKey);
  }

  // Check whether a token exists
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  // Check whether user is Admin
  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  // Clear local authentication data
  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    localStorage.removeItem(this.roleKey);
  }
}
