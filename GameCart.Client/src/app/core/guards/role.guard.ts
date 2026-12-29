
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { catchError, map, of } from 'rxjs';
import { AuthService as CustomerAuthService } from '../../services/auth';

// Existing Admin Guard — unchanged
export const adminGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // Clear existing Admin authentication data.
  authService.logout();

  // Authenticate again using Windows Authentication.
  return authService.login().pipe(
    map(response => {
      if (response.role === 'Admin') {
        return true;
      }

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

// New Customer Guard
export const customerGuard: CanActivateFn = () => {
  const customerAuthService = inject(CustomerAuthService);
  const router = inject(Router);

  if (customerAuthService.isLoggedIn()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};
    