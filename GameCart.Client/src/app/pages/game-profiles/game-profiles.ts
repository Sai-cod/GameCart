
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Game } from '../../models/game';
import {
  GameProfile,
  CreateGameProfileRequest,
  UpdateGameProfileRequest
} from '../../models/game-profile';

import { GameService } from '../../services/game';
import { GameProfileService } from '../../services/game-profile';

@Component({
  selector: 'app-game-profiles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './game-profiles.html',
  styleUrl: './game-profiles.css'
})
export class GameProfiles implements OnInit {

  private readonly gameProfileService = inject(GameProfileService);
  private readonly gameService = inject(GameService);
  private readonly cdr = inject(ChangeDetectorRef);

  gameProfiles: GameProfile[] = [];
  games: Game[] = [];

  isLoading = false;
  isSaving = false;
  isEditing = false;
  showModal = false;

  searchTerm = '';

  successMessage = '';
  errorMessage = '';

  selectedGameId: number | null = null;

  formData: CreateGameProfileRequest = this.getEmptyForm();

  ngOnInit(): void {
    this.loadGames();
    this.loadGameProfiles();
  }

  private getEmptyForm(): CreateGameProfileRequest {
    return {
      gameId: 0,
      logoUrl: null,
      shortDescription: '',
      description: null,
      price: 0
    };
  }

  loadGames(): void {
    this.gameService.getGames(1, 100).subscribe({
      next: (response) => {
        this.games = [...response.data].sort(
          (a, b) => a.id - b.id
        );

        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load games.';
        this.cdr.markForCheck();
      }
    });
  }

  loadGameProfiles(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.gameProfileService.getGameProfiles(
      1,
      100,
      this.searchTerm
    ).subscribe({
      next: (response) => {
        this.gameProfiles = [...response.data].sort(
          (a, b) => a.gameId - b.gameId
        );

        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to load game profiles.'
        );

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  searchGameProfiles(): void {
    this.loadGameProfiles();
  }

  openAddModal(): void {
    this.isEditing = false;
    this.selectedGameId = null;
    this.formData = this.getEmptyForm();

    this.successMessage = '';
    this.errorMessage = '';

    this.showModal = true;
  }

  openEditModal(profile: GameProfile): void {
    this.isEditing = true;
    this.selectedGameId = profile.gameId;

    this.formData = {
      gameId: profile.gameId,
      logoUrl: profile.logoUrl,
      shortDescription: profile.shortDescription,
      description: profile.description,
      price: profile.price
    };

    this.successMessage = '';
    this.errorMessage = '';

    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.formData = this.getEmptyForm();
    this.selectedGameId = null;
    this.errorMessage = '';
  }

  saveGameProfile(): void {
    if (
      (!this.isEditing && !this.formData.gameId) ||
      !this.formData.shortDescription.trim() ||
      this.formData.shortDescription.length > 250 ||
      this.formData.price < 0 ||
      !Number.isFinite(this.formData.price) ||
      (this.formData.logoUrl?.length ?? 0) > 500 ||
      (this.formData.description?.length ?? 0) > 2000
    ) {
      this.errorMessage =
        'Please enter valid profile details.';

      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isEditing && this.selectedGameId !== null) {

      const updateRequest: UpdateGameProfileRequest = {
        logoUrl: this.formData.logoUrl,
        shortDescription: this.formData.shortDescription.trim(),
        description: this.formData.description,
        price: this.formData.price
      };

      this.gameProfileService.updateGameProfile(
        this.selectedGameId,
        updateRequest
      ).subscribe({
        next: () => {
          this.showModal = false;
          this.isSaving = false;
          this.successMessage =
            'Game profile updated successfully.';

          this.loadGameProfiles();
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to update game profile.'
          );

          this.isSaving = false;
          this.cdr.markForCheck();
        }
      });

    } else {

      const createRequest: CreateGameProfileRequest = {
        gameId: this.formData.gameId,
        logoUrl: this.formData.logoUrl,
        shortDescription: this.formData.shortDescription.trim(),
        description: this.formData.description,
        price: this.formData.price
      };

      this.gameProfileService.createGameProfile(
        createRequest
      ).subscribe({
        next: () => {
          this.showModal = false;
          this.isSaving = false;
          this.successMessage =
            'Game profile created successfully.';

          this.loadGameProfiles();
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to create game profile.'
          );

          this.isSaving = false;
          this.cdr.markForCheck();
        }
      });
    }
  }

  deleteGameProfile(profile: GameProfile): void {
    const gameName = this.getGameName(profile.gameId);

    const confirmed = confirm(
      `Are you sure you want to delete the profile for "${gameName}"?`
    );

    if (!confirmed) {
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    this.gameProfileService.deleteGameProfile(
      profile.gameId
    ).subscribe({
      next: () => {
        this.successMessage =
          'Game profile deleted successfully.';

        this.loadGameProfiles();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to delete game profile.'
        );

        this.cdr.markForCheck();
      }
    });
  }

  getGameName(gameId: number): string {
    return this.games.find(
      game => game.id === gameId
    )?.name ?? `Game #${gameId}`;
  }

  private getErrorMessage(
    error: HttpErrorResponse,
    fallback: string
  ): string {
    return error.error?.detail
      ?? error.error?.message
      ?? error.error?.title
      ?? fallback;
  }
}
