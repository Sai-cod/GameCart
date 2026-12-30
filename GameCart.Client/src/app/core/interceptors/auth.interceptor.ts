
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);

  // Windows Authentication endpoint must not receive a JWT.
  if (req.url.includes('/api/auth/windows-token')) {
    return next(req);
  }

  // Customer login and registration are public endpoints.
  if (req.url.includes('/api/auth/customer/')) {
    return next(req);
  }

  const customerToken = localStorage.getItem('customerToken');
  const adminToken = authService.getToken();

  let token: string | null = null;

  // Cart APIs must use the Customer JWT.
  if (req.url.includes('/api/cart')) {
    token = customerToken;
  }
  // All other protected APIs use the Admin JWT.
  else {
    token = adminToken;
  }

  // Attach the appropriate JWT.
  if (token) {
    const authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(authReq);
  }

  return next(req);
};
