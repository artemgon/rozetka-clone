import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ChevronDown, ChevronUp, X } from 'lucide-react';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { resolveImageUrl } from '@/shared/lib/imageUrl';
import {
  fetchCategories,
  fetchProducts,
  mapProductToCard,
  type ApiCategory,
} from '@/features/catalog/api/catalogApi';
import {
  ProductCard,
  type ProductCardItem,
} from '@/features/catalog/ui/ProductCard/ProductCard';
import styles from './CatalogPage.module.css';

function findCategoryPath(
  categories: ApiCategory[],
  targetId: number,
  trail: ApiCategory[] = []
): ApiCategory[] | null {
  for (const cat of categories) {
    const nextTrail = [...trail, cat];
    if (cat.id === targetId) return nextTrail;
    if (cat.children?.length) {
      const found = findCategoryPath(cat.children, targetId, nextTrail);
      if (found) return found;
    }
  }
  return null;
}

function findPhonesCategoryId(categories: ApiCategory[]): number | undefined {
  for (const cat of categories) {
    if (cat.name === 'Телефони') return cat.id;
    if (cat.children?.length) {
      const found = findPhonesCategoryId(cat.children);
      if (found) return found;
    }
  }
  return undefined;
}

function shuffleArray<T>(items: T[]): T[] {
  const copy = [...items];
  for (let i = copy.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [copy[i], copy[j]] = [copy[j], copy[i]];
  }
  return copy;
}

const COLUMNS = 3;
const ITEMS_PER_PAGE = 15;

const SORT_OPTIONS = [
  { value: 'popular', labelUa: 'За популярністю', labelEn: 'By popularity' },
  { value: 'reviews', labelUa: 'За кількістю відгуків', labelEn: 'By reviews' },
  { value: 'price_asc', labelUa: 'Від дешевших до дорожчих', labelEn: 'Price: low to high' },
  { value: 'price_desc', labelUa: 'Від дорожчих до дешевших', labelEn: 'Price: high to low' },
] as const;

const BRANDS = [
  'Apple',
  'Samsung',
  'Xiaomi',
  'Motorola',
  'POCO',
  'realme',
  'Nokia',
  'Infinix',
  'TECNO',
  'nubia',
];

export function CatalogPage() {
  const { categoryId } = useParams<{ categoryId: string }>();
  const { language } = useTranslation();

  const [categories, setCategories] = useState<ApiCategory[]>([]);
  const [products, setProducts] = useState<ProductCardItem[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  const [sortBy, setSortBy] = useState<string>('popular');
  const [isSortOpen, setIsSortOpen] = useState(false);
  const [selectedBrands, setSelectedBrands] = useState<string[]>(['Apple']);
  const [onlyInStock, setOnlyInStock] = useState(true);
  const [onlyDiscount, setOnlyDiscount] = useState(false);
  const [showAllBrands, setShowAllBrands] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);

  const numericId = categoryId ? Number(categoryId) : null;
  const path =
    numericId && !Number.isNaN(numericId)
      ? findCategoryPath(categories, numericId)
      : null;
  const currentCategory = path ? path[path.length - 1] : null;
  const hasChildren = Boolean(currentCategory?.children?.length);

  const visibleChildren = currentCategory?.children
    ? currentCategory.children.slice(
        0,
        Math.floor(currentCategory.children.length / COLUMNS) * COLUMNS ||
          currentCategory.children.length
      )
    : [];

  useEffect(() => {
    let isCancelled = false;

    fetchCategories()
      .then((data) => {
        if (!isCancelled) setCategories(data);
      })
      .catch((err) => {
        if (!isCancelled) console.error('Помилка завантаження категорій:', err);
      })
      .finally(() => {
        if (!isCancelled) setIsLoading(false);
      });

    return () => {
      isCancelled = true;
    };
  }, []);

  useEffect(() => {
    if (isLoading || hasChildren) return;

    let isCancelled = false;
    const phonesCategoryId = findPhonesCategoryId(categories);

    fetchProducts({
      categoryId: phonesCategoryId,
      pageNumber: 1,
      pageSize: 50,
    })
      .then((res) => {
        if (isCancelled) return;
        const mapped = res.items.map((item) => mapProductToCard(item, language));
        setProducts(shuffleArray(mapped));
      })
      .catch((err) => {
        if (!isCancelled) console.error('Помилка завантаження товарів:', err);
      });

    return () => {
      isCancelled = true;
    };
  }, [isLoading, hasChildren, categoryId, categories, language]);

  const getLabel = (cat: ApiCategory) =>
    language === 'en' && cat.nameEn ? cat.nameEn : cat.name;

  const toggleBrand = (brand: string) => {
    setSelectedBrands((prev) =>
      prev.includes(brand) ? prev.filter((b) => b !== brand) : [...prev, brand]
    );
  };

  const resetFilters = () => {
    setSelectedBrands([]);
    setOnlyInStock(false);
    setOnlyDiscount(false);
  };

  const activeSort =
    SORT_OPTIONS.find((opt) => opt.value === sortBy) ?? SORT_OPTIONS[0];
  const displayedBrands = showAllBrands ? BRANDS : BRANDS.slice(0, 10);

  const totalPages = Math.max(1, Math.ceil(products.length / ITEMS_PER_PAGE));
  const pagedProducts = products.slice(
    (currentPage - 1) * ITEMS_PER_PAGE,
    currentPage * ITEMS_PER_PAGE
  );

  if (isLoading) {
    return (
      <div className={`container ${styles.page}`}>
        <p className={styles.subtitle}>
          {language === 'ua' ? 'Завантаження...' : 'Loading...'}
        </p>
      </div>
    );
  }

  return (
    <div className={`container ${styles.page}`}>
      <nav className={styles.breadcrumbs} aria-label="Breadcrumb">
        <Link to="/" className={styles.breadcrumbLink}>
          {language === 'ua' ? 'Головна' : 'Home'}
        </Link>
        {path ? (
          path.map((item, idx) => {
            const isLast = idx === path.length - 1;
            return (
              <span key={item.id} style={{ display: 'flex', gap: 8 }}>
                <span>/</span>
                {isLast ? (
                  <span className={styles.breadcrumbCurrent}>
                    {getLabel(item)}
                  </span>
                ) : (
                  <Link
                    to={`/catalog/${item.id}`}
                    className={styles.breadcrumbLink}
                  >
                    {getLabel(item)}
                  </Link>
                )}
              </span>
            );
          })
        ) : (
          <span style={{ display: 'flex', gap: 8 }}>
            <span>/</span>
            <span className={styles.breadcrumbCurrent}>
              {language === 'ua' ? 'Каталог' : 'Catalog'}
            </span>
          </span>
        )}
      </nav>

      <header className={styles.header}>
        <h1 className={styles.title}>
          {currentCategory
            ? getLabel(currentCategory)
            : language === 'ua'
              ? 'Телефони'
              : 'Phones'}
        </h1>
        <p className={styles.subtitle}>
          {hasChildren
            ? language === 'ua'
              ? 'Технології для твого щодня'
              : 'Everything you need for every day'
            : language === 'ua'
              ? `Знайдено ${products.length} товарів`
              : `Found ${products.length} products`}
        </p>
      </header>

      {hasChildren && currentCategory ? (
        <div className={styles.subcategoriesGrid}>
          {visibleChildren.map((sub) => (
            <Link
              key={sub.id}
              to={`/catalog/${sub.id}`}
              className={styles.subCard}
            >
              <div className={styles.subCardImageWrap}>
                <img
                  src={resolveImageUrl(sub.imageUrl)}
                  alt={getLabel(sub)}
                  className={styles.subCardImage}
                  onError={(e) => {
                    e.currentTarget.src = '/images/products/placeholder.png';
                  }}
                />
              </div>
              <span className={styles.subCardTitle}>{getLabel(sub)}</span>
            </Link>
          ))}
        </div>
      ) : (
        <>
          <div className={styles.toolbar}>
            <div className={styles.chips}>
              {selectedBrands.map((brand) => (
                <button
                  key={brand}
                  type="button"
                  className={styles.chip}
                  onClick={() => toggleBrand(brand)}
                >
                  <span>{brand}</span>
                  <X size={13} />
                </button>
              ))}
              {onlyInStock && (
                <button
                  type="button"
                  className={styles.chip}
                  onClick={() => setOnlyInStock(false)}
                >
                  <span>{language === 'ua' ? 'Є в наявності' : 'In stock'}</span>
                  <X size={13} />
                </button>
              )}
              {(selectedBrands.length > 0 || onlyInStock || onlyDiscount) && (
                <button
                  type="button"
                  className={styles.resetBtn}
                  onClick={resetFilters}
                >
                  {language === 'ua' ? 'Скинути все' : 'Reset all'}
                </button>
              )}
            </div>

            <div className={styles.sortWrapper}>
              <button
                type="button"
                className={styles.sortTrigger}
                onClick={() => setIsSortOpen((prev) => !prev)}
              >
                <span>
                  {language === 'ua' ? activeSort.labelUa : activeSort.labelEn}
                </span>
                {isSortOpen ? <ChevronUp size={16} /> : <ChevronDown size={16} />}
              </button>

              {isSortOpen && (
                <div className={styles.sortDropdown}>
                  {SORT_OPTIONS.map((opt) => (
                    <button
                      key={opt.value}
                      type="button"
                      className={`${styles.sortOption} ${
                        sortBy === opt.value ? styles.sortOptionActive : ''
                      }`}
                      onClick={() => {
                        setSortBy(opt.value);
                        setIsSortOpen(false);
                      }}
                    >
                      {language === 'ua' ? opt.labelUa : opt.labelEn}
                    </button>
                  ))}
                </div>
              )}
            </div>
          </div>

          <div className={styles.catalogLayout}>
            <aside className={styles.sidebar}>
              <h2 className={styles.sidebarTitle}>
                {language === 'ua' ? 'Фільтри' : 'Filters'}
              </h2>

              <div className={styles.filterGroup}>
                <div className={styles.filterHeader}>
                  <span>{language === 'ua' ? 'Ціна, ₴' : 'Price, ₴'}</span>
                </div>
                <div className={styles.priceInputs}>
                  <input
                    type="text"
                    className={styles.priceInput}
                    defaultValue="29 999"
                    aria-label="Min price"
                  />
                  <input
                    type="text"
                    className={styles.priceInput}
                    defaultValue="49 999"
                    aria-label="Max price"
                  />
                </div>
              </div>

              <div className={styles.filterGroup}>
                <div className={styles.filterHeader}>
                  <span>{language === 'ua' ? 'Бренд' : 'Brand'}</span>
                </div>
                <div className={styles.checkboxList}>
                  {displayedBrands.map((brand) => (
                    <label key={brand} className={styles.checkboxLabel}>
                      <input
                        type="checkbox"
                        className={styles.checkboxInput}
                        checked={selectedBrands.includes(brand)}
                        onChange={() => toggleBrand(brand)}
                      />
                      <span>{brand}</span>
                    </label>
                  ))}
                </div>
                <button
                  type="button"
                  className={styles.showAllBtn}
                  onClick={() => setShowAllBrands((prev) => !prev)}
                >
                  {language === 'ua' ? 'Показати всі' : 'Show all'}
                </button>
              </div>

              <div className={styles.filterGroup}>
                <div className={styles.filterHeader}>
                  <span>{language === 'ua' ? 'Наявність' : 'Availability'}</span>
                </div>
                <div className={styles.checkboxList}>
                  <label className={styles.checkboxLabel}>
                    <input
                      type="checkbox"
                      className={styles.checkboxInput}
                      checked={onlyInStock}
                      onChange={(e) => setOnlyInStock(e.target.checked)}
                    />
                    <span>
                      {language === 'ua' ? 'Є в наявності' : 'In stock'}
                    </span>
                  </label>
                  <label className={styles.checkboxLabel}>
                    <input
                      type="checkbox"
                      className={styles.checkboxInput}
                      checked={onlyDiscount}
                      onChange={(e) => setOnlyDiscount(e.target.checked)}
                    />
                    <span>
                      {language === 'ua' ? 'Лише акційні товари' : 'On sale only'}
                    </span>
                  </label>
                </div>
              </div>
            </aside>

            <div>
              {pagedProducts.length > 0 ? (
                <div className={styles.productsGrid}>
                  {pagedProducts.map((product) => (
                    <ProductCard key={product.id} product={product} />
                  ))}
                </div>
              ) : (
                <p className={styles.subtitle}>
                  {language === 'ua'
                    ? 'У цій категорії поки немає товарів.'
                    : 'No products in this category yet.'}
                </p>
              )}

              {products.length > 0 && (
                <div className={styles.paginationArea}>
                  <button type="button" className={styles.loadMoreBtn}>
                    {language === 'ua' ? 'Показати ще' : 'Show more'}
                  </button>
                  <div className={styles.pagination}>
                    {Array.from({ length: totalPages }, (_, i) => i + 1).map(
                      (page) => (
                        <button
                          key={page}
                          type="button"
                          className={`${styles.pageBtn} ${
                            currentPage === page ? styles.pageBtnActive : ''
                          }`}
                          onClick={() => setCurrentPage(page)}
                        >
                          {page}
                        </button>
                      )
                    )}
                  </div>
                </div>
              )}
            </div>
          </div>

          <section className={styles.infoBanner}>
            <h3 className={styles.infoBannerTitle}>
              {language === 'ua'
                ? 'Знайди смартфон, що пасує тобі'
                : 'Find the smartphone that fits you'}
            </h3>
            <p className={styles.infoBannerText}>
              {language === 'ua'
                ? "Порівнюй пам'ять, розмір екрана та можливості камери. У LUMO — лише офіційна техніка з гарантією виробника та безкоштовною доставкою від 2 000 ₴."
                : 'Compare storage, screen size, and camera capabilities. At LUMO — only official devices with manufacturer warranty and free delivery from 2,000 ₴.'}
            </p>
          </section>
        </>
      )}
    </div>
  );
}