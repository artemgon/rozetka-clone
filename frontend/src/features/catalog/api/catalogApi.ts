import { resolveImageUrl } from '@/shared/lib/imageUrl';
import type { ProductCardItem } from '@/features/catalog/ui/ProductCard/ProductCard';

const API_BASE = import.meta.env.VITE_API_URL || 'https://localhost:7020/api';

export interface ApiCategory {
  id: number;
  name: string;
  nameEn: string | null;
  parentCategoryId: number | null;
  imageUrl: string | null;
  children: ApiCategory[];
}

export interface ApiProductImage {
  id: number;
  imageUrl: string;
  isMain: boolean;
  displayOrder: number;
}

export interface ApiProduct {
  id: number;
  name: string;
  nameEn: string | null;
  description: string | null;
  descriptionEn: string | null;
  sku: string;
  price: number;
  oldPrice: number | null;
  stockQuantity: number;
  status: string;
  averageRating: number;
  reviewsCount: number;
  salesCount: number;
  isFeatured: boolean;
  brandId: number;
  brandName: string;
  categoryId: number;
  categoryName: string;
  attributesJson: string | null;
  createdAt: string;
  images: ApiProductImage[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export async function fetchCategories(): Promise<ApiCategory[]> {
  const res = await fetch(`${API_BASE}/categories`);
  if (!res.ok) throw new Error('Не вдалося завантажити категорії');
  return res.json();
}

export async function fetchProducts(params?: {
  categoryId?: number;
  search?: string;
  pageNumber?: number;
  pageSize?: number;
}): Promise<PagedResult<ApiProduct>> {
  const query = new URLSearchParams();
  if (params?.categoryId) query.set('CategoryId', String(params.categoryId));
  if (params?.search) query.set('Search', params.search);
  if (params?.pageNumber) query.set('PageNumber', String(params.pageNumber));
  if (params?.pageSize) query.set('PageSize', String(params.pageSize));

  const qs = query.toString();
  const res = await fetch(`${API_BASE}/products${qs ? `?${qs}` : ''}`);
  if (!res.ok) throw new Error('Не вдалося завантажити товари');
  return res.json();
}

export function mapProductToCard(
  product: ApiProduct,
  language: 'ua' | 'en' = 'ua'
): ProductCardItem {
  const mainImage =
    product.images?.find((img) => img.isMain)?.imageUrl ??
    product.images?.[0]?.imageUrl ??
    null;

  const hasDiscount =
    typeof product.oldPrice === 'number' && product.oldPrice > product.price;
  const discountPercent = hasDiscount
    ? Math.round(((product.oldPrice! - product.price) / product.oldPrice!) * 100)
    : 0;

  let badge: string | undefined;
  let badgeVariant: 'sale' | 'hit' | 'new' | undefined;

  if (hasDiscount && discountPercent > 0) {
    badge = `-${discountPercent}%`;
    badgeVariant = 'sale';
  } else if (product.isFeatured || product.salesCount >= 50) {
    badge = language === 'ua' ? 'Топ продажів' : 'Best seller';
    badgeVariant = 'hit';
  }

  return {
    id: String(product.id),
    name: language === 'en' && product.nameEn ? product.nameEn : product.name,
    price: product.price,
    oldPrice: product.oldPrice ?? undefined,
    rating: product.averageRating,
    reviewsCount: product.reviewsCount,
    imageUrl: resolveImageUrl(mainImage),
    inStock: product.stockQuantity > 0,
    badge,
    badgeVariant,
  };
}