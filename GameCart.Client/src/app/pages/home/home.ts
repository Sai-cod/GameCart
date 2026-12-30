
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { GameService } from '../../services/game';
import { Game } from '../../models/game';

import { AuthService as CustomerAuthService } from '../../services/auth';
import { CartService } from '../../services/cart';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {

  private gameService = inject(GameService);
  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);
  private customerAuthService = inject(CustomerAuthService);

  // Games
  games: Game[] = [];

  isLoading = true;
  errorMessage = '';

  // Search and pagination
  searchText = '';
  currentPage = 1;
  pageSize = 8;
  totalPages = 0;
  totalRecords = 0;

  // Customer authentication
  isCustomerLoggedIn = false;
  customerName = '';

  // Cart messages
  cartMessage = '';

  // Total quantity of games in cart
  cartItemCount = 0;

  // Selected game
  selectedGame: Game | null = null;

  // Selected quantity
  selectedQuantity = 1;

  // Cart loading state
  isAddingToCart = false;

  ngOnInit(): void {
    console.log('Home component initialized');

    this.checkCustomerLogin();
    this.loadGames();
  }

  // Check Customer login status
  checkCustomerLogin(): void {
    const customer = this.customerAuthService.getCustomer();

    this.isCustomerLoggedIn = this.customerAuthService.isLoggedIn();
    this.customerName = customer?.fullName ?? '';

    if (this.isCustomerLoggedIn) {
      this.loadCartCount();
    } else {
      this.cartItemCount = 0;
    }
  }

  // Load total quantity of games in cart
  loadCartCount(): void {
    if (!this.customerAuthService.isLoggedIn()) {
      this.cartItemCount = 0;
      this.cdr.markForCheck();
      return;
    }

    this.cartService.getCart().subscribe({
      next: (items) => {
        this.cartItemCount = items.reduce(
          (total, item) => total + item.quantity,
          0
        );

        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error loading cart count:', error);
        this.cartItemCount = 0;
        this.cdr.markForCheck();
      }
    });
  }

  // Customer logout
  logout(): void {
    this.customerAuthService.logout();

    this.isCustomerLoggedIn = false;
    this.customerName = '';
    this.cartMessage = '';
    this.cartItemCount = 0;

    this.cdr.markForCheck();
    this.router.navigate(['/']);
  }

  // Open cart page
  openCart(): void {
    if (!this.customerAuthService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }

    this.router.navigate(['/cart']);
  }

  // Search games
  searchGames(): void {
    this.currentPage = 1;
    this.loadGames();
  }

  // Clear search
  clearSearch(): void {
    this.searchText = '';
    this.currentPage = 1;
    this.loadGames();
  }

  // Navigate to a specific page
  goToPage(page: number): void {
    if (
      page < 1 ||
      page > this.totalPages ||
      page === this.currentPage
    ) {
      return;
    }

    this.currentPage = page;
    this.loadGames();
  }

  // Previous page
  previousPage(): void {
    this.goToPage(this.currentPage - 1);
  }

  // Next page
  nextPage(): void {
    this.goToPage(this.currentPage + 1);
  }

  // Generate page numbers
  get pageNumbers(): number[] {
    return Array.from(
      { length: this.totalPages },
      (_, index) => index + 1
    );
  }

  // Open Add to Cart modal
  handleAddToCart(game: Game, event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();

    if (!this.customerAuthService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }

    this.selectedGame = game;
    this.selectedQuantity = 1;
    this.cartMessage = '';

    this.cdr.markForCheck();
  }

  // Increase quantity
  increaseQuantity(): void {
    if (this.selectedQuantity < 10) {
      this.selectedQuantity++;
      this.cdr.markForCheck();
    }
  }

  // Decrease quantity
  decreaseQuantity(): void {
    if (this.selectedQuantity > 1) {
      this.selectedQuantity--;
      this.cdr.markForCheck();
    }
  }

  // Close Add to Cart modal
  closeCartModal(): void {
    if (this.isAddingToCart) {
      return;
    }

    this.selectedGame = null;
    this.selectedQuantity = 1;

    this.cdr.markForCheck();
  }

  // Confirm Add to Cart
  confirmAddToCart(): void {
    if (!this.selectedGame || this.isAddingToCart) {
      return;
    }

    if (!this.customerAuthService.isLoggedIn()) {
      this.closeCartModal();
      this.router.navigate(['/login']);
      return;
    }

    this.isAddingToCart = true;

    this.cartService.addToCart({
      gameId: this.selectedGame.id,
      quantity: this.selectedQuantity
    }).subscribe({
      next: (response) => {
        console.log('Game added to cart:', response);

        this.cartMessage =
          `${response.gameName} added to your cart successfully!`;

        this.selectedGame = null;
        this.selectedQuantity = 1;
        this.isAddingToCart = false;

        this.loadCartCount();
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error adding game to cart:', error);

        this.cartMessage =
          error.error?.message ||
          'Unable to add this game to your cart. Please try again.';

        this.isAddingToCart = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Handle game image errors
  onImageError(url: string | null): void {
    console.error('Failed to load game image:', url);
  }

  // Load games with search and pagination
  loadGames(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.gameService.getGames(
      this.currentPage,
      this.pageSize,
      this.searchText
    ).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        this.games = response.data;
        this.currentPage = response.page;
        this.totalPages = response.totalPages;
        this.totalRecords = response.totalRecords;

        this.isLoading = false;

        this.cdr.markForCheck();

        console.log('Games count:', this.games.length);
        console.log('Total records:', this.totalRecords);
        console.log('Total pages:', this.totalPages);
      },
      error: (error) => {
        console.error('Error fetching games:', error);

        this.games = [];
        this.totalPages = 0;
        this.totalRecords = 0;

        this.errorMessage = 'Unable to load games. Please try again.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }
}
    