
export interface Platform {
  id: number;
  name: string;
}

export interface PaginatedPlatformResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: Platform[];
}
    