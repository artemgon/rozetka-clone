import { useNavigate } from 'react-router-dom';
import { Heart, ShoppingCart, ArrowRight } from 'lucide-react';
import { StarRating } from '@/shared/ui/StarRating/StarRating';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { useWishlist } from '@/features/wishlist/model/useWishlist';
import { useCart } from '@/features/cart/model/useCart';
import styles from './ProductCard.module.css';
import wishlistStyles from '@/features/wishlist/ui/WishlistButton.module.css';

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
  const navigate = useNavigate();
  const { isInWishlist, toggleWishlist } = useWishlist();
  const { addToCart } = useCart();

  const isLiked = isInWishlist(String(product.id));

  const handleCardClick = () => {
    navigate(`/product/${product.id}`);
  };

  const handleWishlistClick = (e: React.MouseEvent<HTMLButtonElement>) => {
    e.preventDefault();
    e.stopPropagation();
    toggleWishlist({
      id: String(product.id),
      name: product.name,
      price: product.price,
      imageUrl: product.imageUrl,
    });
    onToggleWishlist?.(product);
  };

  const handleAddToCartClick = (e: React.MouseEvent<HTMLButtonElement>) => {
    e.preventDefault();
    e.stopPropagation();
    addToCart({
      id: String(product.id),
      productId: String(product.id),
      name: product.name,
      price: product.price,
      oldPrice: product.oldPrice,
      imageUrl: product.imageUrl,
      rating: product.rating,
      badge: product.badge,
      badgeVariant: product.badgeVariant,
    });
    onAddToCart?.(product);
  };

  return (
    <article
      className={styles.card}
      onClick={handleCardClick}
      role="link"
      tabIndex={0}
      onKeyDown={(e) => {
        if (e.key === 'Enter') handleCardClick();
      }}
    >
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
          className={`${styles.wishlistBtn} ${wishlistStyles.wishlistBtn} ${
            isLiked ? wishlistStyles.wishlistActive : ''
          }`}
          aria-label={t.common.wishlist}
          aria-pressed={isLiked}
          onClick={handleWishlistClick}
        >
          <Heart
            size={18}
            strokeWidth={1.7}
            className={wishlistStyles.heartIcon}
            fill={isLiked ? '#ef4444' : 'none'}
            stroke={isLiked ? '#ef4444' : 'currentColor'}
          />
        </button>
      </div>

      <div className={styles.imageWrap}>
        <img src={product.imageUrl} alt={product.name} className={styles.image} />
      </div>

      <div className={styles.ratingRow}>
        <StarRating rating={product.rating} size={15} />
        <span className={styles.ratingText}>
          {product.rating.toFixed(1)} ({product.reviewsCount})
        </span>
      </div>

      <h3 className={styles.title}>{product.name}</h3>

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
        onClick={handleAddToCartClick}
      >
        <ShoppingCart size={16} />
        <span>{t.common.addToCart}</span>
        <ArrowRight size={15} />
      </button>
    </article>
  );
}