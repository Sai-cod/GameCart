export interface Game {
  id: number;
  name: string;
  releaseDate: string;
  genreId: number;
  genreName: string;
  developerId: number;
  developerName: string;
  publisherId: number;
  publisherName: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface PaginatedResponse<T> {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: T[];
}
