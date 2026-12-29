import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';

import {
  PlatformService,
  CreatePlatformRequest,
  UpdatePlatformRequest
} from '../../services/platform';

import { Platform } from '../../models/platform';

@Component({
  selector: 'app-platforms',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './platforms.html',
  styleUrl: './platforms.css'
})
export class Platforms implements OnInit {

  private readonly platformService = inject(PlatformService);
  private readonly cdr = inject(ChangeDetectorRef);

  platforms: Platform[] = [];

  isLoading = false;
  isSaving = false;

  showForm = false;
  isEditMode = false;

  selectedPlatformId: number | null = null;

  platformForm: CreatePlatformRequest = {
    name: ''
  };

  successMessage = '';
  errorMessage = '';

  ngOnInit(): void {
    this.loadPlatforms();
  }

  loadPlatforms(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.platformService.getPlatforms(1, 100).subscribe({
      next: (response) => {
        this.platforms = [...response.data].sort(
          (a, b) => a.id - b.id
        );

        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage = error.error?.message
          || 'Failed to load platforms.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  openAddForm(): void {
    this.resetForm();
    this.isEditMode = false;
    this.showForm = true;
  }

  openEditForm(platform: Platform): void {
    this.resetForm();

    this.isEditMode = true;
    this.selectedPlatformId = platform.id;

    this.platformForm = {
      name: platform.name
    };

    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.resetForm();
  }

  savePlatform(): void {
    this.successMessage = '';
    this.errorMessage = '';

    const name = this.platformForm.name.trim();

    if (!name) {
      this.errorMessage = 'Platform name is required.';
      return;
    }

    this.isSaving = true;

    if (this.isEditMode && this.selectedPlatformId !== null) {
      const request: UpdatePlatformRequest = { name };

      this.platformService.updatePlatform(
        this.selectedPlatformId,
        request
      ).subscribe({
        next: () => {
          this.successMessage = 'Platform updated successfully.';
          this.isSaving = false;
          this.closeForm();
          this.loadPlatforms();
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = error.error?.message
            || 'Failed to update platform.';

          this.isSaving = false;
          this.cdr.markForCheck();
        }
      });

    } else {
      const request: CreatePlatformRequest = { name };

      this.platformService.createPlatform(request).subscribe({
        next: () => {
          this.successMessage = 'Platform created successfully.';
          this.isSaving = false;
          this.closeForm();
          this.loadPlatforms();
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = error.error?.message
            || 'Failed to create platform.';

          this.isSaving = false;
          this.cdr.markForCheck();
        }
      });
    }
  }

  deletePlatform(platform: Platform): void {
    const confirmed = confirm(
      `Are you sure you want to delete "${platform.name}"?`
    );

    if (!confirmed) {
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    this.platformService.deletePlatform(platform.id).subscribe({
      next: () => {
        this.successMessage = 'Platform deleted successfully.';
        this.loadPlatforms();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage = error.error?.message
          || 'Failed to delete platform.';

        this.cdr.markForCheck();
      }
    });
  }

  private resetForm(): void {
    this.platformForm = {
      name: ''
    };

    this.selectedPlatformId = null;
    this.errorMessage = '';
  }
}