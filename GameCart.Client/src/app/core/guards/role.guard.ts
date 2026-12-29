
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { catchError, map, of } from 'rxjs';

export const adminGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // Clear existing authentication data.
  // A fresh Windows Authentication request is required.
  authService.logout();

  // Authenticate again using Windows Authentication.
  return authService.login().pipe(
    map(response => {
      if (response.role === 'Admin') {
        return true;
      }

      // Customer is not allowed into Admin Dashboard.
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
