import { Link } from 'react-router-dom';
import { Heart, ShoppingCart, ArrowRight } from 'lucide-react';
import { StarRating } from '@/shared/ui/StarRating/StarRating';
import { useTranslation } from '@/shared/i18n/useTranslation';
import styles from './ProductCard.module.css';

export interface ProductCardItem {
  id: string;
  name: string;
  price: number;
  oldPrice?: number;
  rating: number;
  reviewsCount: number;
  imageUrl: string;
  inStock: boolean;
  badge?: string;
  badgeVariant?: 'sale' | 'hit' | 'new';
}

interface ProductCardProps {
  product: ProductCardItem;
  onAddToCart?: (product: ProductCardItem) => void;
  onToggleWishlist?: (product: ProductCardItem) => void;
}

export function ProductCard({
  product,
  onAddToCart,
  onToggleWishlist,
}: ProductCardProps) {
  const { t } = useTranslation();

  return (
    <article className={styles.card}>
      <div className={styles.topRow}>
        {product.badge ? (
          <span
            className={`${styles.badge} ${
              product.badgeVariant === 'new'
                ? styles.badgeNew
                : product.badgeVariant === 'hit'
                  ? styles.badgeHit
                  : styles.badgeSale
            }`}
          >
            {product.badge}
          </span>
        ) : (
          <span />
        )}
        <button
          type="button"
          className={styles.wishlistBtn}
          aria-label={t.common.wishlist}
          onClick={() => onToggleWishlist?.(product)}
        >
          <Heart size={18} strokeWidth={1.7} />
        </button>
      </div>

      <Link to={`/product/${product.id}`} className={styles.imageWrap}>
        <img src={product.imageUrl} alt={product.name} className={styles.image} />
      </Link>

      <div className={styles.ratingRow}>
        <StarRating rating={product.rating} size={15} />
        <span className={styles.ratingText}>
          {product.rating.toFixed(1)} ({product.reviewsCount})
        </span>
      </div>

      <Link
        to={`/product/${product.id}`}
        style={{ textDecoration: 'none', color: 'inherit' }}
      >
        <h3 className={styles.title}>{product.name}</h3>
      </Link>

      <p
        className={`${styles.stock} ${
          product.inStock ? styles.inStock : styles.outOfStock
        }`}
      >
        ● {product.inStock ? t.common.inStock : t.common.lowStock}
      </p>

      <div className={styles.priceBlock}>
        {product.oldPrice && (
          <span className={styles.oldPrice}>
            {product.oldPrice.toLocaleString('uk-UA')} {t.common.currency}
          </span>
        )}
        <span
          className={`${styles.price} ${product.oldPrice ? styles.priceSale : ''}`}
        >
          {product.price.toLocaleString('uk-UA')} {t.common.currency}
        </span>
      </div>

      <button
        type="button"
        className={styles.cartBtn}
        onClick={() => onAddToCart?.(product)}
      >
        <ShoppingCart size={16} />
        <span>{t.common.addToCart}</span>
        <ArrowRight size={15} />
      </button>
    </article>
  );
}