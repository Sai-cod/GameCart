export interface CartItem {
  id: number;
  gameId: number;
  gameName: string;
  logoUrl: string | null;
  unitPrice: number;
  quantity: number;
  totalPrice: number;
  addedAt: string;
}

export interface AddToCartRequest {
  gameId: number;
  quantity: number;
}