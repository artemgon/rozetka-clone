import { Link } from 'react-router-dom';
import {
  Truck,
  CreditCard,
  ShieldCheck,
  RotateCcw,
  ArrowRight,
} from 'lucide-react';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { HeroSlider } from '@/features/promotions/ui/HeroSlider/HeroSlider';
import {
  ProductCard,
  type ProductCardItem,
} from '@/features/catalog/ui/ProductCard/ProductCard';
import styles from './HomePage.module.css';

const MOCK_POPULAR: ProductCardItem[] = [
  {
    id: 'p1',
    name: 'Apple iPhone 15 128 GB Black',
    price: 29999,
    rating: 4.8,
    reviewsCount: 124,
    imageUrl: '/images/products/iphone-15-black.png',
    inStock: true,
    badge: 'Топ продажів',
    badgeVariant: 'hit',
  },
  {
    id: 'p2',
    name: 'Apple iPhone 15 128 GB Black',
    price: 29999,
    oldPrice: 34999,
    rating: 4.8,
    reviewsCount: 124,
    imageUrl: '/images/products/iphone-15-black.png',
    inStock: true,
    badge: 'Топ продажів',
    badgeVariant: 'hit',
  },
  {
    id: 'p3',
    name: 'Apple iPhone 15 128 GB Black',
    price: 29999,
    rating: 4.8,
    reviewsCount: 124,
    imageUrl: '/images/products/iphone-15-black.png',
    inStock: true,
    badge: 'Новинка',
    badgeVariant: 'new',
  },
  {
    id: 'p4',
    name: 'Apple iPhone 15 128 GB Black',
    price: 29999,
    oldPrice: 34999,
    rating: 4.8,
    reviewsCount: 124,
    imageUrl: '/images/products/iphone-15-black.png',
    inStock: true,
    badge: '-14%',
    badgeVariant: 'sale',
  },
];

const MOCK_DEALS: ProductCardItem[] = [
  { ...MOCK_POPULAR[3], id: 'd1' },
  { ...MOCK_POPULAR[3], id: 'd2' },
  { ...MOCK_POPULAR[1], id: 'd3' },
  { ...MOCK_POPULAR[3], id: 'd4' },
];

export function HomePage() {
  const { t } = useTranslation();

  return (
    <div className={`container ${styles.page}`}>
      {/* 1. Hero Slider */}
      <HeroSlider />

      {/* 2. Переваги */}
      <section className={styles.benefits}>
        <div className={styles.benefitItem}>
          <span className={styles.benefitIcon}>
            <Truck size={20} />
          </span>
          <div>
            <h4>{t.home.benefitDeliveryTitle}</h4>
            <p>{t.home.benefitDeliveryDesc}</p>
          </div>
        </div>
        <div className={styles.benefitItem}>
          <span className={styles.benefitIcon}>
            <CreditCard size={20} />
          </span>
          <div>
            <h4>{t.home.benefitPaymentTitle}</h4>
            <p>{t.home.benefitPaymentDesc}</p>
          </div>
        </div>
        <div className={styles.benefitItem}>
          <span className={styles.benefitIcon}>
            <ShieldCheck size={20} />
          </span>
          <div>
            <h4>{t.home.benefitWarrantyTitle}</h4>
            <p>{t.home.benefitWarrantyDesc}</p>
          </div>
        </div>
        <div className={styles.benefitItem}>
          <span className={styles.benefitIcon}>
            <RotateCcw size={20} />
          </span>
          <div>
            <h4>{t.home.benefitReturnTitle}</h4>
            <p>{t.home.benefitReturnDesc}</p>
          </div>
        </div>
      </section>

      {/* 3. Популярні товари */}
      <section className={styles.section}>
        <div className={styles.sectionHeader}>
          <div>
            <h2 className={styles.sectionTitle}>{t.home.popularTitle}</h2>
            <p className={styles.sectionSubtitle}>{t.home.popularSubtitle}</p>
          </div>
          <Link to="/catalog" className={styles.sectionLink}>
            <span>{t.common.toCatalog}</span>
            <ArrowRight size={15} />
          </Link>
        </div>

        <div className={styles.productsGrid}>
          {MOCK_POPULAR.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      </section>

      {/* 4. Два промо-банери */}
      <section className={styles.promoGrid}>
        <div className={`${styles.promoCard} ${styles.promoGreen}`}>
          <div className={styles.promoText}>
            <span className={styles.promoLabel}>{t.home.promo1Label}</span>
            <h3 style={{ whiteSpace: 'pre-line' }}>{t.home.promo1Title}</h3>
            <p>{t.home.promo1Desc}</p>
            <Link to="/catalog/smartphones" className={styles.promoBtn}>
              <span>{t.home.promo1Btn}</span>
              <ArrowRight size={15} />
            </Link>
          </div>
          <img
            src="/images/banners/promo-smartphones.png"
            alt={t.home.promo1Label}
            className={styles.promoImg}
          />
        </div>

        <div className={`${styles.promoCard} ${styles.promoBlue}`}>
          <div className={styles.promoText}>
            <span className={styles.promoLabel}>{t.home.promo2Label}</span>
            <h3 style={{ whiteSpace: 'pre-line' }}>{t.home.promo2Title}</h3>
            <p>{t.home.promo2Desc}</p>
            <Link to="/catalog/computers" className={styles.promoBtn}>
              <span>{t.home.promo2Btn}</span>
              <ArrowRight size={15} />
            </Link>
          </div>
          <img
            src="/images/banners/promo-workspace.png"
            alt={t.home.promo2Label}
            className={styles.promoImg}
          />
        </div>
      </section>

      {/* 5. Рекомендовані товари */}
      <section className={styles.section}>
        <div className={styles.sectionHeader}>
          <div>
            <h2 className={styles.sectionTitle}>{t.home.recommendedTitle}</h2>
            <p className={styles.sectionSubtitle}>
              {t.home.recommendedSubtitle}
            </p>
          </div>
          <Link to="/catalog" className={styles.sectionLink}>
            <span>{t.common.toCatalog}</span>
            <ArrowRight size={15} />
          </Link>
        </div>

        <div className={styles.productsGrid}>
          {MOCK_POPULAR.map((product) => (
            <ProductCard key={`rec-${product.id}`} product={product} />
          ))}
        </div>
      </section>

      {/* 6. Вигідні пропозиції */}
      <section className={styles.section}>
        <div className={styles.sectionHeader}>
          <div>
            <h2 className={styles.sectionTitle}>{t.home.dealsTitle}</h2>
            <p className={styles.sectionSubtitle}>{t.home.dealsSubtitle}</p>
          </div>
          <Link to="/catalog" className={styles.sectionLink}>
            <span>{t.common.allDeals}</span>
            <ArrowRight size={15} />
          </Link>
        </div>

        <div className={styles.productsGrid}>
          {MOCK_DEALS.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      </section>

      {/* 7. ПРО LUMO */}
      <section className={styles.about}>
        <img
          src="/images/about/about-lumo.png"
          alt={t.home.aboutTitle}
          className={styles.aboutImage}
        />
        <div className={styles.aboutContent}>
          <h2>{t.home.aboutTitle}</h2>
          <p className={styles.aboutText}>{t.home.aboutText}</p>

          <div className={styles.stats}>
            <div>
              <div className={styles.statValue}>100 000+</div>
              <div className={styles.statLabel}>{t.home.statProductsLabel}</div>
            </div>
            <div>
              <div className={styles.statValue}>300 000+</div>
              <div className={styles.statLabel}>{t.home.statClientsLabel}</div>
            </div>
            <div>
              <div className={styles.statValue}>{t.home.statYearsValue}</div>
              <div className={styles.statLabel}>{t.home.statYearsLabel}</div>
            </div>
          </div>

          <Link to="/catalog" className={styles.aboutBtn}>
            <span>{t.home.aboutBtn}</span>
            <ArrowRight size={16} />
          </Link>
        </div>
      </section>
    </div>
  );
}