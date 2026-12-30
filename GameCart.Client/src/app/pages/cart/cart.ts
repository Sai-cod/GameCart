import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { CartService } from '../../services/cart';
import { CartItem } from '../../models/cart';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {

  private readonly cartService = inject(CartService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  cartItems: CartItem[] = [];

  isLoading = true;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }

    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (items) => {
        this.cartItems = items;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error loading cart:', error);

        this.errorMessage =
          'Unable to load your cart. Please try again.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  updateQuantity(item: CartItem, quantity: number): void {
    if (quantity < 1 || quantity > 10) {
      return;
    }

    this.cartService.updateQuantity(item.id, quantity).subscribe({
      next: (updatedItem) => {
        const index = this.cartItems.findIndex(
          cartItem => cartItem.id === updatedItem.id
        );

        if (index !== -1) {
          this.cartItems[index] = updatedItem;
        }

        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error updating quantity:', error);
        this.errorMessage = 'Unable to update quantity.';
        this.cdr.markForCheck();
      }
    });
  }

  removeItem(item: CartItem): void {
    const confirmed = confirm(
      `Remove ${item.gameName} from your cart?`
    );

    if (!confirmed) {
      return;
    }

    this.cartService.removeItem(item.id).subscribe({
      next: () => {
        this.cartItems = this.cartItems.filter(
          cartItem => cartItem.id !== item.id
        );

        this.successMessage = 'Game removed from your cart.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error removing cart item:', error);
        this.errorMessage = 'Unable to remove this game.';
        this.cdr.markForCheck();
      }
    });
  }

  get cartTotal(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.totalPrice,
      0
    );
  }

  continueShopping(): void {
    this.router.navigate(['/']);
  }
} 