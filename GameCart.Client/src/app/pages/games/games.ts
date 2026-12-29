
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GameService,
  CreateGameRequest,
  UpdateGameRequest
} from '../../services/game';

import { GenreService } from '../../services/genre';
import { CompanyService } from '../../services/company';

import { Game, PaginatedResponse } from '../../models/game';
import { Genre, PaginatedGenreResponse } from '../../models/genre';
import { Company, PaginatedCompanyResponse } from '../../models/company';

import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-games',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './games.html',
  styleUrl: './games.css'
})
export class Games implements OnInit {

  private readonly gameService = inject(GameService);
  private readonly genreService = inject(GenreService);
  private readonly companyService = inject(CompanyService);
  private readonly cdr = inject(ChangeDetectorRef);

  games: Game[] = [];
  genres: Genre[] = [];
  companies: Company[] = [];

  page = 1;
  pageSize = 10;
  totalRecords = 0;
  totalPages = 0;

  searchTerm = '';

  selectedGenreId: number | null = null;
  selectedDeveloperId: number | null = null;
  selectedPublisherId: number | null = null;

  isLoading = false;
  errorMessage = '';

  // Add Game form state
  showAddForm = false;
  isSaving = false;
  successMessage = '';

  newGame: CreateGameRequest = {
    name: '',
    releaseDate: '',
    genreId: 0,
    developerId: 0,
    publisherId: 0
  };

  // Edit Game form state
  showEditForm = false;
  isUpdating = false;
  editingGameId: number | null = null;

  editGameData: UpdateGameRequest = {
    name: '',
    releaseDate: '',
    genreId: 0,
    developerId: 0,
    publisherId: 0
  };

  ngOnInit(): void {
    this.loadGenres();
    this.loadCompanies();
    this.loadGames();
  }

  loadGenres(): void {
    this.genreService.getGenres(1, 100).subscribe({
      next: (response: PaginatedGenreResponse) => {
        this.genres = response.data;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error loading genres:', error);
      }
    });
  }

  loadCompanies(): void {
    this.companyService.getCompanies(1, 100).subscribe({
      next: (response: PaginatedCompanyResponse) => {
        this.companies = response.data;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error loading companies:', error);
      }
    });
  }

  loadGames(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.gameService.getGames(
      this.page,
      this.pageSize,
      this.searchTerm,
      this.selectedGenreId,
      this.selectedDeveloperId,
      this.selectedPublisherId
    ).subscribe({
      next: (response: PaginatedResponse<Game>) => {
        this.games = response.data;
        this.totalRecords = response.totalRecords;
        this.totalPages = response.totalPages;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error loading games:', error);
        this.errorMessage = 'Unable to load games. Please try again.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  searchGames(): void {
    this.page = 1;
    this.loadGames();
  }

  applyFilters(): void {
    this.page = 1;
    this.loadGames();
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.selectedGenreId = null;
    this.selectedDeveloperId = null;
    this.selectedPublisherId = null;

    this.page = 1;
    this.loadGames();
  }

  previousPage(): void {
    if (this.page > 1) {
      this.page--;
      this.loadGames();
    }
  }

  nextPage(): void {
    if (this.page < this.totalPages) {
      this.page++;
      this.loadGames();
    }
  }

  // Open Add Game form
  openAddForm(): void {
    this.showAddForm = true;
    this.showEditForm = false;
    this.successMessage = '';
    this.errorMessage = '';
  }

  // Close Add Game form
  closeAddForm(): void {
    this.showAddForm = false;

    this.newGame = {
      name: '',
      releaseDate: '',
      genreId: 0,
      developerId: 0,
      publisherId: 0
    };
  }

  // Create a new game
  createGame(): void {
    if (
      !this.newGame.name.trim() ||
      !this.newGame.releaseDate ||
      this.newGame.genreId <= 0 ||
      this.newGame.developerId <= 0 ||
      this.newGame.publisherId <= 0
    ) {
      this.errorMessage = 'Please fill in all game details.';
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    console.time('Create Game API');

    this.gameService.createGame(this.newGame).subscribe({
      next: () => {
        console.timeEnd('Create Game API');

        this.isSaving = false;
        this.successMessage = 'Game created successfully!';

        this.closeAddForm();

        this.page = 1;
        this.loadGames();

        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.timeEnd('Create Game API');

        console.error('Error creating game:', error);

        this.isSaving = false;
        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to create game. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }

  // Open Edit Game form and load existing data
  editGame(id: number): void {
    this.errorMessage = '';
    this.successMessage = '';
    this.showAddForm = false;

    this.gameService.getGameById(id).subscribe({
      next: (game: Game) => {
        this.editingGameId = game.id;

        this.editGameData = {
          name: game.name,
          releaseDate: game.releaseDate,
          genreId: game.genreId,
          developerId: game.developerId,
          publisherId: game.publisherId
        };

        this.showEditForm = true;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error loading game for editing:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to load game details. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }

  // Close Edit Game form
  closeEditForm(): void {
    this.showEditForm = false;
    this.editingGameId = null;

    this.editGameData = {
      name: '',
      releaseDate: '',
      genreId: 0,
      developerId: 0,
      publisherId: 0
    };

    this.errorMessage = '';
  }

  // Update existing game
  updateGame(): void {
    if (this.editingGameId === null) {
      return;
    }

    if (
      !this.editGameData.name.trim() ||
      !this.editGameData.releaseDate ||
      this.editGameData.genreId <= 0 ||
      this.editGameData.developerId <= 0 ||
      this.editGameData.publisherId <= 0
    ) {
      this.errorMessage = 'Please fill in all game details.';
      return;
    }

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.gameService.updateGame(
      this.editingGameId,
      this.editGameData
    ).subscribe({
      next: () => {
        this.isUpdating = false;
        this.successMessage = 'Game updated successfully!';

        this.closeEditForm();
        this.loadGames();

        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error updating game:', error);

        this.isUpdating = false;
        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to update game. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }

  // Delete an existing game
  deleteGame(id: number): void {

    const confirmed = confirm(
      'Are you sure you want to delete this game? This action cannot be undone.'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.gameService.deleteGame(id).subscribe({

      next: () => {
        this.successMessage = 'Game deleted successfully!';

        this.loadGames();
        this.cdr.markForCheck();
      },

      error: (error: HttpErrorResponse) => {
        console.error('Error deleting game:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to delete game. Please try again.';

        this.cdr.markForCheck();
      }

    });
  }
}
