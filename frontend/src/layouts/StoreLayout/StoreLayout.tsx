import { useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import {
  LayoutGrid,
  X,
  Search,
  Heart,
  ShoppingCart,
  User,
} from 'lucide-react';
import { useAppDispatch } from '@/app/hooks';
import { setLanguage } from '@/features/settings/settingsSlice';
import { useTranslation } from '@/shared/i18n/useTranslation';
import {
  fetchSearchSuggestions,
  type ApiSearchSuggestions,
} from '@/features/catalog/api/catalogApi';
import { CategoryMenu } from '@/features/catalog/ui/CategoryMenu/CategoryMenu';
import { Footer } from './Footer/Footer';
import styles from './StoreLayout.module.css';
import { useAuth } from '@/features/auth/model/useAuth';
import { useCart } from '@/features/cart/model/useCart';

interface StoreLayoutProps {
  children: ReactNode;
}

export function StoreLayout({ children }: StoreLayoutProps) {
  const [menuOpen, setMenuOpen] = useState(false);
  const { t, language } = useTranslation();
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();

  const urlSearch = searchParams.get('search') ?? '';
  const [prevUrlSearch, setPrevUrlSearch] = useState(urlSearch);
  const [query, setQuery] = useState(urlSearch);

  const { isAuthenticated } = useAuth();
  const { totalCount } = useCart();

  // Синхронізація інпуту з URL без useEffect
  if (urlSearch !== prevUrlSearch) {
    setPrevUrlSearch(urlSearch);
    setQuery(urlSearch);
  }

  const [suggestions, setSuggestions] = useState<ApiSearchSuggestions>({
    products: [],
    categories: [],
  });
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const [isSearching, setIsSearching] = useState(false);
  const searchWrapRef = useRef<HTMLFormElement>(null);

  // Закриття дропдауну при кліку поза пошуком
  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (
        searchWrapRef.current &&
        !searchWrapRef.current.contains(e.target as Node)
      ) {
        setIsDropdownOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  // Живі підказки через /api/products/suggestions з дебаунсом 300мс
  useEffect(() => {
    const trimmed = query.trim();
    if (trimmed.length < 2) return;

    let isCancelled = false;

    const timer = setTimeout(() => {
      setIsSearching(true);
      fetchSearchSuggestions(trimmed)
        .then((res) => {
          if (!isCancelled) {
            setSuggestions({
              products: res.products ?? [],
              categories: res.categories ?? [],
            });
          }
        })
        .catch(() => {
          if (!isCancelled) setSuggestions({ products: [], categories: [] });
        })
        .finally(() => {
          if (!isCancelled) setIsSearching(false);
        });
    }, 300);

    return () => {
      isCancelled = true;
      clearTimeout(timer);
    };
  }, [query]);

  const handleQueryChange = (value: string) => {
    setQuery(value);
    setIsDropdownOpen(true);

    if (value.trim().length < 2) {
      setSuggestions({ products: [], categories: [] });
      setIsSearching(false);
    }
  };

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    const trimmed = query.trim();
    setIsDropdownOpen(false);
    setMenuOpen(false);

    if (trimmed) {
      navigate(`/catalog?search=${encodeURIComponent(trimmed)}`);
    } else {
      navigate('/catalog');
    }
  };

  const handleClearSearch = () => {
    setQuery('');
    setSuggestions({ products: [], categories: [] });
    setIsSearching(false);
    setIsDropdownOpen(false);
  };

  return (
    <div className={styles.layout}>
      <header className={styles.header}>
        <div className={`container ${styles.headerInner}`}>
          <Link to="/" className={styles.logo}>
            <img src="/logo.svg" alt="LUMO" className={styles.logoImg} />
          </Link>

          <button
            type="button"
            className={styles.catalogBtn}
            onClick={() => setMenuOpen((prev) => !prev)}
          >
            {menuOpen ? <X size={18} /> : <LayoutGrid size={18} />}
            <span>{t.common.catalog}</span>
          </button>

          <form
            ref={searchWrapRef}
            className={styles.searchForm}
            onSubmit={handleSearchSubmit}
          >
            <Search size={18} className={styles.searchIcon} />
            <input
              type="text"
              className={styles.searchInput}
              placeholder={t.common.searchPlaceholder}
              value={query}
              onChange={(e) => handleQueryChange(e.target.value)}
              onFocus={() => {
                if (query.trim().length >= 2) setIsDropdownOpen(true);
              }}
            />
            {query && (
              <button
                type="button"
                className={styles.clearSearchBtn}
                onClick={handleClearSearch}
                aria-label="Clear search"
              >
                <X size={16} />
              </button>
            )}
            <button type="submit" className={styles.searchBtn}>
              {t.common.find}
            </button>

            {isDropdownOpen && query.trim().length >= 2 && (
              <div className={styles.searchDropdown}>
                {isSearching ? (
                  <p className={styles.searchStatus}>
                    {language === 'ua' ? 'Пошук...' : 'Searching...'}
                  </p>
                ) : suggestions.products.length > 0 ||
                  suggestions.categories.length > 0 ? (
                  <>
                    {suggestions.categories.length > 0 && (
                      <div style={{ marginBottom: 4 }}>
                        {suggestions.categories.map((cat) => {
                          const catName =
                            language === 'en' && cat.nameEn
                              ? cat.nameEn
                              : cat.name;
                          return (
                            <Link
                              key={`cat-${cat.id}`}
                              to={`/catalog/${cat.id}`}
                              className={styles.searchSuggestionItem}
                              onClick={() => setIsDropdownOpen(false)}
                            >
                              <LayoutGrid size={16} />
                              <span className={styles.searchSuggestionTitle}>
                                {catName}
                              </span>
                            </Link>
                          );
                        })}
                      </div>
                    )}

                    {suggestions.products.map((item) => {
                      const itemTitle =
                        language === 'en' && item.nameEn
                          ? item.nameEn
                          : item.name;
                      return (
                        <Link
                          key={item.id}
                          to={`/product/${item.id}`}
                          className={styles.searchSuggestionItem}
                          onClick={() => setIsDropdownOpen(false)}
                        >
                          <div className={styles.searchSuggestionInfo}>
                            <span className={styles.searchSuggestionTitle}>
                              {itemTitle}
                            </span>
                            <span className={styles.searchSuggestionPrice}>
                              {item.price.toLocaleString('uk-UA')} ₴
                            </span>
                          </div>
                        </Link>
                      );
                    })}

                    <button type="submit" className={styles.searchAllBtn}>
                      {language === 'ua'
                        ? `Переглянути всі результати для «${query.trim()}»`
                        : `View all results for "${query.trim()}"`}
                    </button>
                  </>
                ) : (
                  <p className={styles.searchStatus}>
                    {language === 'ua'
                      ? 'Нічого не знайдено'
                      : 'Nothing found'}
                  </p>
                )}
              </div>
            )}
          </form>

          <div className={styles.actions}>
            <Link to="/wishlist" className={styles.iconAction}>
              <Heart size={20} />
              <span>{t.common.wishlist}</span>
            </Link>
            <Link to="/cart" className={styles.iconAction}>
              <ShoppingCart size={20} />
              <span>
                {t.common.cart}
                {totalCount > 0 ? ` (${totalCount})` : ''}
              </span>
            </Link>
            <Link
              to={isAuthenticated ? '/profile' : '/auth'}
              className={styles.iconAction}
            >
              <User size={20} />
              <span>{t.common.profile}</span>
            </Link>
          </div>

          <div className={styles.langSwitch}>
            <button
              type="button"
              className={`${styles.langBtn} ${language === 'ua' ? styles.langActive : ''}`}
              onClick={() => dispatch(setLanguage('ua'))}
            >
              UA
            </button>
            <span className={styles.langDivider}>/</span>
            <button
              type="button"
              className={`${styles.langBtn} ${language === 'en' ? styles.langActive : ''}`}
              onClick={() => dispatch(setLanguage('en'))}
            >
              EN
            </button>
          </div>
        </div>
      </header>

      <CategoryMenu isOpen={menuOpen} onClose={() => setMenuOpen(false)} />

      <main className={styles.main}>{children}</main>

      <Footer />
    </div>
  );
}