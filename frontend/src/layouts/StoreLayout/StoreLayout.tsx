import { useState, type ReactNode } from 'react';
import { Link } from 'react-router-dom';
import {
  LayoutGrid,
  X,
  Search,
  Heart,
  ShoppingCart,
  User,
  Send,
} from 'lucide-react';
import { useAppDispatch } from '@/app/hooks';
import { setLanguage } from '@/features/settings/settingsSlice';
import { useTranslation } from '@/shared/i18n/useTranslation';
import { CategoryMenu } from '@/features/catalog/ui/CategoryMenu/CategoryMenu';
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

      <footer className={styles.footer}>
        <div className={`container ${styles.footerInner}`}>
          <div className={styles.footerBrand}>
            <Link to="/" className={styles.logo}>
              <img src="/logo.svg" alt="LUMO" className={styles.footerLogoImg} />
            </Link>
            <p className={styles.slogan}>{t.footer.slogan}</p>
            <p className={styles.footerDesc}>{t.footer.desc}</p>

            <div className={styles.socials}>
              <a
                href="https://instagram.com"
                target="_blank"
                rel="noreferrer"
                className={styles.socialBtn}
                aria-label="Instagram"
              >
                <svg
                  width="16"
                  height="16"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.8"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                >
                  <rect width="20" height="20" x="2" y="2" rx="5" ry="5" />
                  <path d="M16 11.37A4 4 0 1 1 12.63 8 4 4 0 0 1 16 11.37z" />
                  <line x1="17.5" x2="17.51" y1="6.5" y2="6.5" />
                </svg>
              </a>

              <a
                href="https://facebook.com"
                target="_blank"
                rel="noreferrer"
                className={styles.socialBtn}
                aria-label="Facebook"
              >
                <svg
                  width="16"
                  height="16"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.8"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                >
                  <path d="M18 2h-3a5 5 0 0 0-5 5v3H7v4h3v8h4v-8h3l1-4h-4V7a1 1 0 0 1 1-1h3z" />
                </svg>
              </a>

              <a
                href="https://youtube.com"
                target="_blank"
                rel="noreferrer"
                className={styles.socialBtn}
                aria-label="YouTube"
              >
                <svg
                  width="16"
                  height="16"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.8"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                >
                  <path d="M2.5 17a24.12 24.12 0 0 1 0-10 2 2 0 0 1 1.4-1.4 49.56 49.56 0 0 1 16.2 0A2 2 0 0 1 21.5 7a24.12 24.12 0 0 1 0 10 2 2 0 0 1-1.4 1.4 49.55 49.55 0 0 1-16.2 0A2 2 0 0 1 2.5 17" />
                  <path d="m10 15 5-3-5-3z" />
                </svg>
              </a>

              <a
                href="https://t.me"
                target="_blank"
                rel="noreferrer"
                className={styles.socialBtn}
                aria-label="Telegram"
              >
                <Send size={16} />
              </a>
            </div>
          </div>

          <div>
            <h4 className={styles.footerTitle}>{t.footer.company}</h4>
            <ul className={styles.footerList}>
              <li>
                <Link to="/">{language === 'ua' ? 'Про LUMO' : 'About LUMO'}</Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Умови використання сайту' : 'Terms of use'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Політика приватності' : 'Privacy policy'}
                </Link>
              </li>
              <li>
                <Link to="/">{language === 'ua' ? 'Наші контакти' : 'Contacts'}</Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className={styles.footerTitle}>{t.footer.customers}</h4>
            <ul className={styles.footerList}>
              <li>
                <Link to="/catalog">
                  {language === 'ua' ? 'Каталог товарів' : 'Product catalog'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Доставка й оплата' : 'Delivery & payment'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Оплата частинами' : 'Installments'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Акції та знижки' : 'Promotions & discounts'}
                </Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className={styles.footerTitle}>{t.footer.help}</h4>
            <ul className={styles.footerList}>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Гарантія та сервіс' : 'Warranty & service'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Обмін і повернення' : 'Exchange & return'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Поширені запитання' : 'FAQ'}
                </Link>
              </li>
              <li>
                <Link to="/">
                  {language === 'ua' ? 'Відстежити замовлення' : 'Track order'}
                </Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className={styles.footerTitle}>{t.footer.contact}</h4>
            <p className={styles.phone}>0 800 000 000</p>
            <p className={styles.footerDesc}>{t.footer.schedule}</p>
            <p className={styles.footerDesc}>lumo@gmail.com</p>
          </div>
        </div>

        <div className={`container ${styles.footerBottom}`}>
          <span>{t.footer.copyright}</span>
          <span>VISA / Mastercard / Apple Pay</span>
        </div>
      </footer>
    </div>
  );
}