
import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import {
  AuthService,
  CustomerLoginRequest
} from '../../services/auth';

@Component({
  selector: 'app-customer-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './customer-login.html',
  styleUrl: './customer-login.css'
})
export class CustomerLogin {

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  form: CustomerLoginRequest = {
    email: '',
    password: '',
    rememberMe: false
  };

  isLoading = false;
  errorMessage = '';

  login(): void {
    this.errorMessage = '';

    if (!this.form.email.trim()) {
      this.errorMessage = 'Please enter your email address.';
      return;
    }

    if (!this.form.password) {
      this.errorMessage = 'Please enter your password.';
      return;
    }

    this.isLoading = true;

    this.authService.login({
      ...this.form,
      email: this.form.email.trim()
    }).subscribe({
      next: () => {
        this.isLoading = false;
        this.cdr.markForCheck();

        this.router.navigate(['/']);
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading = false;

        this.errorMessage =
          error.error?.message ??
          'Login failed. Please check your email and password.';

        this.cdr.markForCheck();
      }
    });
  }
}
