
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import { GameService } from '../../services/game';
import { Game } from '../../models/game';

@Component({
  selector: 'app-home',
  imports: [CommonModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {

  private gameService = inject(GameService);

  games: Game[] = [];

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    this.gameService.getGames().subscribe({
      next: (response) => {
        this.games = response.data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching games:', error);
        this.errorMessage = 'Unable to load games. Please try again.';
        this.isLoading = false;
      }
    });
  }
}
