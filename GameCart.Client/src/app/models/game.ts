
export interface Game {
  id: number;
  name: string;
  releaseDate: string;
  logoUrl: string | null;
  price: number | null;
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
