export interface Genre {
  id: number;
  name: string;
}

export interface PaginatedGenreResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: Genre[];
}