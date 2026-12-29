import {
  useCallback,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import { useAuth } from '@/features/auth/model/useAuth';
import { WishlistContext, type WishlistItem } from './wishlist.context';

function getItemId(item: WishlistItem): string {
  return String(typeof item === 'string' ? item : item.id);
}

function getWishlistStorageKey(userId?: string | null): string {
  return userId ? `lumo_wishlist_${userId}` : 'lumo_wishlist_guest';
}

function readWishlistFromStorage(key: string): WishlistItem[] {
  try {
    const raw = localStorage.getItem(key);
    if (!raw) return [];
    const parsed = JSON.parse(raw);
    if (!Array.isArray(parsed)) return [];

    const seen = new Set<string>();
    const normalized: WishlistItem[] = [];
    for (const entry of parsed) {
      const rawId = typeof entry === 'string' ? entry : entry?.id;
      if (rawId === undefined || rawId === null || rawId === '') continue;
      const id = String(rawId);
      if (seen.has(id)) continue;
      seen.add(id);
      normalized.push(entry);
    }
    return normalized;
  } catch {
    return [];
  }
}

function WishlistProviderScoped({
  storageKey,
  children,
}: {
  storageKey: string;
  children: ReactNode;
}) {
  const [items, setItems] = useState<WishlistItem[]>(() =>
    readWishlistFromStorage(storageKey)
  );

  // Синхронізуємо лише із зовнішньою системою (localStorage), без setState у ефекті
  useEffect(() => {
    try {
      localStorage.setItem(storageKey, JSON.stringify(items));
    } catch {
      // ignore storage quota errors
    }
  }, [items, storageKey]);

  const isInWishlist = useCallback(
    (id: string) => items.some((item) => getItemId(item) === String(id)),
    [items]
  );

  const addToWishlist = useCallback((item: WishlistItem) => {
    const id = getItemId(item);
    setItems((prev) =>
      prev.some((existing) => getItemId(existing) === id)
        ? prev
        : [...prev, item]
    );
  }, []);

  const removeFromWishlist = useCallback((id: string) => {
    const targetId = String(id);
    setItems((prev) => prev.filter((item) => getItemId(item) !== targetId));
  }, []);

  const toggleWishlist = useCallback((item: WishlistItem) => {
    const id = getItemId(item);
    setItems((prev) => {
      const exists = prev.some((existing) => getItemId(existing) === id);
      return exists
        ? prev.filter((existing) => getItemId(existing) !== id)
        : [...prev, item];
    });
  }, []);

  const clearWishlist = useCallback(() => {
    setItems([]);
  }, []);

  const value = useMemo(
    () => ({
      items,
      isInWishlist,
      toggleWishlist,
      addToWishlist,
      removeFromWishlist,
      clearWishlist,
    }),
    [
      items,
      isInWishlist,
      toggleWishlist,
      addToWishlist,
      removeFromWishlist,
      clearWishlist,
    ]
  );

  return (
    <WishlistContext.Provider value={value}>
      {children}
    </WishlistContext.Provider>
  );
}

export function WishlistProvider({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  const storageKey = getWishlistStorageKey(user?.id ?? null);

  return (
    <WishlistProviderScoped key={storageKey} storageKey={storageKey}>
      {children}
    </WishlistProviderScoped>
  );
}