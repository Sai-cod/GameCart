
export enum SystemRequirementLevel {
  Minimum = 0,
  Recommended = 1
}

export interface SystemRequirement {
  id: number;
  gameId: number;
  operatingSystemId: number;
  level: SystemRequirementLevel;
  processor: string;
  memoryGB: number;
  graphics: string;
  storageGB: number;
}

export interface PaginatedSystemRequirementResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: SystemRequirement[];
}

export interface CreateSystemRequirementRequest {
  gameId: number;
  operatingSystemId: number;
  level: SystemRequirementLevel;
  processor: string;
  memoryGB: number;
  graphics: string;
  storageGB: number;
}

export interface UpdateSystemRequirementRequest {
  operatingSystemId: number;
  level: SystemRequirementLevel;
  processor: string;
  memoryGB: number;
  graphics: string;
  storageGB: number;
}
    