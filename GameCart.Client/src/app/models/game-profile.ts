
export interface GameProfile {
  gameId: number;
  logoUrl: string | null;
  shortDescription: string;
  description: string | null;
  price: number;
}

export interface PaginatedGameProfileResponse {
  page: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
  data: GameProfile[];
}

export interface CreateGameProfileRequest {
  gameId: number;
  logoUrl: string | null;
  shortDescription: string;
  description: string | null;
  price: number;
}

export interface UpdateGameProfileRequest {
  logoUrl: string | null;
  shortDescription: string;
  description: string | null;
  price: number;
}
