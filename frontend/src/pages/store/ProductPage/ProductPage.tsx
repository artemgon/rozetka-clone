import { useEffect, useMemo, useRef, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import {
  ArrowDown,
  ArrowLeft,
  ArrowRight,
  Check,
  ChevronDown,
  ChevronLeft,
  ChevronRight,
  ChevronUp,
  Heart,
  MapPin,
  MessageSquare,
  Plus,
  ShieldCheck,
  ShoppingCart,
  Star,
  X,
} from 'lucide-react';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { resolveImageUrl } from '@/shared/lib/imageUrl';
import { StarRating } from '@/shared/ui/StarRating/StarRating';
import {
  fetchProducts,
  mapProductToCard,
  type ApiProduct,
} from '@/features/catalog/api/catalogApi';
import {
  ProductCard,
  type ProductCardItem,
} from '@/features/catalog/ui/ProductCard/ProductCard';
import { useWishlist } from '@/features/wishlist/model/useWishlist';
import { useCart } from '@/features/cart/model/useCart';
import styles from './ProductPage.module.css';
import wishlistStyles from '@/features/wishlist/ui/WishlistButton.module.css';

const COLORS = [
  { id: 'black', labelUa: 'чорний', labelEn: 'black', hex: '#111827' },
  { id: 'blue', labelUa: 'блакитний', labelEn: 'blue', hex: '#cbd5e1' },
  { id: 'green', labelUa: 'зелений', labelEn: 'green', hex: '#bccab8' },
  { id: 'pink', labelUa: 'рожевий', labelEn: 'pink', hex: '#e5c4c8' },
  { id: 'yellow', labelUa: 'жовтий', labelEn: 'yellow', hex: '#ebe4be' },
];

const STORAGE_OPTIONS = ['128 GB', '256 GB', '512 GB'];
const CITIES = ['Вінниця', 'Київ', 'Одеса', 'Харків', 'Львів'];

const REVIEW_AVATARS = Array.from(
  { length: 14 },
  (_, i) => `/images/avatars/avatar-${i + 1}.jpg`
);

type SortOption = 'newest' | 'highest' | 'lowest';

interface ReviewItem {
  id: number;
  author: string;
  rating: number;
  date: string;
  timestamp: number;
  avatar: string;
  text: string;
}

const ALL_REVIEWS: ReviewItem[] = [
  {
    id: 1,
    author: 'Богдана',
    rating: 5,
    date: '16 листопада 2026',
    timestamp: 1794787200000,
    avatar: REVIEW_AVATARS[0],
    text: 'На мій погляд, одна з найкращих моделей у лінійці. Якість та ергономіка на висоті, працює дуже швидко.',
  },
  {
    id: 2,
    author: 'Віталій',
    rating: 5,
    date: '14 листопада 2026',
    timestamp: 1794614400000,
    avatar: REVIEW_AVATARS[1],
    text: 'Телефоном задоволений, привезли швидко в обіцяні терміни.',
  },
  {
    id: 3,
    author: 'Анастасія',
    rating: 4,
    date: '12 листопада 2026',
    timestamp: 1794441600000,
    avatar: REVIEW_AVATARS[2],
    text: 'Телефон супер, чудова камера та яскравий екран. Батарея впевнено тримає весь день.',
  },
  {
    id: 4,
    author: 'Марина',
    rating: 4,
    date: '11 листопада 2026',
    timestamp: 1794355200000,
    avatar: REVIEW_AVATARS[3],
    text: 'Ідеальний баланс ціни та функціональності. Процесор швидкий, не гріється навіть при навантаженні. Рекомендую!',
  },
  {
    id: 5,
    author: 'Сергій',
    rating: 3,
    date: '9 листопада 2026',
    timestamp: 1794182400000,
    avatar: REVIEW_AVATARS[4],
    text: 'Нормальний смартфон, але очікував трохи кращу автономність при активному використанні камери.',
  },
  {
    id: 6,
    author: 'Дмитро',
    rating: 2,
    date: '5 листопада 2026',
    timestamp: 1793836800000,
    avatar: REVIEW_AVATARS[5],
    text: 'Комплектація бідна — у коробці немає блоку живлення, довелося докуповувати окремо.',
  },
  {
    id: 7,
    author: 'Ірина',
    rating: 5,
    date: '2 листопада 2026',
    timestamp: 1793577600000,
    avatar: REVIEW_AVATARS[6],
    text: 'Дуже приємний дисплей і звук. Користуюся вже два тижні — жодних нарікань.',
  },
  {
    id: 8,
    author: 'Олександр',
    rating: 1,
    date: '28 жовтня 2026',
    timestamp: 1793145600000,
    avatar: REVIEW_AVATARS[7],
    text: 'Доставка затрималася на два дні, а на коробці була невелика вмʼятина. Сам телефон поки працює нормально.',
  },
];

function AvatarImage({ src, name }: { src: string; name: string }) {
  const [failed, setFailed] = useState(false);

  if (failed) {
    return (
      <span className={styles.reviewAvatarFallback}>
        {name.slice(0, 1).toUpperCase()}
      </span>
    );
  }

  return (
    <img
      src={src}
      alt={name}
      className={styles.reviewAvatar}
      onError={() => setFailed(true)}
    />
  );
}

function getGalleryImages(product: ApiProduct): string[] {
  const baseUrls =
    product.images?.length > 0
      ? product.images.map((img) => resolveImageUrl(img.imageUrl))
      : ['/images/products/placeholder.png'];

  const seed = String(product.id)
    .split('')
    .reduce((acc, ch) => acc + ch.charCodeAt(0), 0);
  const targetCount = 3 + (seed % 6);

  const result: string[] = [];
  for (let i = 0; i < targetCount; i++) {
    result.push(baseUrls[i % baseUrls.length]);
  }
  return result;
}

function getDescriptionImageUrl(product: ApiProduct, fallbackUrl: string): string {
  const rawUrl = product.images?.[0]?.imageUrl ?? '';
  if (!rawUrl.includes('/phones/')) {
    return fallbackUrl;
  }
  const descRawUrl = rawUrl.replace(/(\.[^/.]+)$/, '-desc$1');
  return resolveImageUrl(descRawUrl);
}

export function ProductPage() {
  const { productId } = useParams<{ productId: string }>();
  const { language } = useTranslation();
  const { isInWishlist, toggleWishlist } = useWishlist();
  const { addToCart } = useCart();
  const thumbsRef = useRef<HTMLDivElement>(null);

  const [product, setProduct] = useState<ApiProduct | null>(null);
  const [related, setRelated] = useState<ProductCardItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  const [activeTab, setActiveTab] = useState<'about' | 'specs' | 'desc' | 'reviews'>('about');
  const [selectedColor, setSelectedColor] = useState(COLORS[0]);
  const [selectedStorage, setSelectedStorage] = useState(STORAGE_OPTIONS[0]);
  const [activeImageIndex, setActiveImageIndex] = useState(0);
  const [isGalleryModalOpen, setIsGalleryModalOpen] = useState(false);

  const [selectedCity, setSelectedCity] = useState('Вінниця');
  const [isCityModalOpen, setIsCityModalOpen] = useState(false);

  const [showAllSpecs, setShowAllSpecs] = useState(false);
  const [sortBy, setSortBy] = useState<SortOption>('newest');
  const [isSortOpen, setIsSortOpen] = useState(false);
  const [visibleReviewsCount, setVisibleReviewsCount] = useState(5);

  const [isReviewModalOpen, setIsReviewModalOpen] = useState(false);
  const [isReviewSubmitted, setIsReviewSubmitted] = useState(false);
  const [reviewRating, setReviewRating] = useState(0);
  const [hoveredRating, setHoveredRating] = useState(0);
  const [reviewName, setReviewName] = useState('');
  const [reviewText, setReviewText] = useState('');
  const [reviewPros, setReviewPros] = useState('');
  const [reviewCons, setReviewCons] = useState('');
  const [reviewFiles, setReviewFiles] = useState<File[]>([]);
  const [reviewErrors, setReviewErrors] = useState<{
    rating?: string;
    name?: string;
    text?: string;
    files?: string;
  }>({});

  useEffect(() => {
    let isCancelled = false;
    window.scrollTo({ top: 0, behavior: 'smooth' });

    fetchProducts({ pageNumber: 1, pageSize: 50 })
      .then((res) => {
        if (isCancelled) return;
        const found = res.items.find((p) => String(p.id) === productId) ?? null;
        setProduct(found);

        setActiveImageIndex(0);
        setShowAllSpecs(false);
        setVisibleReviewsCount(5);
        setSortBy('newest');

        const otherItems = res.items
          .filter((p) => String(p.id) !== productId)
          .slice(0, 4)
          .map((item) => mapProductToCard(item, language));
        setRelated(otherItems);
      })
      .catch((err) => {
        if (!isCancelled) console.error('Помилка завантаження товару:', err);
      })
      .finally(() => {
        if (!isCancelled) setIsLoading(false);
      });

    return () => {
      isCancelled = true;
    };
  }, [productId, language]);

  const scrollToSection = (id: 'about' | 'specs' | 'desc' | 'reviews') => {
    setActiveTab(id);
    const el = document.getElementById(`section-${id}`);
    if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
  };

  const openReviewModal = () => {
    setIsReviewSubmitted(false);
    setReviewErrors({});
    setIsReviewModalOpen(true);
  };

  const closeReviewModal = () => {
    setIsReviewModalOpen(false);
    setIsReviewSubmitted(false);
    setReviewRating(0);
    setHoveredRating(0);
    setReviewName('');
    setReviewText('');
    setReviewPros('');
    setReviewCons('');
    setReviewFiles([]);
    setReviewErrors({});
  };

  const handleFilesChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selected = Array.from(e.target.files ?? []);
    if (selected.length === 0) return;

    const allowedTypes = ['image/jpeg', 'image/png'];
    const hasInvalid = selected.some((file) => !allowedTypes.includes(file.type));
    if (hasInvalid) {
      setReviewErrors((prev) => ({
        ...prev,
        files: 'Додайте фото у форматі JPG або PNG',
      }));
      e.target.value = '';
      return;
    }

    if (reviewFiles.length + selected.length > 5) {
      setReviewErrors((prev) => ({
        ...prev,
        files: 'Можна додати не більше 5 фото',
      }));
      e.target.value = '';
      return;
    }

    setReviewFiles((prev) => [...prev, ...selected]);
    setReviewErrors((prev) => ({ ...prev, files: undefined }));
    e.target.value = '';
  };

  const handleSubmitReview = (e: React.FormEvent) => {
    e.preventDefault();
    const nextErrors: typeof reviewErrors = {};

    if (reviewRating === 0) nextErrors.rating = 'Оберіть оцінку товару';
    if (!reviewName.trim()) nextErrors.name = 'Вкажіть імʼя';
    if (!reviewText.trim()) nextErrors.text = 'Напишіть, будь ласка, відгук';

    if (Object.keys(nextErrors).length > 0) {
      setReviewErrors(nextErrors);
      return;
    }

    setReviewErrors({});
    setIsReviewSubmitted(true);
  };

  const productReviews = useMemo(() => {
    if (!product) return [];
    const seed = String(product.id)
      .split('')
      .reduce((acc, ch) => acc + ch.charCodeAt(0), 0);
    const count = seed % 2 === 0 ? ALL_REVIEWS.length : 4;
    const base = ALL_REVIEWS.slice(0, count).map((review, index) => ({
      ...review,
      avatar: REVIEW_AVATARS[(index * 3 + seed) % REVIEW_AVATARS.length],
    }));

    if (sortBy === 'highest') return [...base].sort((a, b) => b.rating - a.rating);
    if (sortBy === 'lowest') return [...base].sort((a, b) => a.rating - b.rating);
    return [...base].sort((a, b) => b.timestamp - a.timestamp);
  }, [product, sortBy]);

  if (isLoading) {
    return (
      <div className={`container ${styles.page}`}>
        <p>{language === 'ua' ? 'Завантаження товару...' : 'Loading product...'}</p>
      </div>
    );
  }

  if (!product) {
    return (
      <div className={`container ${styles.page}`}>
        <h1 className={styles.title}>
          {language === 'ua' ? 'Товар не знайдено' : 'Product not found'}
        </h1>
        <Link to="/catalog" className={styles.breadcrumbLink}>
          {language === 'ua' ? 'Повернутися до каталогу' : 'Back to catalog'}
        </Link>
      </div>
    );
  }

  const title = language === 'en' && product.nameEn ? product.nameEn : product.name;
  const description =
    language === 'en' && product.descriptionEn
      ? product.descriptionEn
      : product.description ||
        `${title} поєднує стильний дизайн, високу продуктивність та сучасні технології. Зручний дисплей, швидка робота у щоденних задачах та надійний захист роблять цю модель чудовим вибором на кілька років.`;

  const images = getGalleryImages(product);
  const mainImgFallback = images[0];
  const descImgUrl = getDescriptionImageUrl(product, mainImgFallback);

  const isLiked = isInWishlist(String(product.id));

  const scrollThumbs = (direction: 'left' | 'right') => {
    const nextIndex =
      direction === 'left'
        ? Math.max(0, activeImageIndex - 1)
        : Math.min(images.length - 1, activeImageIndex + 1);

    setActiveImageIndex(nextIndex);

    const container = thumbsRef.current;
    if (!container) return;
    const activeThumb = container.children[nextIndex] as HTMLElement | undefined;
    activeThumb?.scrollIntoView({
      behavior: 'smooth',
      inline: 'nearest',
      block: 'nearest',
    });
  };

  const isPhone = product.images?.[0]?.imageUrl?.includes('/phones/');
  const fullSpecs = isPhone
    ? [
        { name: language === 'ua' ? 'Діагональ екрана' : 'Screen size', value: '6,1"' },
        { name: language === 'ua' ? "Вбудована пам'ять" : 'Storage', value: selectedStorage },
        { name: language === 'ua' ? 'Бренд' : 'Brand', value: product.brandName || 'Apple' },
        { name: language === 'ua' ? 'Основна камера' : 'Main camera', value: '48 + 12 Мп' },
        { name: language === 'ua' ? 'Ємність акумулятора' : 'Battery', value: '3349 мА·ч' },
        { name: language === 'ua' ? 'Тип екрану' : 'Display type', value: 'Super Retina XDR / AMOLED' },
        { name: language === 'ua' ? 'Фронтальна камера' : 'Front camera', value: '12 Мп' },
        { name: language === 'ua' ? 'Захист корпусу' : 'Protection', value: 'IP68' },
        { name: language === 'ua' ? 'Кількість SIM-карт' : 'SIM cards', value: '1 (Nano-SIM) + eSIM' },
        { name: language === 'ua' ? 'Бездротові технології' : 'Connectivity', value: '5G, Wi-Fi 6, Bluetooth 5.3, NFC' },
      ]
    : [
        { name: language === 'ua' ? 'Бренд' : 'Brand', value: product.brandName || 'Lumo' },
        { name: language === 'ua' ? 'Артикул' : 'SKU', value: product.sku },
        { name: language === 'ua' ? 'Гарантія' : 'Warranty', value: '12 місяців' },
      ];

  const hasMoreSpecs = fullSpecs.length > 6;
  const visibleSpecs = showAllSpecs ? fullSpecs : fullSpecs.slice(0, 6);

  const inStock = product.stockQuantity > 0;
  const formatPrice = (val: number) => `${val.toLocaleString('uk-UA')} ₴`;

  const sortLabels: Record<SortOption, string> = {
    newest: language === 'ua' ? 'Спочатку нові' : 'Newest first',
    highest: language === 'ua' ? 'З найвищою оцінкою' : 'Highest rated',
    lowest: language === 'ua' ? 'З найнижчою оцінкою' : 'Lowest rated',
  };

  const displayRating = hoveredRating || reviewRating;

  return (
    <div className={`container ${styles.page}`}>
      <nav className={styles.breadcrumbs} aria-label="Breadcrumb">
        <Link to="/" className={styles.breadcrumbLink}>
          {language === 'ua' ? 'Головна' : 'Home'}
        </Link>
        <span>/</span>
        <Link to="/catalog" className={styles.breadcrumbLink}>
          {language === 'ua' ? 'Каталог' : 'Catalog'}
        </Link>
        <span>/</span>
        <span className={styles.breadcrumbCurrent}>{title}</span>
      </nav>

      <h1 className={styles.title}>{title}</h1>

      <div className={styles.tabs}>
        <button
          type="button"
          className={`${styles.tabBtn} ${activeTab === 'about' ? styles.tabBtnActive : ''}`}
          onClick={() => scrollToSection('about')}
        >
          {language === 'ua' ? 'Про товар' : 'Overview'}
        </button>
        <button
          type="button"
          className={`${styles.tabBtn} ${activeTab === 'specs' ? styles.tabBtnActive : ''}`}
          onClick={() => scrollToSection('specs')}
        >
          {language === 'ua' ? 'Характеристики' : 'Specifications'}
        </button>
        <button
          type="button"
          className={`${styles.tabBtn} ${activeTab === 'desc' ? styles.tabBtnActive : ''}`}
          onClick={() => scrollToSection('desc')}
        >
          {language === 'ua' ? 'Опис' : 'Description'}
        </button>
        <button
          type="button"
          className={`${styles.tabBtn} ${activeTab === 'reviews' ? styles.tabBtnActive : ''}`}
          onClick={() => scrollToSection('reviews')}
        >
          {language === 'ua' ? 'Відгуки' : 'Reviews'}
        </button>
      </div>

      <section id="section-about" className={styles.heroGrid}>
        <div className={styles.galleryCol}>
          <div
            className={styles.mainImageWrap}
            onClick={() => setIsGalleryModalOpen(true)}
            role="button"
            tabIndex={0}
            aria-label="Open gallery"
            onKeyDown={(e) => {
              if (e.key === 'Enter' || e.key === ' ') setIsGalleryModalOpen(true);
            }}
          >
            <img
              src={images[activeImageIndex] || images[0]}
              alt={title}
              className={styles.mainImage}
              onError={(e) => {
                e.currentTarget.src = '/images/products/placeholder.png';
              }}
            />
          </div>

          <div className={styles.thumbsCarouselWrap}>
            {images.length >= 7 && (
              <button
                type="button"
                className={styles.carouselArrow}
                onClick={() => scrollThumbs('left')}
                aria-label="Scroll left"
                disabled={activeImageIndex === 0}
              >
                <ChevronLeft size={16} />
              </button>
            )}
            <div ref={thumbsRef} className={styles.thumbnails}>
              {images.map((src, idx) => (
                <button
                  key={`${src}-${idx}`}
                  type="button"
                  className={`${styles.thumbBtn} ${
                    activeImageIndex === idx ? styles.thumbBtnActive : ''
                  }`}
                  onClick={() => setActiveImageIndex(idx)}
                >
                  <img src={src} alt={`${title} ${idx + 1}`} className={styles.thumbImg} />
                </button>
              ))}
            </div>
            {images.length >= 7 && (
              <button
                type="button"
                className={styles.carouselArrow}
                onClick={() => scrollThumbs('right')}
                aria-label="Scroll right"
                disabled={activeImageIndex === images.length - 1}
              >
                <ChevronRight size={16} />
              </button>
            )}
          </div>
        </div>

        <div className={styles.infoCol}>
          <div className={styles.metaRow}>
            <div className={styles.ratingWrap}>
              <StarRating rating={product.averageRating} size={16} />
              <span className={styles.ratingValue}>{product.averageRating.toFixed(1)}</span>
              <button
                type="button"
                onClick={() => scrollToSection('reviews')}
                className={styles.reviewsLink}
              >
                ({product.reviewsCount} {language === 'ua' ? 'відгуків' : 'reviews'})
              </button>
            </div>
            <span className={styles.sku}>
              {language === 'ua' ? 'Код' : 'SKU'} {product.sku}
            </span>
          </div>

          <div className={`${styles.stock} ${!inStock ? styles.stockOut : ''}`}>
            <span className={styles.stockDot} />
            {inStock
              ? language === 'ua'
                ? 'Є в наявності'
                : 'In stock'
              : language === 'ua'
                ? 'Немає в наявності'
                : 'Out of stock'}
          </div>

          <div className={styles.optionGroup}>
            <span className={styles.optionLabel}>
              {language === 'ua' ? 'Колір:' : 'Color:'}{' '}
              <strong>{language === 'ua' ? selectedColor.labelUa : selectedColor.labelEn}</strong>
            </span>
            <div className={styles.colorSwatches}>
              {COLORS.map((color) => (
                <button
                  key={color.id}
                  type="button"
                  className={`${styles.colorSwatch} ${
                    selectedColor.id === color.id ? styles.colorSwatchActive : ''
                  }`}
                  onClick={() => setSelectedColor(color)}
                  aria-label={color.labelEn}
                >
                  <span className={styles.colorDot} style={{ background: color.hex }} />
                </button>
              ))}
            </div>
          </div>

          <div className={styles.optionGroup}>
            <span className={styles.optionLabel}>
              {language === 'ua' ? "Вбудована пам'ять" : 'Storage'}
            </span>
            <div className={styles.storageList}>
              {STORAGE_OPTIONS.map((opt) => (
                <button
                  key={opt}
                  type="button"
                  className={`${styles.storageBtn} ${
                    selectedStorage === opt ? styles.storageBtnActive : ''
                  }`}
                  onClick={() => setSelectedStorage(opt)}
                >
                  {opt}
                </button>
              ))}
            </div>
          </div>

          <div className={styles.priceBlock}>
            {product.oldPrice && product.oldPrice > product.price && (
              <span className={styles.oldPrice}>{formatPrice(product.oldPrice)}</span>
            )}
            <span className={styles.price}>{formatPrice(product.price)}</span>
          </div>

          <div className={styles.actionsRow}>
            <button
              type="button"
              className={styles.addToCartBtn}
              onClick={() =>
                addToCart({
                  id: `${product.id}-${selectedColor.id}-${selectedStorage}`,
                  productId: String(product.id),
                  name: product.name,
                  nameEn: product.nameEn ?? undefined,
                  price: product.price,
                  oldPrice: product.oldPrice ?? undefined,
                  imageUrl: images[0],
                  rating: product.averageRating,
                  selectedColor:
                    language === 'ua' ? selectedColor.labelUa : selectedColor.labelEn,
                  selectedStorage,
                })
              }
            >
              <ShoppingCart size={18} />
              <span>{language === 'ua' ? 'До кошика' : 'Add to cart'}</span>
            </button>
            <button
              type="button"
              className={`${styles.wishlistBtn} ${wishlistStyles.wishlistBtn} ${
                isLiked ? wishlistStyles.wishlistActive : ''
              }`}
              aria-label="Wishlist"
              aria-pressed={isLiked}
              onClick={() =>
                toggleWishlist({
                  id: String(product.id),
                  name: product.name,
                  nameEn: product.nameEn ?? undefined,
                  price: product.price,
                  imageUrl: images[0],
                })
              }
            >
              <Heart
                size={20}
                className={wishlistStyles.heartIcon}
                fill={isLiked ? '#ef4444' : 'none'}
                stroke={isLiked ? '#ef4444' : 'currentColor'}
              />
            </button>
          </div>

          <div className={styles.installmentText}>
            {language === 'ua'
              ? `Оплата частинами: від ${Math.round(product.price / 6).toLocaleString('uk-UA')} ₴/міс. на 6 платежів`
              : `Installments: from ${Math.round(product.price / 6).toLocaleString('uk-UA')} ₴/mo. for 6 months`}
          </div>

          <div className={styles.deliveryBox}>
            <button
              type="button"
              className={styles.deliveryHeader}
              onClick={() => setIsCityModalOpen(true)}
            >
              <span className={styles.deliveryCity}>
                <MapPin size={18} />
                <span>{language === 'ua' ? 'Доставка в' : 'Delivery to'}</span>
                <span className={styles.cityName}>{selectedCity}</span>
              </span>
              <ChevronRight size={18} />
            </button>

            <div className={styles.deliveryRow}>
              <span className={styles.deliveryMethod}>
                <img
                  src="/images/icons/nova-poshta.png"
                  alt="Нова пошта"
                  className={styles.npIcon}
                  onError={(e) => {
                    e.currentTarget.style.display = 'none';
                  }}
                />
                <span>{language === 'ua' ? 'У відділення Нової пошти' : 'Nova Poshta branch'}</span>
              </span>
              <span className={styles.deliveryMeta}>
                {language === 'ua' ? 'Орієнтовно 1–3 дні' : 'Est. 1–3 days'}
              </span>
              <span className={styles.deliveryMeta}>
                {language === 'ua' ? 'За тарифами перевізника' : 'Carrier rates'}
              </span>
            </div>

            <div className={styles.deliveryRow}>
              <span className={styles.deliveryMethod}>
                <img
                  src="/images/icons/nova-poshta.png"
                  alt="Нова пошта"
                  className={styles.npIcon}
                  onError={(e) => {
                    e.currentTarget.style.display = 'none';
                  }}
                />
                <span>{language === 'ua' ? "Кур'єром Нової пошти" : 'Nova Poshta courier'}</span>
              </span>
              <span className={styles.deliveryMeta}>
                {language === 'ua' ? 'Орієнтовно 1–3 дні' : 'Est. 1–3 days'}
              </span>
              <span className={styles.deliveryMeta}>
                {language === 'ua' ? 'За тарифами перевізника' : 'Carrier rates'}
              </span>
            </div>

            <div className={styles.warrantyRow}>
              <ShieldCheck size={15} color="#47714b" />
              <span>
                {language === 'ua'
                  ? 'Офіційна гарантія 12 місяців • Повернення 14 днів'
                  : 'Official 12-month warranty • 14-day return'}
              </span>
            </div>
          </div>
        </div>
      </section>

      <section id="section-specs" className={styles.section}>
        <h2 className={styles.sectionTitle}>
          {language === 'ua' ? 'Характеристики' : 'Specifications'}
        </h2>
        <table className={styles.specsTable}>
          <tbody>
            {visibleSpecs.map((spec) => (
              <tr key={spec.name} className={styles.specsRow}>
                <td className={styles.specName}>{spec.name}</td>
                <td className={styles.specValue}>{spec.value}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {hasMoreSpecs && (
          <div className={styles.showMoreCenter}>
            <button
              type="button"
              className={styles.textActionBtn}
              onClick={() => setShowAllSpecs((prev) => !prev)}
            >
              <span>
                {showAllSpecs
                  ? language === 'ua'
                    ? 'Згорнути характеристики'
                    : 'Collapse specifications'
                  : language === 'ua'
                    ? 'Усі характеристики'
                    : 'All specifications'}
              </span>
              <ArrowDown
                size={14}
                style={{
                  transform: showAllSpecs ? 'rotate(180deg)' : 'none',
                  transition: 'transform 0.2s',
                }}
              />
            </button>
          </div>
        )}
      </section>

      <section id="section-desc" className={styles.section}>
        <h2 className={styles.sectionTitle}>
          {language === 'ua' ? 'Опис' : 'Description'}
        </h2>
        <p className={styles.descriptionText}>{description}</p>
        <div className={styles.descImageWrap}>
          <img
            src={descImgUrl}
            alt={title}
            className={styles.descImage}
            onError={(e) => {
              e.currentTarget.src = mainImgFallback;
            }}
          />
        </div>
      </section>

      <section id="section-reviews" className={styles.section}>
        <div className={styles.reviewsTopBar}>
          <div className={styles.reviewsLeft}>
            <h2 className={styles.sectionTitle} style={{ margin: 0 }}>
              {language === 'ua' ? 'Відгуки' : 'Reviews'}
            </h2>
            {productReviews.length > 0 && (
              <div className={styles.ratingSummary}>
                <span className={styles.bigRating}>{product.averageRating.toFixed(1)}</span>
                <StarRating rating={product.averageRating} size={18} />
                <span className={styles.reviewsCountDivider}>
                  ({product.reviewsCount} {language === 'ua' ? 'відгуків' : 'reviews'})
                </span>
              </div>
            )}
          </div>

          <div className={styles.reviewsRight}>
            <button
              type="button"
              className={styles.leaveReviewBtn}
              onClick={openReviewModal}
            >
              {language === 'ua' ? 'Залишити відгук' : 'Write a review'}
            </button>

            {productReviews.length > 0 && (
              <div className={styles.sortWrap}>
                <button
                  type="button"
                  className={`${styles.sortTrigger} ${isSortOpen ? styles.sortTriggerActive : ''}`}
                  onClick={() => setIsSortOpen((prev) => !prev)}
                >
                  <span>{sortLabels[sortBy]}</span>
                  {isSortOpen ? <ChevronUp size={16} /> : <ChevronDown size={16} />}
                </button>
                {isSortOpen && (
                  <div className={styles.sortDropdown}>
                    {(['newest', 'highest', 'lowest'] as SortOption[]).map((opt) => (
                      <button
                        key={opt}
                        type="button"
                        className={`${styles.sortOption} ${
                          sortBy === opt ? styles.sortOptionActive : ''
                        }`}
                        onClick={() => {
                          setSortBy(opt);
                          setIsSortOpen(false);
                        }}
                      >
                        {sortLabels[opt]}
                      </button>
                    ))}
                  </div>
                )}
              </div>
            )}
          </div>
        </div>

        {productReviews.length === 0 ? (
          <div className={styles.noReviewsBox}>
            <MessageSquare size={28} color="#173f35" />
            <strong>{language === 'ua' ? 'Поки що немає відгуків' : 'No reviews yet'}</strong>
            <span style={{ fontSize: 13, color: '#7c8580' }}>
              {language === 'ua'
                ? 'Купували цей товар? Поділіться враженнями та допоможіть іншим зробити вибір.'
                : 'Bought this product? Share your experience to help others.'}
            </span>
            <button
              type="button"
              className={styles.leaveReviewBtn}
              onClick={openReviewModal}
            >
              {language === 'ua' ? 'Залишити перший відгук' : 'Leave the first review'}
            </button>
          </div>
        ) : (
          <>
            <div className={styles.reviewsList}>
              {productReviews.slice(0, visibleReviewsCount).map((review) => (
                <article key={review.id} className={styles.reviewItem}>
                  <AvatarImage src={review.avatar} name={review.author} />
                  <div className={styles.reviewBody}>
                    <div className={styles.reviewTop}>
                      <span className={styles.reviewAuthor}>{review.author}</span>
                      <span className={styles.reviewDate}>{review.date}</span>
                    </div>
                    <div className={styles.reviewStarsRow}>
                      <StarRating rating={review.rating} size={14} />
                      <span className={styles.reviewRatingNum}>
                        {review.rating.toFixed(1)}
                      </span>
                    </div>
                    <p className={styles.reviewText}>{review.text}</p>
                  </div>
                </article>
              ))}
            </div>

            {productReviews.length > visibleReviewsCount && (
              <div className={styles.showMoreCenter}>
                <button
                  type="button"
                  className={styles.showMoreReviewsBtn}
                  onClick={() => setVisibleReviewsCount((prev) => prev + 4)}
                >
                  {language === 'ua' ? 'Показати ще' : 'Show more'}
                </button>
              </div>
            )}
          </>
        )}
      </section>

      <section className={styles.section}>
        <div className={styles.relatedHeader}>
          <h2 className={styles.sectionTitle} style={{ margin: 0 }}>
            {language === 'ua' ? 'З цим також купують' : 'Frequently bought together'}
          </h2>
          <Link to="/catalog" className={styles.relatedLink}>
            <span>{language === 'ua' ? 'До каталогу' : 'Go to catalog'}</span>
            <ArrowRight size={15} />
          </Link>
        </div>
        <div className={styles.relatedGrid}>
          {related.map((item) => (
            <ProductCard key={item.id} product={item} />
          ))}
        </div>
      </section>

      {isGalleryModalOpen && (
        <div
          className={styles.modalOverlay}
          onClick={() => setIsGalleryModalOpen(false)}
        >
          <div
            className={styles.galleryModalBox}
            onClick={(e) => e.stopPropagation()}
          >
            <div className={styles.galleryModalHeader}>
              <h3 className={styles.galleryModalTitle}>{title}</h3>
              <button
                type="button"
                onClick={() => setIsGalleryModalOpen(false)}
                style={{ background: 'none', border: 'none', cursor: 'pointer' }}
                aria-label="Close gallery"
              >
                <X size={20} color="#173f35" />
              </button>
            </div>

            <div className={styles.galleryModalBody}>
              <button
                type="button"
                className={styles.galleryNavBtn}
                onClick={() => setActiveImageIndex((prev) => Math.max(0, prev - 1))}
                disabled={activeImageIndex === 0}
                aria-label="Previous image"
              >
                <ArrowLeft size={18} />
              </button>

              <div className={styles.galleryModalImageWrap}>
                <img
                  src={images[activeImageIndex] || images[0]}
                  alt={`${title} ${activeImageIndex + 1}`}
                  className={styles.galleryModalImage}
                />
              </div>

              <button
                type="button"
                className={styles.galleryNavBtn}
                onClick={() =>
                  setActiveImageIndex((prev) => Math.min(images.length - 1, prev + 1))
                }
                disabled={activeImageIndex === images.length - 1}
                aria-label="Next image"
              >
                <ArrowRight size={18} />
              </button>
            </div>

            <div className={styles.galleryModalThumbs}>
              {images.map((src, idx) => (
                <button
                  key={`modal-${src}-${idx}`}
                  type="button"
                  className={`${styles.thumbBtn} ${
                    activeImageIndex === idx ? styles.thumbBtnActive : ''
                  }`}
                  onClick={() => setActiveImageIndex(idx)}
                >
                  <img src={src} alt={`${title} ${idx + 1}`} className={styles.thumbImg} />
                </button>
              ))}
            </div>

            <p className={styles.galleryCounter}>
              {activeImageIndex + 1}/{images.length}
            </p>
          </div>
        </div>
      )}

      {isCityModalOpen && (
        <div
          className={styles.modalOverlay}
          onClick={() => setIsCityModalOpen(false)}
        >
          <div className={styles.modalBox} onClick={(e) => e.stopPropagation()}>
            <div className={styles.modalHeader}>
              <h3>{language === 'ua' ? 'Виберіть своє місто' : 'Select your city'}</h3>
              <button
                type="button"
                onClick={() => setIsCityModalOpen(false)}
                style={{ background: 'none', border: 'none', cursor: 'pointer' }}
              >
                <X size={20} color="#173f35" />
              </button>
            </div>

            <p style={{ fontSize: 13, color: '#202c29', margin: '0 0 14px' }}>
              {language === 'ua'
                ? 'Вкажіть ваш населений пункт, щоб бачити актуальні ціни, наявність товарів та доступні способи доставки'
                : 'Select your city to see current prices, availability and delivery options'}
            </p>

            <div className={styles.fieldGroup} style={{ marginBottom: 4 }}>
              <label className={styles.fieldLabel}>
                {language === 'ua' ? 'Населений пункт' : 'City'}
              </label>
              <input
                type="text"
                className={styles.inputControl}
                value={selectedCity}
                onChange={(e) => setSelectedCity(e.target.value)}
              />
            </div>

            <div className={styles.cityChipsRow}>
              {CITIES.map((city) => (
                <button
                  key={city}
                  type="button"
                  className={`${styles.cityChip} ${
                    selectedCity === city ? styles.cityChipActive : ''
                  }`}
                  onClick={() => setSelectedCity(city)}
                >
                  {city}
                </button>
              ))}
            </div>

            <div className={styles.closeCityFooter}>
              <button
                type="button"
                className={styles.cancelBtn}
                style={{ padding: '0 24px' }}
                onClick={() => setIsCityModalOpen(false)}
              >
                {language === 'ua' ? 'Закрити' : 'Close'}
              </button>
            </div>
          </div>
        </div>
      )}

      {isReviewModalOpen && (
        <div className={styles.modalOverlay} onClick={closeReviewModal}>
          <div
            className={styles.reviewModalBox}
            onClick={(e) => e.stopPropagation()}
          >
            {isReviewSubmitted ? (
              <div className={styles.successState}>
                <span className={styles.successIconCircle}>
                  <Check size={28} strokeWidth={2.5} />
                </span>
                <h3 style={{ margin: '4px 0 0', fontSize: 22, color: '#173f35' }}>
                  Дякуємо за відгук!
                </h3>
                <p style={{ margin: 0, fontSize: 14, color: '#7c8580', maxWidth: 320 }}>
                  Ваш відгук надіслано на перевірку. Він зʼявиться на сторінці товару після
                  модерації
                </p>
                <button
                  type="button"
                  className={styles.leaveReviewBtn}
                  style={{ width: '100%', marginTop: 12 }}
                  onClick={closeReviewModal}
                >
                  Готово
                </button>
              </div>
            ) : (
              <form onSubmit={handleSubmitReview} noValidate>
                <div className={styles.modalHeader}>
                  <h3>Залишити відгук</h3>
                  <button
                    type="button"
                    onClick={closeReviewModal}
                    style={{ background: 'none', border: 'none', cursor: 'pointer' }}
                  >
                    <X size={20} color="#173f35" />
                  </button>
                </div>

                <div className={styles.reviewProductPreview}>
                  <img
                    src={images[0]}
                    alt={title}
                    className={styles.reviewProductThumb}
                  />
                  <span className={styles.reviewProductName}>{title}</span>
                </div>

                <div className={styles.fieldGroup}>
                  <div className={styles.ratingInputRow}>
                    <div>
                      <span className={styles.fieldLabel}>
                        Ваша оцінка<span className={styles.requiredStar}>*</span>
                      </span>
                      <span className={styles.uploadHint}>Оцініть товар</span>
                    </div>
                    <div
                      className={styles.interactiveStars}
                      onMouseLeave={() => setHoveredRating(0)}
                    >
                      {[1, 2, 3, 4, 5].map((starValue) => {
                        const isFilled = starValue <= displayRating;
                        return (
                          <button
                            key={starValue}
                            type="button"
                            className={styles.starBtn}
                            onMouseEnter={() => setHoveredRating(starValue)}
                            onClick={() => {
                              setReviewRating(starValue);
                              setReviewErrors((prev) => ({ ...prev, rating: undefined }));
                            }}
                            aria-label={`Rate ${starValue}`}
                          >
                            <Star
                              size={28}
                              color="#e0a943"
                              fill={isFilled ? '#e0a943' : 'none'}
                              strokeWidth={1.6}
                            />
                          </button>
                        );
                      })}
                    </div>
                  </div>
                  {reviewErrors.rating && (
                    <p className={styles.fieldErrorText}>{reviewErrors.rating}</p>
                  )}
                </div>

                <div className={styles.fieldGroup}>
                  <label className={styles.fieldLabel}>
                    Ваше імʼя<span className={styles.requiredStar}>*</span>
                  </label>
                  <input
                    type="text"
                    className={`${styles.inputControl} ${
                      reviewErrors.name ? styles.controlError : ''
                    }`}
                    placeholder="Введіть імʼя"
                    value={reviewName}
                    onChange={(e) => {
                      setReviewName(e.target.value);
                      if (e.target.value.trim()) {
                        setReviewErrors((prev) => ({ ...prev, name: undefined }));
                      }
                    }}
                  />
                  {reviewErrors.name && (
                    <p className={styles.fieldErrorText}>{reviewErrors.name}</p>
                  )}
                </div>

                <div className={styles.fieldGroup}>
                  <label className={styles.fieldLabel}>
                    Ваш відгук<span className={styles.requiredStar}>*</span>
                  </label>
                  <div className={styles.textareaWrap}>
                    <textarea
                      className={`${styles.textareaControl} ${
                        reviewErrors.text ? styles.controlError : ''
                      }`}
                      placeholder="Поділіться враженням про товар"
                      maxLength={2000}
                      value={reviewText}
                      onChange={(e) => {
                        setReviewText(e.target.value);
                        if (e.target.value.trim()) {
                          setReviewErrors((prev) => ({ ...prev, text: undefined }));
                        }
                      }}
                    />
                    <span className={styles.charCounter}>{reviewText.length}/2000</span>
                  </div>
                  {reviewErrors.text && (
                    <p className={styles.fieldErrorText}>{reviewErrors.text}</p>
                  )}
                </div>

                <div className={styles.prosConsGrid}>
                  <div className={styles.fieldGroup}>
                    <label className={styles.fieldLabel}>Переваги</label>
                    <input
                      type="text"
                      className={styles.inputControl}
                      placeholder="Що вам сподобалось?"
                      value={reviewPros}
                      onChange={(e) => setReviewPros(e.target.value)}
                    />
                  </div>
                  <div className={styles.fieldGroup}>
                    <label className={styles.fieldLabel}>Недоліки</label>
                    <input
                      type="text"
                      className={styles.inputControl}
                      placeholder="Що можна покращити?"
                      value={reviewCons}
                      onChange={(e) => setReviewCons(e.target.value)}
                    />
                  </div>
                </div>

                <div className={styles.fieldGroup}>
                  <label className={styles.uploadBox}>
                    <Plus size={18} />
                    <div>
                      <span style={{ fontSize: 13, fontWeight: 600 }}>Додати фото</span>
                      <span className={styles.uploadHint}>До 5 фото, JPG або PNG</span>
                    </div>
                    <input
                      type="file"
                      accept=".jpg,.jpeg,.png"
                      multiple
                      hidden
                      onChange={handleFilesChange}
                    />
                  </label>
                  {reviewErrors.files && (
                    <p className={styles.fieldErrorText}>{reviewErrors.files}</p>
                  )}
                  {reviewFiles.length > 0 && (
                    <div className={styles.uploadedFilesList}>
                      {reviewFiles.map((file, idx) => (
                        <span key={`${file.name}-${idx}`} className={styles.uploadedFileChip}>
                          <span>{file.name}</span>
                          <button
                            type="button"
                            style={{ background: 'none', border: 'none', cursor: 'pointer', padding: 0 }}
                            onClick={() =>
                              setReviewFiles((prev) => prev.filter((_, i) => i !== idx))
                            }
                          >
                            <X size={12} />
                          </button>
                        </span>
                      ))}
                    </div>
                  )}
                </div>

                <p style={{ fontSize: 12, color: '#7c8580', margin: '4px 0 0' }}>
                  <span className={styles.requiredStar}>*</span> Обовʼязкові поля
                </p>

                <div className={styles.modalFooterBtns}>
                  <button
                    type="button"
                    className={styles.cancelBtn}
                    onClick={closeReviewModal}
                  >
                    Скасувати
                  </button>
                  <button
                    type="submit"
                    className={styles.leaveReviewBtn}
                    style={{ minWidth: 'auto', width: '100%' }}
                  >
                    Надіслати відгук
                  </button>
                </div>

                <p className={styles.reviewModerationNote}>
                  Відгук зʼявиться після перевірки
                </p>
              </form>
            )}
          </div>
        </div>
      )}
    </div>
  );
}