
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Game, PaginatedResponse } from '../models/game';

@Injectable({
  providedIn: 'root'
})
export class GameService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5019/api/Games';

  getGames(
    page: number = 1,
    pageSize: number = 10
  ): Observable<PaginatedResponse<Game>> {

    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PaginatedResponse<Game>>(
      this.apiUrl,
      { params }
    );
  }
}
