import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ChevronDown, ChevronUp } from 'lucide-react';
import {
  useCart,
  type DeliverySettings,
  type PaymentMethod,
} from '@/features/cart/model/useCart';
import { useAuth } from '@/features/auth/model/useAuth';
import { useTranslation } from '@/shared/i18n/useTranslation';
import styles from './CheckoutPage.module.css';

export function CheckoutPage() {
  const { language } = useTranslation();
  const navigate = useNavigate();
  const { isAuthenticated, user } = useAuth();
  const {
    items,
    totalCount,
    subtotal,
    finalTotal,
    promoCode,
    setPromoCode,
    deliverySettings,
    paymentMethod,
    placeOrder,
  } = useCart();

  const authUser = user as {
    fullName?: string;
    firstName?: string;
    lastName?: string;
    email?: string;
    phoneNumber?: string;
  } | null;

  const defaultName =
    authUser?.fullName ||
    [authUser?.lastName, authUser?.firstName].filter(Boolean).join(' ') ||
    'Литвинов Артем';

  const [fullName, setFullName] = useState(defaultName);
  const [phone, setPhone] = useState(authUser?.phoneNumber || '+380 057710618');
  const [city, setCity] = useState(deliverySettings.city || 'Київ');
  const [address, setAddress] = useState(deliverySettings.address || '');
  const [deliveryMethod, setDeliveryMethod] = useState<DeliverySettings['method']>(
    deliverySettings.method
  );
  const [selectedPayment, setSelectedPayment] = useState<PaymentMethod>(paymentMethod);
  const [promoInputOpen, setPromoInputOpen] = useState(false);

  const [openSections, setOpenSections] = useState({
    order: !isAuthenticated,
    delivery: !isAuthenticated,
    payment: !isAuthenticated,
    recipient: !isAuthenticated,
  });

  const [createdOrderNumber, setCreatedOrderNumber] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const toggleSection = (key: keyof typeof openSections) => {
    setOpenSections((prev) => ({ ...prev, [key]: !prev[key] }));
  };

  if (createdOrderNumber) {
    return (
      <div className={`container ${styles.page}`}>
        <div className={styles.successBox}>
          <h1>
            {language === 'ua'
              ? 'Замовлення успішно оформлено!'
              : 'Order placed successfully!'}
          </h1>
          <p>
            {language === 'ua' ? 'Номер замовлення:' : 'Order number:'}{' '}
            <strong>№ {createdOrderNumber}</strong>
          </p>
          <div className={styles.successActions}>
            <Link to="/profile" className={styles.submitBtn}>
              {language === 'ua' ? 'Перейти до «Мої замовлення»' : 'Go to My orders'}
            </Link>
            <Link to="/catalog" className={styles.secondaryBtn}>
              {language === 'ua' ? 'Продовжити покупки' : 'Continue shopping'}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  if (items.length === 0) {
    return (
      <div className={`container ${styles.page}`}>
        <h1>{language === 'ua' ? 'Оформлення замовлення' : 'Checkout'}</h1>
        <p>
          {language === 'ua'
            ? 'Ваш кошик порожній. Додайте товари перед оформленням.'
            : 'Your cart is empty.'}
        </p>
        <Link to="/catalog" className={styles.submitBtn}>
          {language === 'ua' ? 'До каталогу' : 'Go to catalog'}
        </Link>
      </div>
    );
  }

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!fullName.trim() || !phone.trim()) {
      setError(
        language === 'ua'
          ? 'Вкажіть ПІБ та номер телефону отримувача.'
          : 'Please enter recipient name and phone.'
      );
      return;
    }

    const record = placeOrder({
      fullName: fullName.trim(),
      phone: phone.trim(),
      email: authUser?.email,
      city: city.trim() || 'Київ',
      address: address.trim(),
      deliveryMethod,
      paymentMethod: selectedPayment,
      promoCode,
    });

    setCreatedOrderNumber(record.number);
  };

  const formatPrice = (val: number) => `${val.toLocaleString('uk-UA')} ₴`;

  return (
    <div className={`container ${styles.page}`}>
      <h1 className={styles.title}>
        {language === 'ua' ? 'Оформлення замовлення' : 'Checkout'}
      </h1>

      {error && <div className={styles.errorBox}>{error}</div>}

      <form className={styles.layout} onSubmit={handleSubmit}>
        <div className={styles.mainCol}>
          <section className={styles.card}>
            <h2 className={styles.cardTitle}>
              {language === 'ua' ? 'Ваші контактні дані' : 'Contact details'}
            </h2>

            {isAuthenticated ? (
              <div className={styles.compactRows}>
                <div className={styles.compactRow}>
                  <strong>{fullName}</strong>
                  <span>{phone}</span>
                </div>
                <div className={styles.compactRow}>
                  <span>{city}</span>
                  <span>{address || 'Самовивіз'}</span>
                </div>
              </div>
            ) : (
              <div className={styles.grid2}>
                <label className={styles.field}>
                  <span>{language === 'ua' ? 'ПІБ' : 'Full name'}</span>
                  <input
                    type="text"
                    value={fullName}
                    onChange={(e) => setFullName(e.target.value)}
                  />
                </label>
                <label className={styles.field}>
                  <span>{language === 'ua' ? 'Номер телефону' : 'Phone'}</span>
                  <input
                    type="tel"
                    value={phone}
                    onChange={(e) => setPhone(e.target.value)}
                  />
                </label>
                <label className={styles.field}>
                  <span>{language === 'ua' ? 'Місто' : 'City'}</span>
                  <input
                    type="text"
                    value={city}
                    onChange={(e) => setCity(e.target.value)}
                  />
                </label>
                <label className={styles.field}>
                  <span>{language === 'ua' ? 'Адреса доставки' : 'Delivery address'}</span>
                  <input
                    type="text"
                    value={address}
                    onChange={(e) => setAddress(e.target.value)}
                    placeholder="Впишіть адресу доставки"
                  />
                </label>
              </div>
            )}
          </section>

          {isAuthenticated && (
            <>
              <section className={styles.card}>
                <button
                  type="button"
                  className={styles.accordionHeader}
                  onClick={() => toggleSection('order')}
                >
                  <span>{language === 'ua' ? 'Замовлення' : 'Order items'}</span>
                  {openSections.order ? <ChevronUp size={18} /> : <ChevronDown size={18} />}
                </button>
                {openSections.order && (
                  <div className={styles.accordionBody}>
                    {items.map((item) => (
                      <div key={item.id} className={styles.orderItemRow}>
                        <span>{item.name} × {item.quantity}</span>
                        <strong>{formatPrice(item.price * item.quantity)}</strong>
                      </div>
                    ))}
                  </div>
                )}
              </section>

              <section className={styles.card}>
                <button
                  type="button"
                  className={styles.accordionHeader}
                  onClick={() => toggleSection('delivery')}
                >
                  <span>{language === 'ua' ? 'Доставка' : 'Delivery'}</span>
                  {openSections.delivery ? <ChevronUp size={18} /> : <ChevronDown size={18} />}
                </button>
                {openSections.delivery && (
                  <div className={styles.accordionBody}>
                    <label className={styles.field}>
                      <span>{language === 'ua' ? 'Місто' : 'City'}</span>
                      <input value={city} onChange={(e) => setCity(e.target.value)} />
                    </label>
                    <select
                      value={deliveryMethod}
                      onChange={(e) =>
                        setDeliveryMethod(e.target.value as DeliverySettings['method'])
                      }
                      className={styles.select}
                    >
                      <option value="lumo_store">Самовивіз з наших магазинів Lumo</option>
                      <option value="lumo_pickup">Самовивіз з точки видачі Lumo</option>
                      <option value="lumo_courier">Кур&apos;єр на вашу адресу</option>
                      <option value="lumo_locker">Самовивіз з поштомату Lumo</option>
                      <option value="np_branch">Самовивіз з Нової пошти</option>
                      <option value="np_locker">Самовивіз з поштоматів Нової пошти</option>
                    </select>
                  </div>
                )}
              </section>

              <section className={styles.card}>
                <button
                  type="button"
                  className={styles.accordionHeader}
                  onClick={() => toggleSection('payment')}
                >
                  <span>{language === 'ua' ? 'Оплата' : 'Payment'}</span>
                  {openSections.payment ? <ChevronUp size={18} /> : <ChevronDown size={18} />}
                </button>
                {openSections.payment && (
                  <div className={styles.radioGrid}>
                    {(
                      [
                        ['cod', 'Оплата під час отримання товару'],
                        ['pay_now', 'Оплата зараз'],
                        ['bank_individual', 'Безготівковий для фізичних осіб'],
                        ['bank_business', 'Безготівковий для юридичних осіб'],
                        ['installments', 'Кредит та оплата частинами'],
                      ] as const
                    ).map(([value, label]) => (
                      <label key={value} className={styles.radioCard}>
                        <input
                          type="radio"
                          name="payment"
                          checked={selectedPayment === value}
                          onChange={() => setSelectedPayment(value)}
                        />
                        <span>{label}</span>
                      </label>
                    ))}
                  </div>
                )}
              </section>

              <section className={styles.card}>
                <button
                  type="button"
                  className={styles.accordionHeader}
                  onClick={() => toggleSection('recipient')}
                >
                  <span>{language === 'ua' ? 'Отримувач' : 'Recipient'}</span>
                  {openSections.recipient ? <ChevronUp size={18} /> : <ChevronDown size={18} />}
                </button>
                {openSections.recipient && (
                  <div className={styles.grid2}>
                    <input value={fullName} onChange={(e) => setFullName(e.target.value)} />
                    <input value={phone} onChange={(e) => setPhone(e.target.value)} />
                  </div>
                )}
              </section>
            </>
          )}

          {!isAuthenticated && (
            <section className={styles.card}>
              <h2 className={styles.cardTitle}>
                {language === 'ua' ? 'Спосіб оплати' : 'Payment method'}
              </h2>
              <div className={styles.radioGrid}>
                {(
                  [
                    ['cod', 'Оплата під час отримання товару'],
                    ['pay_now', 'Оплата зараз'],
                    ['bank_individual', 'Безготівковий для фізичних осіб'],
                    ['bank_business', 'Безготівковий для юридичних осіб'],
                    ['installments', 'Кредит та оплата частинами'],
                  ] as const
                ).map(([value, label]) => (
                  <label key={value} className={styles.radioCard}>
                    <input
                      type="radio"
                      name="payment"
                      checked={selectedPayment === value}
                      onChange={() => setSelectedPayment(value)}
                    />
                    <span>{label}</span>
                  </label>
                ))}
              </div>
            </section>
          )}
        </div>

        <aside className={styles.summaryCard}>
          <div className={styles.promoRow}>
            <span>{language === 'ua' ? 'Промокоди' : 'Promo codes'}</span>
            <button
              type="button"
              className={styles.linkBtn}
              onClick={() => setPromoInputOpen((prev) => !prev)}
            >
              {language === 'ua' ? 'Додати' : 'Add'}
            </button>
          </div>
          {promoInputOpen && (
            <input
              type="text"
              className={styles.promoInput}
              placeholder="LUMO10"
              value={promoCode}
              onChange={(e) => setPromoCode(e.target.value)}
            />
          )}

          <div className={styles.summaryRow}>
            <span>{totalCount} {language === 'ua' ? 'товари на суму' : 'items'}</span>
            <span>{formatPrice(subtotal)}</span>
          </div>
          <div className={styles.summaryRow}>
            <span>{language === 'ua' ? 'Доставка' : 'Delivery'}</span>
            <span>{language === 'ua' ? 'Безкоштовно' : 'Free'}</span>
          </div>

          <div className={styles.totalRow}>
            <span>{language === 'ua' ? 'До сплати' : 'Total'}</span>
            <strong>{formatPrice(finalTotal)}</strong>
          </div>

          <button type="submit" className={styles.submitBtn}>
            {language === 'ua' ? 'Підтвердити замовлення' : 'Confirm order'}
          </button>

          <button
            type="button"
            className={styles.backBtn}
            onClick={() => navigate('/cart')}
          >
            {language === 'ua' ? 'Повернутися до кошика' : 'Back to cart'}
          </button>
        </aside>
      </form>
    </div>
  );
}