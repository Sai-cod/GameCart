
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';

import { AuthService } from '../services/auth.service';
import { AuthService as CustomerAuthService } from '../../services/auth';

// Admin Authentication Guard
export const adminGuard: CanActivateFn = () => {

  const authService = inject(AuthService);
  const router = inject(Router);

  // Clear previous Admin authentication data.
  // A fresh Windows authentication is required on every Admin entry.
  authService.logout();

  // Authenticate using Windows Authentication.
  return authService.login().pipe(

    map(response => {

      if (response.role === 'Admin') {
        return true;
      }

      // Deny access to non-admin users.
      authService.logout();

      return router.createUrlTree(['/']);
    }),

    catchError(error => {

      console.error('Windows Authentication failed:', error);

      authService.logout();

      return of(router.createUrlTree(['/']));
    })
  );
};


// Customer Authentication Guard
export const customerGuard: CanActivateFn = () => {

  const customerAuthService = inject(CustomerAuthService);
  const router = inject(Router);

  // Check whether Customer is logged in.
  if (customerAuthService.isLoggedIn()) {
    return true;
  }

  // Redirect unauthenticated Customer to Login.
  return router.createUrlTree(['/login']);
};
