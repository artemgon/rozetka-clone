import { useEffect, useMemo, useState } from 'react';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { ChevronDown, ChevronUp, X } from 'lucide-react';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { resolveImageUrl } from '@/shared/lib/imageUrl';
import {
  fetchCategories,
  fetchProducts,
  mapProductToCard,
  type ApiCategory,
  type ApiProduct,
} from '@/features/catalog/api/catalogApi';
import { ProductCard } from '@/features/catalog/ui/ProductCard/ProductCard';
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

const COLUMNS = 3;
const ITEMS_PER_PAGE = 15;

const SORT_OPTIONS = [
  { value: 'popular', labelUa: 'За популярністю', labelEn: 'By popularity' },
  { value: 'reviews', labelUa: 'За кількістю відгуків', labelEn: 'By reviews' },
  { value: 'price_asc', labelUa: 'Від дешевших до дорожчих', labelEn: 'Price: low to high' },
  { value: 'price_desc', labelUa: 'Від дорожчих до дешевших', labelEn: 'Price: high to low' },
] as const;

type SortValue = (typeof SORT_OPTIONS)[number]['value'];

export function CatalogPage() {
  const { categoryId } = useParams<{ categoryId: string }>();
  const [searchParams, setSearchParams] = useSearchParams();
  const searchQuery = searchParams.get('search')?.trim() ?? '';
  const { language } = useTranslation();

  const [categories, setCategories] = useState<ApiCategory[]>([]);
  const [rawProducts, setRawProducts] = useState<ApiProduct[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  const [sortBy, setSortBy] = useState<SortValue>('popular');
  const [isSortOpen, setIsSortOpen] = useState(false);

  const [selectedBrands, setSelectedBrands] = useState<string[]>([]);
  const [minPrice, setMinPrice] = useState<string>('');
  const [maxPrice, setMaxPrice] = useState<string>('');
  const [onlyInStock, setOnlyInStock] = useState(false);
  const [onlyDiscount, setOnlyDiscount] = useState(false);
  const [showAllBrands, setShowAllBrands] = useState(false);

  const [currentPage, setCurrentPage] = useState(1);
  const [visibleLimit, setVisibleLimit] = useState(ITEMS_PER_PAGE);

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
    if (isLoading || (hasChildren && !searchQuery)) return;

    let isCancelled = false;
    const targetCategoryId = searchQuery
      ? numericId ?? undefined
      : numericId ?? findPhonesCategoryId(categories);

    fetchProducts({
      categoryId: targetCategoryId,
      search: searchQuery || undefined,
      pageNumber: 1,
      pageSize: 100,
    })
      .then((res) => {
        if (isCancelled) return;
        setRawProducts(res.items);
        setCurrentPage(1);
        setVisibleLimit(ITEMS_PER_PAGE);
      })
      .catch((err) => {
        if (!isCancelled) console.error('Помилка завантаження товарів:', err);
      });

    return () => {
      isCancelled = true;
    };
  }, [isLoading, hasChildren, numericId, categories, searchQuery]);

  // Динамічний список брендів із реальних товарів
  const availableBrands = useMemo(() => {
    const unique = new Set<string>();
    rawProducts.forEach((p) => {
      if (p.brandName) unique.add(p.brandName);
    });
    return Array.from(unique).sort((a, b) => a.localeCompare(b));
  }, [rawProducts]);

  // Реальні межі цін для повзунка
  const priceBounds = useMemo(() => {
    if (rawProducts.length === 0) return { min: 0, max: 100000 };
    let min = rawProducts[0].price;
    let max = rawProducts[0].price;
    for (const p of rawProducts) {
      if (p.price < min) min = p.price;
      if (p.price > max) max = p.price;
    }
    return { min: Math.floor(min), max: Math.ceil(max) };
  }, [rawProducts]);

  const sliderMinVal =
    minPrice.trim() !== '' && !Number.isNaN(Number(minPrice))
      ? Math.max(priceBounds.min, Math.min(Number(minPrice), priceBounds.max))
      : priceBounds.min;

  const sliderMaxVal =
    maxPrice.trim() !== '' && !Number.isNaN(Number(maxPrice))
      ? Math.min(priceBounds.max, Math.max(Number(maxPrice), priceBounds.min))
      : priceBounds.max;

  const rangeSpan = Math.max(1, priceBounds.max - priceBounds.min);
  const leftPercent = ((sliderMinVal - priceBounds.min) / rangeSpan) * 100;
  const rightPercent = ((sliderMaxVal - priceBounds.min) / rangeSpan) * 100;

  // Фільтрування та сортування
  const filteredAndSorted = useMemo(() => {
    const parsedMin = minPrice.trim() ? Number(minPrice.replace(/\s+/g, '')) : null;
    const parsedMax = maxPrice.trim() ? Number(maxPrice.replace(/\s+/g, '')) : null;

    const filtered = rawProducts.filter((p) => {
      if (selectedBrands.length > 0 && !selectedBrands.includes(p.brandName)) {
        return false;
      }
      if (onlyInStock && p.stockQuantity <= 0) {
        return false;
      }
      if (onlyDiscount && !(typeof p.oldPrice === 'number' && p.oldPrice > p.price)) {
        return false;
      }
      if (parsedMin !== null && !Number.isNaN(parsedMin) && p.price < parsedMin) {
        return false;
      }
      if (parsedMax !== null && !Number.isNaN(parsedMax) && p.price > parsedMax) {
        return false;
      }
      return true;
    });

    return [...filtered].sort((a, b) => {
      if (sortBy === 'price_asc') return a.price - b.price;
      if (sortBy === 'price_desc') return b.price - a.price;
      if (sortBy === 'reviews') return b.reviewsCount - a.reviewsCount;
      // popular
      return (b.salesCount || 0) - (a.salesCount || 0) || b.averageRating - a.averageRating;
    });
  }, [rawProducts, selectedBrands, onlyInStock, onlyDiscount, minPrice, maxPrice, sortBy]);

  const mappedProducts = useMemo(
    () => filteredAndSorted.map((item) => mapProductToCard(item, language)),
    [filteredAndSorted, language]
  );

  const getLabel = (cat: ApiCategory) =>
    language === 'en' && cat.nameEn ? cat.nameEn : cat.name;

  const toggleBrand = (brand: string) => {
    setSelectedBrands((prev) =>
      prev.includes(brand) ? prev.filter((b) => b !== brand) : [...prev, brand]
    );
    setCurrentPage(1);
    setVisibleLimit(ITEMS_PER_PAGE);
  };

  const clearSearch = () => {
    const next = new URLSearchParams(searchParams);
    next.delete('search');
    setSearchParams(next);
  };

  const resetFilters = () => {
    setSelectedBrands([]);
    setMinPrice('');
    setMaxPrice('');
    setOnlyInStock(false);
    setOnlyDiscount(false);
    setCurrentPage(1);
    setVisibleLimit(ITEMS_PER_PAGE);
    if (searchQuery) clearSearch();
  };

  const hasActiveFilters =
    Boolean(searchQuery) ||
    selectedBrands.length > 0 ||
    onlyInStock ||
    onlyDiscount ||
    minPrice.trim() !== '' ||
    maxPrice.trim() !== '';

  const activeSort =
    SORT_OPTIONS.find((opt) => opt.value === sortBy) ?? SORT_OPTIONS[0];
  const displayedBrands = showAllBrands
    ? availableBrands
    : availableBrands.slice(0, 10);

  const totalPages = Math.max(1, Math.ceil(mappedProducts.length / ITEMS_PER_PAGE));
  const pagedProducts = mappedProducts.slice(
    (currentPage - 1) * ITEMS_PER_PAGE,
    (currentPage - 1) * ITEMS_PER_PAGE + visibleLimit
  );
  const canShowMore =
    (currentPage - 1) * ITEMS_PER_PAGE + visibleLimit < mappedProducts.length;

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
          {searchQuery
            ? language === 'ua'
              ? `Результати пошуку: «${searchQuery}»`
              : `Search results: "${searchQuery}"`
            : currentCategory
              ? getLabel(currentCategory)
              : language === 'ua'
                ? 'Телефони'
                : 'Phones'}
        </h1>
        <p className={styles.subtitle}>
          {hasChildren && !searchQuery
            ? language === 'ua'
              ? 'Технології для твого щодня'
              : 'Everything you need for every day'
            : language === 'ua'
              ? `Знайдено ${mappedProducts.length} товарів`
              : `Found ${mappedProducts.length} products`}
        </p>
      </header>

      {hasChildren && currentCategory && !searchQuery ? (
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
              {searchQuery && (
                <button
                  type="button"
                  className={styles.chip}
                  onClick={clearSearch}
                >
                  <span>
                    {language === 'ua'
                      ? `Пошук: ${searchQuery}`
                      : `Search: ${searchQuery}`}
                  </span>
                  <X size={13} />
                </button>
              )}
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
                  onClick={() => {
                    setOnlyInStock(false);
                    setCurrentPage(1);
                  }}
                >
                  <span>{language === 'ua' ? 'Є в наявності' : 'In stock'}</span>
                  <X size={13} />
                </button>
              )}
              {onlyDiscount && (
                <button
                  type="button"
                  className={styles.chip}
                  onClick={() => {
                    setOnlyDiscount(false);
                    setCurrentPage(1);
                  }}
                >
                  <span>{language === 'ua' ? 'Акційні' : 'On sale'}</span>
                  <X size={13} />
                </button>
              )}
              {hasActiveFilters && (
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
                        setCurrentPage(1);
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
                    type="number"
                    min={priceBounds.min}
                    max={sliderMaxVal}
                    className={styles.priceInput}
                    placeholder={String(priceBounds.min)}
                    value={minPrice}
                    onChange={(e) => {
                      setMinPrice(e.target.value);
                      setCurrentPage(1);
                    }}
                    aria-label="Min price"
                  />
                  <input
                    type="number"
                    min={sliderMinVal}
                    max={priceBounds.max}
                    className={styles.priceInput}
                    placeholder={String(priceBounds.max)}
                    value={maxPrice}
                    onChange={(e) => {
                      setMaxPrice(e.target.value);
                      setCurrentPage(1);
                    }}
                    aria-label="Max price"
                  />
                </div>

                <div className={styles.rangeSliderWrap}>
                  <div className={styles.rangeTrack} />
                  <div
                    className={styles.rangeTrackActive}
                    style={{
                      left: `${leftPercent}%`,
                      width: `${Math.max(0, rightPercent - leftPercent)}%`,
                    }}
                  />
                  <input
                    type="range"
                    min={priceBounds.min}
                    max={priceBounds.max}
                    value={sliderMinVal}
                    className={styles.rangeInput}
                    onChange={(e) => {
                      const next = Math.min(Number(e.target.value), sliderMaxVal);
                      setMinPrice(String(next));
                      setCurrentPage(1);
                    }}
                    aria-label="Min price slider"
                  />
                  <input
                    type="range"
                    min={priceBounds.min}
                    max={priceBounds.max}
                    value={sliderMaxVal}
                    className={styles.rangeInput}
                    onChange={(e) => {
                      const next = Math.max(Number(e.target.value), sliderMinVal);
                      setMaxPrice(String(next));
                      setCurrentPage(1);
                    }}
                    aria-label="Max price slider"
                  />
                </div>
              </div>

              {availableBrands.length > 0 && (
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
                  {availableBrands.length > 10 && (
                    <button
                      type="button"
                      className={styles.showAllBtn}
                      onClick={() => setShowAllBrands((prev) => !prev)}
                    >
                      {showAllBrands
                        ? language === 'ua'
                          ? 'Згорнути'
                          : 'Collapse'
                        : language === 'ua'
                          ? 'Показати всі'
                          : 'Show all'}
                    </button>
                  )}
                </div>
              )}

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
                      onChange={(e) => {
                        setOnlyInStock(e.target.checked);
                        setCurrentPage(1);
                      }}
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
                      onChange={(e) => {
                        setOnlyDiscount(e.target.checked);
                        setCurrentPage(1);
                      }}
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
                    ? 'За обраними фільтрами товарів не знайдено.'
                    : 'No products match the selected filters.'}
                </p>
              )}

              {mappedProducts.length > 0 && (
                <div className={styles.paginationArea}>
                  {canShowMore && (
                    <button
                      type="button"
                      className={styles.loadMoreBtn}
                      onClick={() => setVisibleLimit((prev) => prev + ITEMS_PER_PAGE)}
                    >
                      {language === 'ua' ? 'Показати ще' : 'Show more'}
                    </button>
                  )}
                  {totalPages > 1 && (
                    <div className={styles.pagination}>
                      {Array.from({ length: totalPages }, (_, i) => i + 1).map(
                        (page) => (
                          <button
                            key={page}
                            type="button"
                            className={`${styles.pageBtn} ${
                              currentPage === page ? styles.pageBtnActive : ''
                            }`}
                            onClick={() => {
                              setCurrentPage(page);
                              setVisibleLimit(ITEMS_PER_PAGE);
                              window.scrollTo({ top: 0, behavior: 'smooth' });
                            }}
                          >
                            {page}
                          </button>
                        )
                      )}
                    </div>
                  )}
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