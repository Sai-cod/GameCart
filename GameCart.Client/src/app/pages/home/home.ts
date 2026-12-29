
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { GameService } from '../../services/game';
import { Game } from '../../models/game';

@Component({
  selector: 'app-home',
  imports: [CommonModule, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {

  private gameService = inject(GameService);
  private cdr = inject(ChangeDetectorRef);

  games: Game[] = [];

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    console.log('Home component initialized');
    this.loadGames();
  }

  onImageError(url: string | null): void {
    console.error('Failed to load game image:', url);
  }

  loadGames(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.gameService.getGames().subscribe({

      next: (response) => {

        console.log('API Response:', response);

        this.games = response.data;

        this.isLoading = false;

        // Notify Angular that the component needs updating
        this.cdr.markForCheck();

        console.log('Loading:', this.isLoading);
        console.log('Games count:', this.games.length);

      },

      error: (error) => {

        console.error('Error fetching games:', error);

        this.errorMessage =
          'Unable to load games. Please try again.';

        this.isLoading = false;

        this.cdr.markForCheck();

      }

    });
  }
}
