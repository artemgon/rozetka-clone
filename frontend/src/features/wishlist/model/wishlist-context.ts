import { createContext } from 'react';

export interface WishlistItem {
  id: string;
  name: string;
  nameEn?: string;
  price: number;
  imageUrl?: string;
}

export interface WishlistContextValue {
  items: WishlistItem[];
  isInWishlist: (id: string) => boolean;
  toggleWishlist: (item: WishlistItem) => void;
  removeFromWishlist: (id: string) => void;
  clearWishlist: () => void;
}

export const WishlistContext = createContext<WishlistContextValue | null>(null);