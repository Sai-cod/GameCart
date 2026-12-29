
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  GameProfile,
  PaginatedGameProfileResponse,
  CreateGameProfileRequest,
  UpdateGameProfileRequest
} from '../models/game-profile';

@Injectable({
  providedIn: 'root'
})
export class GameProfileService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'http://localhost:5019/api/GameProfiles';

  getGameProfiles(
    page = 1,
    pageSize = 100,
    search?: string
  ): Observable<PaginatedGameProfileResponse> {

    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize)
      .set('sortBy', 'gameId')
      .set('descending', false);

    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<PaginatedGameProfileResponse>(
      this.apiUrl,
      { params }
    );
  }

  getGameProfileById(gameId: number): Observable<GameProfile> {
    return this.http.get<GameProfile>(
      `${this.apiUrl}/${gameId}`
    );
  }

  createGameProfile(
    request: CreateGameProfileRequest
  ): Observable<GameProfile> {
    return this.http.post<GameProfile>(
      this.apiUrl,
      request
    );
  }

  updateGameProfile(
    gameId: number,
    request: UpdateGameProfileRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${gameId}`,
      request
    );
  }

  deleteGameProfile(gameId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${gameId}`
    );
  }
}
