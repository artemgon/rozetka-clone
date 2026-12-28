import { useState, type ReactNode } from 'react';
import { Link } from 'react-router-dom';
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
import { CategoryMenu } from '@/features/catalog/ui/CategoryMenu/CategoryMenu';
import { Footer } from './Footer/Footer';
import styles from './StoreLayout.module.css';

interface StoreLayoutProps {
  children: ReactNode;
}

export function StoreLayout({ children }: StoreLayoutProps) {
  const [menuOpen, setMenuOpen] = useState(false);
  const { t, language } = useTranslation();
  const dispatch = useAppDispatch();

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
            className={styles.searchForm}
            onSubmit={(e) => e.preventDefault()}
          >
            <Search size={18} className={styles.searchIcon} />
            <input
              type="text"
              className={styles.searchInput}
              placeholder={t.common.searchPlaceholder}
            />
            <button type="submit" className={styles.searchBtn}>
              {t.common.find}
            </button>
          </form>

          <div className={styles.actions}>
            <Link to="/wishlist" className={styles.iconAction}>
              <Heart size={20} />
              <span>{t.common.wishlist}</span>
            </Link>
            <Link to="/cart" className={styles.iconAction}>
              <ShoppingCart size={20} />
              <span>{t.common.cart}</span>
            </Link>
            <Link to="/profile" className={styles.iconAction}>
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