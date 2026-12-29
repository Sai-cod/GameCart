export interface OperatingSystem {
  id: number;
  name: string;
}

export interface PaginatedOperatingSystemResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: OperatingSystem[];
}