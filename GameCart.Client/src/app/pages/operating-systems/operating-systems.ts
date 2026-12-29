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
  OperatingSystemService,
  CreateOperatingSystemRequest,
  UpdateOperatingSystemRequest
} from '../../services/operating-system';

import { OperatingSystem } from '../../models/operating-system';

@Component({
  selector: 'app-operating-systems',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './operating-systems.html',
  styleUrl: './operating-systems.css'
})
export class OperatingSystems implements OnInit {

  private readonly operatingSystemService =
    inject(OperatingSystemService);

  private readonly cdr = inject(ChangeDetectorRef);

  operatingSystems: OperatingSystem[] = [];

  isLoading = false;
  isSaving = false;

  showForm = false;
  isEditMode = false;

  selectedOperatingSystemId: number | null = null;

  operatingSystemForm: CreateOperatingSystemRequest = {
    name: ''
  };

  successMessage = '';
  errorMessage = '';

  ngOnInit(): void {
    this.loadOperatingSystems();
  }

  loadOperatingSystems(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.operatingSystemService
      .getOperatingSystems(1, 100)
      .subscribe({
        next: (response) => {
          this.operatingSystems = [...response.data].sort(
            (a, b) => a.id - b.id
          );

          this.isLoading = false;
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = error.error?.message
            || 'Failed to load operating systems.';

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

  openEditForm(operatingSystem: OperatingSystem): void {
    this.resetForm();

    this.isEditMode = true;
    this.selectedOperatingSystemId = operatingSystem.id;

    this.operatingSystemForm = {
      name: operatingSystem.name
    };

    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.resetForm();
  }

  saveOperatingSystem(): void {
    this.successMessage = '';
    this.errorMessage = '';

    const name = this.operatingSystemForm.name.trim();

    if (!name) {
      this.errorMessage = 'Operating system name is required.';
      return;
    }

    this.isSaving = true;

    if (
      this.isEditMode &&
      this.selectedOperatingSystemId !== null
    ) {
      const request: UpdateOperatingSystemRequest = { name };

      this.operatingSystemService
        .updateOperatingSystem(
          this.selectedOperatingSystemId,
          request
        )
        .subscribe({
          next: () => {
            this.successMessage =
              'Operating system updated successfully.';

            this.isSaving = false;
            this.closeForm();
            this.loadOperatingSystems();
            this.cdr.markForCheck();
          },
          error: (error: HttpErrorResponse) => {
            this.errorMessage = error.error?.message
              || 'Failed to update operating system.';

            this.isSaving = false;
            this.cdr.markForCheck();
          }
        });

    } else {
      const request: CreateOperatingSystemRequest = { name };

      this.operatingSystemService
        .createOperatingSystem(request)
        .subscribe({
          next: () => {
            this.successMessage =
              'Operating system created successfully.';

            this.isSaving = false;
            this.closeForm();
            this.loadOperatingSystems();
            this.cdr.markForCheck();
          },
          error: (error: HttpErrorResponse) => {
            this.errorMessage = error.error?.message
              || 'Failed to create operating system.';

            this.isSaving = false;
            this.cdr.markForCheck();
          }
        });
    }
  }

  deleteOperatingSystem(operatingSystem: OperatingSystem): void {
    const confirmed = confirm(
      `Are you sure you want to delete "${operatingSystem.name}"?`
    );

    if (!confirmed) {
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    this.operatingSystemService
      .deleteOperatingSystem(operatingSystem.id)
      .subscribe({
        next: () => {
          this.successMessage =
            'Operating system deleted successfully.';

          this.loadOperatingSystems();
          this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage = error.error?.message
            || 'Failed to delete operating system.';

          this.cdr.markForCheck();
        }
      });
  }

  private resetForm(): void {
    this.operatingSystemForm = {
      name: ''
    };

    this.selectedOperatingSystemId = null;
    this.errorMessage = '';
  }
}