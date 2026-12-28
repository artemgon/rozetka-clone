import { useEffect, useState } from 'react';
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
import {
  fetchProducts,
  mapProductToCard,
} from '@/features/catalog/api/catalogApi';
import styles from './HomePage.module.css';

export function HomePage() {
  const { t, language } = useTranslation();
  const [popularProducts, setPopularProducts] = useState<ProductCardItem[]>([]);
  const [recommendedProducts, setRecommendedProducts] = useState<ProductCardItem[]>([]);
  const [dealProducts, setDealProducts] = useState<ProductCardItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isCancelled = false;

    fetchProducts({ pageNumber: 1, pageSize: 50 })
      .then((res) => {
        if (isCancelled) return;
        setError(null);

        // Залишаємо тільки 12 товарів для головної сторінки (відкидаємо 20 телефонів із папки /phones/)
        const homeItems = res.items.filter(
          (item) => !item.images?.[0]?.imageUrl?.includes('/uploads/products/phones/')
        );  

        // 4 популярні товари (без знижки та без isFeatured)
        setPopularProducts(
          homeItems
            .filter(
              (item) =>
                !item.isFeatured && !(item.oldPrice && item.oldPrice > item.price)
            )
            .map((item) => mapProductToCard(item, language))
            .slice(0, 4)
        );

        // 4 рекомендовані товари (isFeatured === true)
        setRecommendedProducts(
          homeItems
            .filter((item) => item.isFeatured)
            .map((item) => mapProductToCard(item, language))
            .slice(0, 4)
        );

        // 4 вигідні пропозиції (зі знижкою)
        setDealProducts(
          homeItems
            .filter((item) => item.oldPrice && item.oldPrice > item.price)
            .map((item) => mapProductToCard(item, language))
            .slice(0, 4)
        );
      })
      .catch((err) => {
        if (isCancelled) return;
        console.error('Помилка завантаження товарів:', err);
        setError(
          language === 'ua'
            ? 'Не вдалося завантажити товари з сервера.'
            : 'Failed to load products from the server.'
        );
      })
      .finally(() => {
        if (!isCancelled) setIsLoading(false);
      });

    return () => {
      isCancelled = true;
    };
  }, [language]);

  const renderProductsGrid = (items: ProductCardItem[], keyPrefix: string) => {
    if (isLoading) {
      return (
        <p className={styles.sectionSubtitle}>
          {language === 'ua' ? 'Завантаження товарів...' : 'Loading products...'}
        </p>
      );
    }

    if (error) {
      return <p className={styles.sectionSubtitle}>{error}</p>;
    }

    if (items.length === 0) {
      return (
        <p className={styles.sectionSubtitle}>
          {language === 'ua' ? 'Товари поки відсутні.' : 'No products found.'}
        </p>
      );
    }

    return (
      <div className={styles.productsGrid}>
        {items.map((product) => (
          <ProductCard key={`${keyPrefix}-${product.id}`} product={product} />
        ))}
      </div>
    );
  };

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

        {renderProductsGrid(popularProducts, 'pop')}
      </section>

      {/* 4. Два промо-банери */}
      <section className={styles.promoGrid}>
        <div className={`${styles.promoCard} ${styles.promoGreen}`}>
          <div className={styles.promoText}>
            <span className={styles.promoLabel}>{t.home.promo1Label}</span>
            <h3 style={{ whiteSpace: 'pre-line' }}>{t.home.promo1Title}</h3>
            <p>{t.home.promo1Desc}</p>
            <Link to="/catalog/3" className={styles.promoBtn}>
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
            <Link to="/catalog/2" className={styles.promoBtn}>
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

        {renderProductsGrid(recommendedProducts, 'rec')}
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

        {renderProductsGrid(dealProducts, 'deal')}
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