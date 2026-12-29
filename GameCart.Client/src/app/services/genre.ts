
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Genre,
  PaginatedGenreResponse
} from '../models/genre';

export interface CreateGenreRequest {
  name: string;
}

export interface UpdateGenreRequest {
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class GenreService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5019/api/Genres';

  // Get genres
  getGenres(
    page: number = 1,
    pageSize: number = 100
  ): Observable<PaginatedGenreResponse> {

    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PaginatedGenreResponse>(
      this.apiUrl,
      { params }
    );
  }

  // Get a single genre by ID
  getGenreById(id: number): Observable<Genre> {
    return this.http.get<Genre>(
      `${this.apiUrl}/${id}`
    );
  }

  // Create a genre (Admin only)
  createGenre(genre: CreateGenreRequest): Observable<Genre> {
    return this.http.post<Genre>(
      this.apiUrl,
      genre
    );
  }

  // Update a genre (Admin only)
  updateGenre(
    id: number,
    genre: UpdateGenreRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      genre
    );
  }

  // Delete a genre (Admin only)
  deleteGenre(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}
