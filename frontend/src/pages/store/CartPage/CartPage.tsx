import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ChevronDown, ChevronUp, Minus, Plus, ShieldCheck, ShoppingCart, Trash2 } from 'lucide-react';
import { useCart } from '@/features/cart/model/useCart';
import { useTranslation } from '@/shared/i18n/useTranslation';
import styles from './CartPage.module.css';

export function CartPage() {
  const { language } = useTranslation();
  const navigate = useNavigate();
  const {
    items,
    totalCount,
    subtotal,
    discount,
    finalTotal,
    updateQuantity,
    removeFromCart,
    addToCart,
  } = useCart();

  const [servicesOpen, setServicesOpen] = useState(false);

  const formatPrice = (val: number) => `${val.toLocaleString('uk-UA')} ₴`;

  if (items.length === 0) {
    return (
      <div className={`container ${styles.page}`}>
        <nav className={styles.breadcrumbs}>
          <Link to="/">{language === 'ua' ? 'Головна' : 'Home'}</Link>
          <span>/</span>
          <span>{language === 'ua' ? 'Кошик' : 'Cart'}</span>
        </nav>

        <h1 className={styles.title}>
          {language === 'ua' ? 'Крок до того щоб це стало твоїм!' : 'One step closer!'}
        </h1>

        <div className={styles.emptyBox}>
          <ShoppingCart size={72} strokeWidth={1.3} color="#9ca3af" />
          <h2 className={styles.emptyTitle}>
            {language === 'ua' ? 'Кошик порожній' : 'Your cart is empty'}
          </h2>
          <p className={styles.emptySubtitle}>
            {language === 'ua'
              ? 'Знайдіть щось для себе в каталозі!'
              : 'Find something for yourself in the catalog!'}
          </p>
          <Link to="/catalog" className={styles.primaryBtn}>
            {language === 'ua' ? 'До покупок' : 'Go to catalog'}
          </Link>
        </div>
      </div>
    );
  }

  const handleBuyBundle = () => {
    addToCart({
      id: 'bundle-iphone-15-case',
      productId: 'bundle-iphone-15-case',
      name: 'Комплект: Apple iPhone 15 + чохол Lumo',
      price: 36998,
      oldPrice: 39998,
      imageUrl: items[0]?.imageUrl || '/images/products/placeholder.png',
      seller: 'Lumo',
      badge: '-20%',
      badgeVariant: 'sale',
    });
  };

  return (
    <div className={`container ${styles.page}`}>
      <nav className={styles.breadcrumbs}>
        <Link to="/">{language === 'ua' ? 'Головна' : 'Home'}</Link>
        <span>/</span>
        <span>{language === 'ua' ? 'Кошик' : 'Cart'}</span>
      </nav>

      <h1 className={styles.title}>
        {language === 'ua' ? 'Крок до того щоб це стало твоїм!' : 'One step closer!'}
      </h1>

      <div className={styles.layout}>
        <div className={styles.itemsCol}>
          {items.map((item) => (
            <div key={item.id} className={styles.itemCard}>
              <div className={styles.thumbWrap}>
                {item.badge && (
                  <span
                    className={`${styles.badge} ${
                      item.badgeVariant === 'new'
                        ? styles.badgeNew
                        : item.badgeVariant === 'hit'
                          ? styles.badgeHit
                          : styles.badgeSale
                    }`}
                  >
                    {item.badge}
                  </span>
                )}
                <img
                  src={item.imageUrl}
                  alt={item.name}
                  className={styles.thumbImg}
                  onError={(e) => {
                    e.currentTarget.src = '/images/products/placeholder.png';
                  }}
                />
              </div>

              <div className={styles.itemInfo}>
                <Link to={`/product/${item.productId}`} className={styles.itemTitle}>
                  {language === 'en' && item.nameEn ? item.nameEn : item.name}
                </Link>
                <div className={styles.itemMeta}>
                  {language === 'ua' ? 'Продавець' : 'Seller'}: {item.seller || 'Lumo'}
                </div>
                {(item.selectedColor || item.selectedStorage) && (
                  <div className={styles.itemMeta}>
                    {[item.selectedColor, item.selectedStorage].filter(Boolean).join(' • ')}
                  </div>
                )}
              </div>

              <div className={styles.qtyControl}>
                <button
                  type="button"
                  className={styles.qtyBtn}
                  onClick={() => updateQuantity(item.id, item.quantity - 1)}
                  aria-label="Decrease quantity"
                >
                  <Minus size={14} />
                </button>
                <span className={styles.qtyValue}>{item.quantity}</span>
                <button
                  type="button"
                  className={styles.qtyBtn}
                  onClick={() => updateQuantity(item.id, item.quantity + 1)}
                  aria-label="Increase quantity"
                >
                  <Plus size={14} />
                </button>
              </div>

              <div className={styles.priceCol}>
                {item.oldPrice && item.oldPrice > item.price && (
                  <span className={styles.oldPrice}>
                    {formatPrice(item.oldPrice * item.quantity)}
                  </span>
                )}
                <span className={styles.price}>
                  {formatPrice(item.price * item.quantity)}
                </span>
              </div>

              <button
                type="button"
                className={styles.removeBtn}
                onClick={() => removeFromCart(item.id)}
                aria-label="Remove item"
              >
                <Trash2 size={18} />
              </button>
            </div>
          ))}

          <div className={styles.actionsBar}>
            <button
              type="button"
              className={styles.accordionTrigger}
              onClick={() => setServicesOpen((prev) => !prev)}
            >
              <span>{language === 'ua' ? 'Додаткові послуги' : 'Additional services'}</span>
              {servicesOpen ? <ChevronUp size={16} /> : <ChevronDown size={16} />}
            </button>

            <Link to="/catalog" className={styles.continueLink}>
              {language === 'ua' ? 'Продовжити покупки' : 'Continue shopping'}
            </Link>
          </div>

          {servicesOpen && (
            <div className={styles.servicesPanel}>
              <p>
                {language === 'ua'
                  ? 'Розширена гарантія Lumo на 12 місяців та перевірка пристрою перед відправкою доступні під час оформлення.'
                  : 'Extended 12-month Lumo warranty and pre-shipment inspection are available at checkout.'}
              </p>
            </div>
          )}

          <section className={styles.bundleSection}>
            <h2 className={styles.bundleTitle}>
              {language === 'ua' ? 'Разом дешевше' : 'Frequently bought together'}
            </h2>
            <div className={styles.bundleCard}>
              <div className={styles.bundleInfo}>
                <strong>Комплект: Apple iPhone 15 + чохол Lumo</strong>
                <span>36 998 ₴</span>
              </div>
              <button
                type="button"
                className={styles.bundleBtn}
                onClick={handleBuyBundle}
              >
                {language === 'ua' ? 'Купити комплект' : 'Buy bundle'}
              </button>
            </div>
          </section>
        </div>

        <aside className={styles.summaryCol}>
          <div className={styles.summaryCard}>
            <h2 className={styles.summaryTitle}>
              {language === 'ua' ? 'Ваше замовлення' : 'Your order'}
            </h2>

            <div className={styles.summaryRow}>
              <span>{totalCount} {language === 'ua' ? 'товари' : 'items'}</span>
              <span>{formatPrice(subtotal)}</span>
            </div>

            {discount > 0 && (
              <div className={styles.summaryRow}>
                <span>{language === 'ua' ? 'Знижка на товари' : 'Discount'}</span>
                <span className={styles.discountVal}>−{formatPrice(discount)}</span>
              </div>
            )}

            <div className={styles.summaryRow}>
              <span>{language === 'ua' ? 'Доставка' : 'Delivery'}</span>
              <span>{language === 'ua' ? 'Безкоштовно' : 'Free'}</span>
            </div>

            <div className={styles.summaryTotalRow}>
              <span>{language === 'ua' ? 'До сплати' : 'Total'}</span>
              <strong className={styles.summaryTotal}>{formatPrice(finalTotal)}</strong>
            </div>

            <p className={styles.vatNote}>
              {language === 'ua'
                ? 'У тому числі ПДВ. Без прихованих платежів.'
                : 'VAT included. No hidden fees.'}
            </p>

            <button
              type="button"
              className={styles.checkoutBtn}
              onClick={() => navigate('/checkout')}
            >
              {language === 'ua' ? 'Оформити замовлення' : 'Proceed to checkout'}
            </button>

            <div className={styles.safeNote}>
              <span>
                {language === 'ua'
                  ? 'Безпечна оплата • Повернення протягом 14 днів'
                  : 'Secure payment • 14-day return'}
              </span>
            </div>
          </div>

          <div className={styles.guaranteeCard}>
            <ShieldCheck size={18} color="#173f35" />
            <div>
              <strong>{language === 'ua' ? 'З турботою на кожному кроці' : 'Care at every step'}</strong>
              <p>
                {language === 'ua'
                  ? 'Офіційна гарантія, безпечна оплата та 14 днів на обмін або повернення.'
                  : 'Official warranty, secure payment and 14 days for exchange or return.'}
              </p>
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}