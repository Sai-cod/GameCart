import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  CartItem,
  AddToCartRequest
} from '../models/cart';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5019/api/cart';

  // Get customer's cart
  getCart(): Observable<CartItem[]> {
    return this.http.get<CartItem[]>(this.apiUrl);
  }

  // Add game to cart
  addToCart(request: AddToCartRequest): Observable<CartItem> {
    return this.http.post<CartItem>(this.apiUrl, request);
  }

  // Update cart item quantity
  updateQuantity(
    cartItemId: number,
    quantity: number
  ): Observable<CartItem> {
    return this.http.put<CartItem>(
      `${this.apiUrl}/${cartItemId}`,
      quantity
    );
  }

  // Remove item from cart
  removeItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${cartItemId}`
    );
  }
}