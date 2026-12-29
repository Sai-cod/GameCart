export interface Company {
  id: number;
  name: string;
  website: string | null;
}

export interface PaginatedCompanyResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: Company[];
}