
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';

import { Genre } from '../../models/genre';
import {
  GenreService,
  CreateGenreRequest,
  UpdateGenreRequest
} from '../../services/genre';

@Component({
  selector: 'app-genres',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './genres.html',
  styleUrl: './genres.css'
})
export class Genres implements OnInit {

  private readonly genreService = inject(GenreService);
  private readonly cdr = inject(ChangeDetectorRef);

  genres: Genre[] = [];

  isLoading = false;
  isSaving = false;
  isUpdating = false;

  showAddForm = false;
  showEditForm = false;

  errorMessage = '';
  successMessage = '';

  newGenre: CreateGenreRequest = {
    name: ''
  };

  editGenreData: UpdateGenreRequest = {
    name: ''
  };

  selectedGenreId: number | null = null;

  ngOnInit(): void {
    this.loadGenres();
  }

  // Load all genres
  loadGenres(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.genreService.getGenres(1, 100).subscribe({
        next: (response) => {
            this.genres = [...response.data].sort(
                (a, b) => a.id - b.id
            );

            this.isLoading = false;
            this.cdr.markForCheck();
        },
      error: (error: HttpErrorResponse) => {
        console.error('Error loading genres:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to load genres. Please try again.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Open Add Genre form
  openAddForm(): void {
    this.newGenre = {
      name: ''
    };

    this.errorMessage = '';
    this.successMessage = '';
    this.showAddForm = true;
    this.showEditForm = false;
  }

  // Close Add Genre form
  closeAddForm(): void {
    this.showAddForm = false;
    this.newGenre = {
      name: ''
    };
    this.errorMessage = '';
  }

  // Create a new genre
  createGenre(): void {
    const genreName = this.newGenre.name.trim();

    if (!genreName) {
      this.errorMessage = 'Please enter a genre name.';
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const genre: CreateGenreRequest = {
      name: genreName
    };

    this.genreService.createGenre(genre).subscribe({
      next: () => {
        this.isSaving = false;
        this.showAddForm = false;
        this.newGenre = {
          name: ''
        };

        this.successMessage = 'Genre created successfully!';
        this.loadGenres();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error creating genre:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to create genre. Please try again.';

        this.isSaving = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Open Edit Genre form
  editGenre(genre: Genre): void {
    this.selectedGenreId = genre.id;

    this.editGenreData = {
      name: genre.name
    };

    this.errorMessage = '';
    this.successMessage = '';
    this.showEditForm = true;
    this.showAddForm = false;
  }

  // Close Edit Genre form
  closeEditForm(): void {
    this.showEditForm = false;
    this.selectedGenreId = null;

    this.editGenreData = {
      name: ''
    };

    this.errorMessage = '';
  }

  // Update an existing genre
  updateGenre(): void {
    if (this.selectedGenreId === null) {
      return;
    }

    const genreName = this.editGenreData.name.trim();

    if (!genreName) {
      this.errorMessage = 'Please enter a genre name.';
      return;
    }

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    const genre: UpdateGenreRequest = {
      name: genreName
    };

    this.genreService.updateGenre(
      this.selectedGenreId,
      genre
    ).subscribe({
      next: () => {
        this.isUpdating = false;
        this.showEditForm = false;
        this.selectedGenreId = null;

        this.successMessage = 'Genre updated successfully!';

        this.loadGenres();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error updating genre:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to update genre. Please try again.';

        this.isUpdating = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Delete an existing genre
  deleteGenre(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this genre? This action cannot be undone.'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.genreService.deleteGenre(id).subscribe({
      next: () => {
        this.successMessage = 'Genre deleted successfully!';
        this.loadGenres();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error deleting genre:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Unable to delete genre. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }
}
