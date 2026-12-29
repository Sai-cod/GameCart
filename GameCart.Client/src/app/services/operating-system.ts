import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  OperatingSystem,
  PaginatedOperatingSystemResponse
} from '../models/operating-system';

export interface CreateOperatingSystemRequest {
  name: string;
}

export interface UpdateOperatingSystemRequest {
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class OperatingSystemService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5019/api/OperatingSystems';

  getOperatingSystems(
    page: number = 1,
    pageSize: number = 100
  ): Observable<PaginatedOperatingSystemResponse> {

    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PaginatedOperatingSystemResponse>(
      this.apiUrl,
      { params }
    );
  }

  getOperatingSystemById(id: number): Observable<OperatingSystem> {
    return this.http.get<OperatingSystem>(
      `${this.apiUrl}/${id}`
    );
  }

  createOperatingSystem(
    operatingSystem: CreateOperatingSystemRequest
  ): Observable<OperatingSystem> {

    return this.http.post<OperatingSystem>(
      this.apiUrl,
      operatingSystem
    );
  }

  updateOperatingSystem(
    id: number,
    operatingSystem: UpdateOperatingSystemRequest
  ): Observable<void> {

    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      operatingSystem
    );
  }

  deleteOperatingSystem(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}