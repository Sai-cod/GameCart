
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
  CompanyService,
  CreateCompanyRequest,
  UpdateCompanyRequest
} from '../../services/company';

import { Company } from '../../models/company';

@Component({
  selector: 'app-companies',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './companies.html',
  styleUrl: './companies.css'
})
export class Companies implements OnInit {

  private readonly companyService = inject(CompanyService);
  private readonly cdr = inject(ChangeDetectorRef);

  companies: Company[] = [];

  isLoading = false;
  isSaving = false;
  isUpdating = false;

  showAddForm = false;
  showEditForm = false;

  errorMessage = '';
  successMessage = '';

  selectedCompanyId: number | null = null;

  newCompany: CreateCompanyRequest = {
    name: '',
    website: null
  };

  editCompanyData: UpdateCompanyRequest = {
    name: '',
    website: null
  };

  ngOnInit(): void {
    this.loadCompanies();
  }

  // Load all companies in increasing ID order
  loadCompanies(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.companyService.getCompanies(1, 100).subscribe({
      next: (response) => {
        this.companies = [...response.data].sort(
          (a, b) => a.id - b.id
        );

        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Failed to load companies. Please try again.';

        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  // Open Add Company form
  openAddForm(): void {
    this.newCompany = {
      name: '',
      website: null
    };

    this.errorMessage = '';
    this.showAddForm = true;
  }

  // Close Add Company form
  closeAddForm(): void {
    this.showAddForm = false;
    this.errorMessage = '';
  }

  // Create a company
  createCompany(): void {
    const companyName = this.newCompany.name.trim();

    if (!companyName) {
      this.errorMessage = 'Company name is required.';
      return;
    }

    const company: CreateCompanyRequest = {
      name: companyName,
      website: this.newCompany.website?.trim() || null
    };

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.companyService.createCompany(company).subscribe({
      next: () => {
        this.isSaving = false;
        this.showAddForm = false;
        this.successMessage = 'Company created successfully!';

        this.loadCompanies();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.isSaving = false;

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Failed to create company. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }

  // Open Edit Company form
  editCompany(company: Company): void {
    this.selectedCompanyId = company.id;

    this.editCompanyData = {
      name: company.name,
      website: company.website
    };

    this.errorMessage = '';
    this.showEditForm = true;
  }

  // Close Edit Company form
  closeEditForm(): void {
    this.showEditForm = false;
    this.selectedCompanyId = null;
    this.errorMessage = '';
  }

  // Update a company
  updateCompany(): void {
    if (this.selectedCompanyId === null) {
      return;
    }

    const companyName = this.editCompanyData.name.trim();

    if (!companyName) {
      this.errorMessage = 'Company name is required.';
      return;
    }

    const company: UpdateCompanyRequest = {
      name: companyName,
      website: this.editCompanyData.website?.trim() || null
    };

    this.isUpdating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.companyService.updateCompany(
      this.selectedCompanyId,
      company
    ).subscribe({
      next: () => {
        this.isUpdating = false;
        this.showEditForm = false;
        this.selectedCompanyId = null;
        this.successMessage = 'Company updated successfully!';

        this.loadCompanies();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.isUpdating = false;

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Failed to update company. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }

  // Delete a company
  deleteCompany(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this company?'
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.companyService.deleteCompany(id).subscribe({
      next: () => {
        this.successMessage = 'Company deleted successfully!';

        this.loadCompanies();
        this.cdr.markForCheck();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          'Failed to delete company. Please try again.';

        this.cdr.markForCheck();
      }
    });
  }
}
