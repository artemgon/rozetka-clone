import { createContext } from 'react';

export interface WishlistProduct {
  id: string;
  title?: string;
  name?: string;
  nameEn?: string;
  price?: number;
  image?: string;
  imageUrl?: string;
}

export type WishlistItem = string | WishlistProduct;

export interface WishlistContextValue {
  items: WishlistItem[];
  isInWishlist: (id: string) => boolean;
  toggleWishlist: (item: WishlistItem) => void;
  addToWishlist: (item: WishlistItem) => void;
  removeFromWishlist: (id: string) => void;
  clearWishlist: () => void;
}

export const WishlistContext = createContext<WishlistContextValue | null>(null);