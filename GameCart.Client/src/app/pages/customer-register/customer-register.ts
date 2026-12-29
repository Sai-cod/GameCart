
import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import {
  AuthService,
  CustomerRegisterRequest
} from '../../services/auth';

@Component({
  selector: 'app-customer-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './customer-register.html',
  styleUrl: './customer-register.css'
})
export class CustomerRegister {

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  form: CustomerRegisterRequest = {
    fullName: '',
    email: '',
    password: '',
    confirmPassword: ''
  };

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  register(): void {

    this.errorMessage = '';
    this.successMessage = '';

    if (!this.form.fullName.trim()) {
      this.errorMessage = 'Please enter your full name.';
      return;
    }

    if (!this.form.email.trim()) {
      this.errorMessage = 'Please enter your email.';
      return;
    }

    if (this.form.password.length < 8) {
      this.errorMessage = 'Password must contain at least 8 characters.';
      return;
    }

    if (this.form.password !== this.form.confirmPassword) {
      this.errorMessage = 'Passwords do not match.';
      return;
    }

    this.isLoading = true;

    this.authService.register({
      ...this.form,
      fullName: this.form.fullName.trim(),
      email: this.form.email.trim()
    }).subscribe({
      next: (response) => {
        this.successMessage = response.message;
        this.isLoading = false;

        this.cdr.markForCheck();

        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1500);
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading = false;

        if (error.status === 409) {
          this.errorMessage = 'An account with this email already exists.';
        } else if (error.error?.errors?.length) {
          this.errorMessage = error.error.errors.join(' ');
        } else if (error.error?.message) {
          this.errorMessage = error.error.message;
        } else {
          this.errorMessage = 'Registration failed. Please try again.';
        }

        this.cdr.markForCheck();
      }
    });
  }
}
