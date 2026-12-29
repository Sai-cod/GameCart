
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  SystemRequirement,
  PaginatedSystemRequirementResponse,
  CreateSystemRequirementRequest,
  UpdateSystemRequirementRequest
} from '../models/system-requirement';

@Injectable({
  providedIn: 'root'
})
export class SystemRequirementService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5019/api/SystemRequirements';

  getSystemRequirements(
    page = 1,
    pageSize = 100,
    search?: string
  ): Observable<PaginatedSystemRequirementResponse> {

    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize)
      .set('sortBy', 'id')
      .set('descending', false);

    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<PaginatedSystemRequirementResponse>(
      this.apiUrl,
      { params }
    );
  }

  getSystemRequirementById(
    id: number
  ): Observable<SystemRequirement> {

    return this.http.get<SystemRequirement>(
      `${this.apiUrl}/${id}`
    );
  }

  createSystemRequirement(
    request: CreateSystemRequirementRequest
  ): Observable<SystemRequirement> {

    return this.http.post<SystemRequirement>(
      this.apiUrl,
      request
    );
  }

  updateSystemRequirement(
    id: number,
    request: UpdateSystemRequirementRequest
  ): Observable<void> {

    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  deleteSystemRequirement(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}
