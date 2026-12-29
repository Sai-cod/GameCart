
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Game,
  PaginatedResponse
} from '../models/game';

// Data required to create a game
export interface CreateGameRequest {
  name: string;
  releaseDate: string;
  genreId: number;
  developerId: number;
  publisherId: number;
}

// Data required to update a game
export interface UpdateGameRequest {
  name: string;
  releaseDate: string;
  genreId: number;
  developerId: number;
  publisherId: number;
}

@Injectable({
  providedIn: 'root'
})
export class GameService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5019/api/Games';

  // Get games with pagination, search and filters
  getGames(
    page: number = 1,
    pageSize: number = 10,
    search?: string,
    genreId?: number | null,
    developerId?: number | null,
    publisherId?: number | null
  ): Observable<PaginatedResponse<Game>> {

    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize)
      .set('sortBy', 'id')
      .set('descending', false);

    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    if (genreId != null) {
      params = params.set('genreId', genreId);
    }

    if (developerId != null) {
      params = params.set('developerId', developerId);
    }

    if (publisherId != null) {
      params = params.set('publisherId', publisherId);
    }

    return this.http.get<PaginatedResponse<Game>>(
      this.apiUrl,
      { params }
    );
  }

  // Get a single game by ID
  getGameById(id: number): Observable<Game> {
    return this.http.get<Game>(
      `${this.apiUrl}/${id}`
    );
  }

  // Create a new game (Admin only)
  createGame(game: CreateGameRequest): Observable<Game> {
    return this.http.post<Game>(
      this.apiUrl,
      game
    );
  }

  // Update an existing game (Admin only)
  updateGame(
    id: number,
    game: UpdateGameRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      game
    );
  }

  // Delete an existing game (Admin only)
  deleteGame(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}
