
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { GameService } from '../../services/game';
import { Game } from '../../models/game';

@Component({
  selector: 'app-game-details',
  imports: [CommonModule, RouterLink],
  templateUrl: './game-details.html',
  styleUrl: './game-details.css',
})
export class GameDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private gameService = inject(GameService);
  private cdr = inject(ChangeDetectorRef);

  game: Game | null = null;

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));

      if (!Number.isInteger(id) || id <= 0) {
        this.errorMessage = 'Invalid game ID.';
        this.isLoading = false;
        this.cdr.markForCheck();
        return;
      }

      this.loadGame(id);
    });
  }

  loadGame(id: number): void {

    this.isLoading = true;
    this.errorMessage = '';
    this.game = null;

    this.gameService.getGameById(id).subscribe({

      next: (response) => {

        console.log('Game Details:', response);

        this.game = response;
        this.isLoading = false;

        // Notify Angular to update the view
        this.cdr.markForCheck();

      },

      error: (error) => {

        console.error('Error fetching game:', error);

        this.errorMessage =
          error.status === 404
            ? 'Game not found.'
            : 'Unable to load game details. Please try again.';

        this.isLoading = false;

        this.cdr.markForCheck();

      }

    });
  }
}
