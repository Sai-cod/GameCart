
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface CustomerRegisterRequest {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface CustomerLoginRequest {
  email: string;
  password: string;
  rememberMe: boolean;
}

export interface CustomerAuthResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  customerId: string;
  fullName: string;
  email: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5019/api/auth/customer';

  private readonly tokenKey = 'customerToken';
  private readonly customerKey = 'customer';

  // Customer Registration
  register(request: CustomerRegisterRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.apiUrl}/register`,
      request
    );
  }

  // Customer Login
  login(request: CustomerLoginRequest): Observable<CustomerAuthResponse> {
    return this.http.post<CustomerAuthResponse>(
      `${this.apiUrl}/login`,
      request
    ).pipe(
      tap(response => {
        localStorage.setItem(this.tokenKey, response.accessToken);

        localStorage.setItem(
          this.customerKey,
          JSON.stringify({
            customerId: response.customerId,
            fullName: response.fullName,
            email: response.email,
            role: response.role
          })
        );
      })
    );
  }

  // Get Stored Token
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  // Get Logged-in Customer
  getCustomer(): {
    customerId: string;
    fullName: string;
    email: string;
    role: string;
  } | null {
    const customer = localStorage.getItem(this.customerKey);

    return customer ? JSON.parse(customer) : null;
  }

  // Check Login Status
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  // Customer Logout
  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.customerKey);
  }
}
