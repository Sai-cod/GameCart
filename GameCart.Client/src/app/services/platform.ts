import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Platform,
  PaginatedPlatformResponse
} from '../models/platform';

export interface CreatePlatformRequest {
  name: string;
}

export interface UpdatePlatformRequest {
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class PlatformService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5019/api/Platforms';

  getPlatforms(
    page: number = 1,
    pageSize: number = 100
  ): Observable<PaginatedPlatformResponse> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PaginatedPlatformResponse>(
      this.apiUrl,
      { params }
    );
  }

  getPlatformById(id: number): Observable<Platform> {
    return this.http.get<Platform>(`${this.apiUrl}/${id}`);
  }

  createPlatform(platform: CreatePlatformRequest): Observable<Platform> {
    return this.http.post<Platform>(this.apiUrl, platform);
  }

  updatePlatform(
    id: number,
    platform: UpdatePlatformRequest
  ): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, platform);
  }

  deletePlatform(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}