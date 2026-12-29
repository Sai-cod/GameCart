
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);

  // Check whether a Customer token exists
  const customerToken = localStorage.getItem('customerToken');

  // Check whether an Admin token exists
  const adminToken = authService.getToken();

  // Prefer Customer token when available
  const token = customerToken || adminToken;

  // Attach JWT only when a token exists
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
  