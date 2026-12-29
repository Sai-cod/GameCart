
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Company,
  PaginatedCompanyResponse
} from '../models/company';

export interface CreateCompanyRequest {
  name: string;
  website: string | null;
}

export interface UpdateCompanyRequest {
  name: string;
  website: string | null;
}

@Injectable({
  providedIn: 'root'
})
export class CompanyService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5019/api/Companies';

  // Get companies
  getCompanies(
    page: number = 1,
    pageSize: number = 100
  ): Observable<PaginatedCompanyResponse> {

    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PaginatedCompanyResponse>(
      this.apiUrl,
      { params }
    );
  }

  // Get a single company by ID
  getCompanyById(id: number): Observable<Company> {
    return this.http.get<Company>(
      `${this.apiUrl}/${id}`
    );
  }

  // Create a company (Admin only)
  createCompany(company: CreateCompanyRequest): Observable<Company> {
    return this.http.post<Company>(
      this.apiUrl,
      company
    );
  }

  // Update an existing company (Admin only)
  updateCompany(
    id: number,
    company: UpdateCompanyRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      company
    );
  }

  // Delete an existing company (Admin only)
  deleteCompany(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}
