import { useState, type ReactNode } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import {
  Bell,
  Check,
  ChevronDown,
  ChevronUp,
  Heart,
  LogOut,
  MapPin,
  Package,
  Truck,
  User,
} from 'lucide-react';
import { useAuth } from '@/features/auth/model/useAuth';
import { useWishlist } from '@/features/wishlist/model/useWishlist';
import {
  useCart,
  type DeliverySettings,
  type PaymentMethod,
} from '@/features/cart/model/useCart';
import { useTranslation } from '@/shared/i18n/useTranslation';
import styles from './ProfilePage.module.css';

type ProfileTab = 'profile' | 'orders' | 'wishlist' | 'addresses' | 'notifications';

type DeliveryMethod =
  | 'store'
  | 'pickup'
  | 'courier'
  | 'lumo_postomat'
  | 'np_branch'
  | 'np_postomat';

const DELIVERY_TO_CTX: Record<DeliveryMethod, DeliverySettings['method']> = {
  store: 'lumo_store',
  pickup: 'lumo_pickup',
  courier: 'lumo_courier',
  lumo_postomat: 'lumo_locker',
  np_branch: 'np_branch',
  np_postomat: 'np_locker',
};

const CTX_TO_DELIVERY: Record<DeliverySettings['method'], DeliveryMethod> = {
  lumo_store: 'store',
  lumo_pickup: 'pickup',
  lumo_courier: 'courier',
  lumo_locker: 'lumo_postomat',
  np_branch: 'np_branch',
  np_locker: 'np_postomat',
};

const PAYMENT_TO_CTX: Record<string, PaymentMethod> = {
  cod: 'cod',
  pay_now: 'pay_now',
  card_individual: 'bank_individual',
  card_legal: 'bank_business',
  credit: 'installments',
};

const CTX_TO_PAYMENT: Record<PaymentMethod, string> = {
  cod: 'cod',
  pay_now: 'pay_now',
  bank_individual: 'card_individual',
  bank_business: 'card_legal',
  installments: 'credit',
};

interface DeliveryOption {
  id: DeliveryMethod;
  title: string;
  logo: string;
  logoAlt: string;
  isFree?: boolean;
  price?: string;
  smartNote?: string;
}

const DELIVERY_OPTIONS: DeliveryOption[] = [
  {
    id: 'store',
    title: 'Самовивіз з наших магазинів',
    logo: '/logo.svg',
    logoAlt: 'Lumo',
    isFree: true,
  },
  {
    id: 'pickup',
    title: 'Самовивіз з точки видачі Lumo',
    logo: '/logo.svg',
    logoAlt: 'Lumo',
    isFree: true,
  },
  {
    id: 'courier',
    title: 'Кур’єр на вашу адресу',
    logo: '/logo.svg',
    logoAlt: 'Lumo',
    price: '119₴',
    smartNote: 'Безкоштовно з Smart',
  },
  {
    id: 'lumo_postomat',
    title: 'Самовивіз з поштомату Lumo',
    logo: '/logo.svg',
    logoAlt: 'Lumo',
    isFree: true,
  },
  {
    id: 'np_branch',
    title: 'Самовивіз з Нової пошти',
    logo: '/images/icons/nova-poshta.png',
    logoAlt: 'Нова пошта',
    price: '119₴',
    smartNote: 'Безкоштовно з Smart',
  },
  {
    id: 'np_postomat',
    title: 'Самовивіз з поштоматів Нової пошти',
    logo: '/images/icons/nova-poshta.png',
    logoAlt: 'Нова пошта',
    price: '119₴',
    smartNote: 'Безкоштовно з Smart',
  },
];

const PAYMENT_OPTIONS = [
  {
    id: 'cod',
    title: 'Оплата під час отримання товару',
    subtitle: '',
    col: 1,
  },
  {
    id: 'card_individual',
    title: 'Безготівковий для фізичних осіб',
    subtitle: 'Оплата для фізичних осіб через розрахунковий рахунок',
    col: 2,
  },
  {
    id: 'pay_now',
    title: 'Оплата зараз',
    subtitle: '',
    col: 1,
  },
  {
    id: 'credit',
    title: 'Кредит та оплата частинами',
    subtitle: 'Оформлення кредитів у банках партнерів',
    col: 2,
  },
  {
    id: 'card_legal',
    title: 'Безготівкових для юридичних осіб',
    subtitle: 'Оплата для юридичних осіб через розрахунковий рахунок',
    col: 1,
  },
];

const HOBBIES = [
  'Кібер спорт',
  'Фітнес',
  'Hand made',
  'Садівництво',
  'Велосипед',
  'Малювання',
  'Біг',
  'Туризм',
  'Музика',
  'Полювання',
  'Рибальство',
  'Йога',
];

const PETS = [
  'Собака',
  'Гризун',
  'Папуга',
  'Плазун',
  'Кіт',
  'Тхір',
  'Кролик',
  'Інша тварина',
  'Рибки',
  'Немає тварин',
];

const EXTRA_INFO = [
  'Цей акаунт використовується юридичною особою, представником компанії або приватним підприємцем',
  'Не зберігати мої карти для оплати онлайн (раніше додані картки можна видалити в розділі "Гаманець")',
  'Я маю автомобіль',
  'Я маю дитину',
  'Не друкувати паперові чеки та гарантійні талони',
];

const NOTIFICATION_TOPICS = [
  'Отримувати повідомлення про статус замовлень',
  'Новини та персональні пропозиції',
  'Зниження ціни та поява товару в наявності',
  'Відповіді на ваші відгуки та запитання',
];

const NOTIFICATION_CHANNELS = [
  'повідомлення у Viber або Telegram',
  'Push-повідомлення у браузері',
  'Електронна пошта',
  'SMS-повідомлення',
];

function Accordion({
  title,
  isOpen,
  onToggle,
  children,
}: {
  title: string;
  isOpen: boolean;
  onToggle: () => void;
  children: ReactNode;
}) {
  return (
    <div className={styles.accordion}>
      <button type="button" className={styles.accordionHead} onClick={onToggle}>
        <span>{title}</span>
        {isOpen ? <ChevronDown size={18} /> : <ChevronUp size={18} />}
      </button>
      {isOpen && <div className={styles.accordionBody}>{children}</div>}
    </div>
  );
}

function DeliverySection({
  city,
  setCity,
  deliveryMethod,
  setDeliveryMethod,
  showAllDelivery,
  setShowAllDelivery,
  branch,
  setBranch,
  otherRecipient,
  setOtherRecipient,
}: {
  city: string;
  setCity: (v: string) => void;
  deliveryMethod: DeliveryMethod;
  setDeliveryMethod: (v: DeliveryMethod) => void;
  showAllDelivery: boolean;
  setShowAllDelivery: (v: boolean) => void;
  branch: string;
  setBranch: (v: string) => void;
  otherRecipient: boolean;
  setOtherRecipient: (v: boolean) => void;
}) {
  const visibleOptions = showAllDelivery
    ? DELIVERY_OPTIONS
    : DELIVERY_OPTIONS.slice(0, 3);

  return (
    <div>
      <div className={styles.cityBlock}>
        <label className={styles.field} style={{ maxWidth: 260 }}>
          <span>Місто доставки</span>
          <select
            className={styles.input}
            value={city}
            onChange={(e) => setCity(e.target.value)}
          >
            <option value="м.Вінниця">м.Вінниця</option>
            <option value="м.Київ">м.Київ</option>
            <option value="м.Львів">м.Львів</option>
            <option value="м.Одеса">м.Одеса</option>
          </select>
        </label>
      </div>

      <div className={styles.deliverySubTitle}>
        <span>Доставка</span>
        <ChevronDown size={16} />
      </div>

      <div className={styles.deliveryList}>
        {visibleOptions.map((opt) => {
          const isActive = deliveryMethod === opt.id;
          return (
            <div
              key={opt.id}
              className={`${styles.deliveryRow} ${isActive ? styles.deliveryRowActive : ''}`}
              onClick={() => setDeliveryMethod(opt.id)}
            >
              <div className={styles.deliveryMain}>
                <input
                  type="radio"
                  name="delivery_method"
                  checked={isActive}
                  onChange={() => setDeliveryMethod(opt.id)}
                  className={styles.customRadio}
                />
                <img
                  src={opt.logo}
                  alt={opt.logoAlt}
                  className={
                    opt.logo.includes('nova-poshta')
                      ? styles.npLogo
                      : styles.lumoLogo
                  }
                />
                <span className={styles.deliveryTitle}>{opt.title}</span>

                <div className={styles.deliveryPriceCol}>
                  {opt.isFree ? (
                    <span className={styles.freeText}>Безкоштовно</span>
                  ) : (
                    <>
                      <span className={styles.priceText}>{opt.price}</span>
                      {opt.smartNote && (
                        <span className={styles.smartNote}>{opt.smartNote}</span>
                      )}
                    </>
                  )}
                </div>
              </div>

              {isActive && opt.id === 'store' && (
                <div
                  className={styles.branchRow}
                  onClick={(e) => e.stopPropagation()}
                >
                  <select
                    className={styles.branchSelect}
                    value={branch}
                    onChange={(e) => setBranch(e.target.value)}
                  >
                    <option value="">Виберіть відповідне відділення</option>
                    <option value="vul_soborna">вул. Соборна, 42</option>
                    <option value="vul_kel">вул. Келецька, 102</option>
                    <option value="pr_kosm">пр. Космонавтів, 30</option>
                  </select>
                  <button type="button" className={styles.mapBtn}>
                    Обрати на мапі
                  </button>
                </div>
              )}
            </div>
          );
        })}
      </div>

      <button
        type="button"
        className={styles.toggleListBtn}
        onClick={() => setShowAllDelivery(!showAllDelivery)}
      >
        {showAllDelivery ? (
          <>
            <ChevronUp size={16} />
            <span>Приховати список</span>
          </>
        ) : (
          <>
            <ChevronDown size={16} />
            <span>Показати список</span>
          </>
        )}
      </button>

      <label className={styles.otherRecipient}>
        <input
          type="checkbox"
          checked={otherRecipient}
          onChange={(e) => setOtherRecipient(e.target.checked)}
        />
        <div>
          <div className={styles.otherTitle}>Отримуватиме інша людина</div>
          <div className={styles.otherSub}>
            За замовчувачем отримувачем вказані ваші дані з профілю
          </div>
        </div>
      </label>
    </div>
  );
}

function PaymentSection({
  paymentMethod,
  setPaymentMethod,
}: {
  paymentMethod: string;
  setPaymentMethod: (v: string) => void;
}) {
  return (
    <div className={styles.paymentGrid}>
      {PAYMENT_OPTIONS.map((opt) => {
        const isActive = paymentMethod === opt.id;
        return (
          <label key={opt.id} className={styles.paymentRow}>
            <input
              type="radio"
              name="payment_method"
              checked={isActive}
              onChange={() => setPaymentMethod(opt.id)}
              className={styles.customRadio}
            />
            <div
              className={`${styles.paymentCard} ${isActive ? styles.paymentCardActive : ''}`}
            >
              <div className={styles.paymentTitle}>{opt.title}</div>
              {opt.subtitle && (
                <div className={styles.paymentSub}>{opt.subtitle}</div>
              )}
            </div>
          </label>
        );
      })}
    </div>
  );
}

export function ProfilePage({
  initialTab = 'profile',
}: {
  initialTab?: ProfileTab;
}) {
  const { user, logout } = useAuth();
  const { items: wishlistItems, removeFromWishlist } = useWishlist();
  const {
    orders,
    cancelOrder,
    deliverySettings,
    paymentMethod: savedPaymentMethod,
    updateDeliveryAndPayment,
  } = useCart();
  const { language } = useTranslation();
  const navigate = useNavigate();

  const [activeTab, setActiveTab] = useState<ProfileTab>(initialTab);
  const [savedNotice, setSavedNotice] = useState(false);

  // Особисті дані
  const [lastName, setLastName] = useState(user?.lastName ?? '');
  const [firstName, setFirstName] = useState(user?.firstName ?? '');
  const [middleName, setMiddleName] = useState(user?.middleName ?? '');
  const [phoneNumber, setPhoneNumber] = useState(user?.phoneNumber ?? '+380 ');
  const [birthDate, setBirthDate] = useState('');
  const [gender, setGender] = useState('Чоловіча');

  // Акордеони профілю
  const [extraOpen, setExtraOpen] = useState(true);
  const [hobbiesOpen, setHobbiesOpen] = useState(true);
  const [petsOpen, setPetsOpen] = useState(true);
  const [infoOpen, setInfoOpen] = useState(true);

  const [selectedHobbies, setSelectedHobbies] = useState<string[]>([]);
  const [selectedPets, setSelectedPets] = useState<string[]>([]);
  const [selectedExtra, setSelectedExtra] = useState<string[]>([]);

  // Акордеони замовлень
  const [ordersOpen, setOrdersOpen] = useState(false);
  const [deliveryOpen, setDeliveryOpen] = useState(false);
  const [paymentOpen, setPaymentOpen] = useState(false);

  // Доставка і оплата
  const [city, setCity] = useState(deliverySettings.city || 'м.Вінниця');
  const [deliveryMethod, setDeliveryMethod] = useState<DeliveryMethod>(
    CTX_TO_DELIVERY[deliverySettings.method] ?? 'store'
  );
  const [showAllDelivery, setShowAllDelivery] = useState(false);
  const [branch, setBranch] = useState(deliverySettings.branch || '');
  const [otherRecipient, setOtherRecipient] = useState(false);
  const [paymentMethod, setPaymentMethod] = useState(
    CTX_TO_PAYMENT[savedPaymentMethod] ?? 'pay_now'
  );

  // Сповіщення
  const [topics, setTopics] = useState<string[]>([NOTIFICATION_TOPICS[0]]);
  const [channels, setChannels] = useState<string[]>([NOTIFICATION_CHANNELS[2]]);
  const [disableAds, setDisableAds] = useState(false);

  const fullNameDisplay =
    [lastName, firstName, middleName].filter(Boolean).join(' ') ||
    user?.fullName ||
    user?.email ||
    'Користувач Lumo';

  const shortNameDisplay =
    [lastName, firstName].filter(Boolean).join(' ') || user?.email || 'Профіль';

  const toggleItem = (
    list: string[],
    value: string,
    setter: (v: string[]) => void
  ) => {
    setter(
      list.includes(value)
        ? list.filter((item) => item !== value)
        : [...list, value]
    );
  };

  const handleSave = () => {
    updateDeliveryAndPayment(
      {
        method: DELIVERY_TO_CTX[deliveryMethod],
        city,
        address: deliverySettings.address || '',
        branch,
      },
      PAYMENT_TO_CTX[paymentMethod] ?? 'cod'
    );
    setSavedNotice(true);
    setTimeout(() => setSavedNotice(false), 3000);
  };

  const handleLogout = async () => {
    await logout();
    navigate('/');
  };

  const subtitleText =
    activeTab === 'notifications'
      ? language === 'ua'
        ? 'Жодного спаму - лише приємні новини.'
        : 'No spam — only good news.'
      : activeTab === 'orders'
        ? language === 'ua'
          ? 'Технології, які працюють на вас!'
          : 'Technology that works for you!'
        : null;

  return (
    <div className={`container ${styles.page}`}>
      <div className={styles.breadcrumbs}>
        <Link to="/">{language === 'ua' ? 'Головна' : 'Home'}</Link>
        <span>/</span>
        <span>{language === 'ua' ? 'Особисті дані' : 'Personal data'}</span>
      </div>

      <h1 className={styles.pageTitle}>
        {language === 'ua' ? 'Мій акаунт Lumo' : 'My Lumo Account'}
      </h1>
      {subtitleText && <p className={styles.pageSubtitle}>{subtitleText}</p>}

      <div className={styles.grid}>
        {/* Ліва колонка */}
        <aside className={styles.sidebar}>
          <div className={styles.navCard}>
            <div className={styles.userHead}>
              <User size={22} className={styles.userIcon} />
              <div>
                <div className={styles.userName}>{shortNameDisplay}</div>
                <div className={styles.userGreeting}>
                  {language === 'ua'
                    ? 'Раді бачити в LUMO'
                    : 'Glad to see you in LUMO'}
                </div>
              </div>
            </div>

            <nav className={styles.nav}>
              <button
                type="button"
                className={`${styles.navItem} ${activeTab === 'profile' ? styles.navItemActive : ''}`}
                onClick={() => setActiveTab('profile')}
              >
                <User size={18} />
                <span>{language === 'ua' ? 'Мій профіль' : 'My profile'}</span>
              </button>

              <button
                type="button"
                className={`${styles.navItem} ${activeTab === 'orders' ? styles.navItemActive : ''}`}
                onClick={() => setActiveTab('orders')}
              >
                <Truck size={18} />
                <span>{language === 'ua' ? 'Мої замовлення' : 'My orders'}</span>
              </button>

              <button
                type="button"
                className={`${styles.navItem} ${activeTab === 'wishlist' ? styles.navItemActive : ''}`}
                onClick={() => setActiveTab('wishlist')}
              >
                <Heart size={18} />
                <span>
                  {language === 'ua' ? 'Улюблене' : 'Wishlist'}
                  {wishlistItems.length > 0 ? `: ${wishlistItems.length}` : ''}
                </span>
              </button>

              <button
                type="button"
                className={`${styles.navItem} ${activeTab === 'addresses' ? styles.navItemActive : ''}`}
                onClick={() => setActiveTab('addresses')}
              >
                <MapPin size={18} />
                <span>
                  {language === 'ua' ? 'Адреси доставки' : 'Delivery addresses'}
                </span>
              </button>

              <button
                type="button"
                className={`${styles.navItem} ${activeTab === 'notifications' ? styles.navItemActive : ''}`}
                onClick={() => setActiveTab('notifications')}
              >
                <Bell size={18} />
                <span>{language === 'ua' ? 'Сповіщення' : 'Notifications'}</span>
              </button>

              <button
                type="button"
                className={styles.navItem}
                onClick={handleLogout}
              >
                <LogOut size={18} />
                <span>{language === 'ua' ? 'Вийти' : 'Log out'}</span>
              </button>
            </nav>
          </div>

          <div className={styles.helpCard}>
            <h3>{language === 'ua' ? 'Ми поруч' : 'We are here to help'}</h3>
            <p>
              {language === 'ua'
                ? 'Допоможемо із замовленням або вибором товару.'
                : 'We will help with your order or product selection.'}
            </p>
            <div className={styles.helpPhone}>0 800 000 000</div>
            <div className={styles.helpHours}>
              {language === 'ua' ? 'Щодня: 09:00–20:00' : 'Daily: 09:00–20:00'}
            </div>
          </div>
        </aside>

        {/* Права колонка */}
        <section className={styles.content}>
          {activeTab === 'profile' && (
            <>
              <div className={styles.card}>
                <h2 className={styles.cardTitle}>
                  {language === 'ua' ? 'Особисті дані' : 'Personal data'}
                </h2>

                <div className={styles.fullNameRow}>
                  <User size={28} className={styles.avatarIcon} />
                  <input
                    type="text"
                    className={styles.input}
                    value={fullNameDisplay}
                    readOnly
                  />
                </div>

                <div className={styles.formGrid}>
                  <label className={styles.field}>
                    <span>{language === 'ua' ? 'Прізвище' : 'Last name'}</span>
                    <input
                      type="text"
                      className={styles.input}
                      value={lastName}
                      onChange={(e) => setLastName(e.target.value)}
                    />
                  </label>

                  <label className={styles.field}>
                    <span>{language === 'ua' ? "Ім'я" : 'First name'}</span>
                    <input
                      type="text"
                      className={styles.input}
                      value={firstName}
                      onChange={(e) => setFirstName(e.target.value)}
                    />
                  </label>

                  <label className={styles.field}>
                    <span>
                      {language === 'ua' ? 'По батькові' : 'Middle name'}
                    </span>
                    <input
                      type="text"
                      className={styles.input}
                      value={middleName}
                      onChange={(e) => setMiddleName(e.target.value)}
                    />
                  </label>

                  <label className={styles.field}>
                    <span>
                      {language === 'ua' ? 'Номер телефону' : 'Phone number'}
                    </span>
                    <input
                      type="tel"
                      className={styles.input}
                      value={phoneNumber}
                      onChange={(e) => setPhoneNumber(e.target.value)}
                    />
                  </label>

                  <label className={styles.field}>
                    <div className={styles.labelRow}>
                      <span>
                        {language === 'ua' ? 'Дата народження' : 'Date of birth'}
                      </span>
                      <span className={styles.optional}>
                        {language === 'ua' ? "Необов'язково" : 'Optional'}
                      </span>
                    </div>
                    <input
                      type="date"
                      className={styles.input}
                      value={birthDate}
                      onChange={(e) => setBirthDate(e.target.value)}
                    />
                  </label>

                  <label className={styles.field}>
                    <div className={styles.labelRow}>
                      <span>{language === 'ua' ? 'Стать' : 'Gender'}</span>
                      <span className={styles.optional}>
                        {language === 'ua' ? "Необов'язково" : 'Optional'}
                      </span>
                    </div>
                    <select
                      className={styles.input}
                      value={gender}
                      onChange={(e) => setGender(e.target.value)}
                    >
                      <option value="Чоловіча">
                        {language === 'ua' ? 'Чоловіча' : 'Male'}
                      </option>
                      <option value="Жіноча">
                        {language === 'ua' ? 'Жіноча' : 'Female'}
                      </option>
                      <option value="Не вказувати">
                        {language === 'ua'
                          ? 'Не вказувати'
                          : 'Prefer not to say'}
                      </option>
                    </select>
                  </label>
                </div>
              </div>

              <div className={styles.card}>
                <button
                  type="button"
                  className={styles.sectionToggle}
                  onClick={() => setExtraOpen((prev) => !prev)}
                >
                  <span>
                    {language === 'ua'
                      ? 'Додаткові дані'
                      : 'Additional details'}
                  </span>
                  {extraOpen ? (
                    <ChevronDown size={20} />
                  ) : (
                    <ChevronUp size={20} />
                  )}
                </button>

                {extraOpen && (
                  <div className={styles.extraSections}>
                    <div>
                      <button
                        type="button"
                        className={styles.subToggle}
                        onClick={() => setHobbiesOpen((prev) => !prev)}
                      >
                        <span>
                          {language === 'ua' ? 'Захоплення' : 'Hobbies'}
                        </span>
                        <ChevronDown size={16} />
                      </button>
                      {hobbiesOpen && (
                        <div className={styles.checkGrid3}>
                          {HOBBIES.map((item) => (
                            <label key={item} className={styles.checkboxLabel}>
                              <input
                                type="checkbox"
                                checked={selectedHobbies.includes(item)}
                                onChange={() =>
                                  toggleItem(
                                    selectedHobbies,
                                    item,
                                    setSelectedHobbies
                                  )
                                }
                              />
                              <span>{item}</span>
                            </label>
                          ))}
                        </div>
                      )}
                    </div>

                    <div>
                      <button
                        type="button"
                        className={styles.subToggle}
                        onClick={() => setPetsOpen((prev) => !prev)}
                      >
                        <span>
                          {language === 'ua' ? 'Домашні тварини' : 'Pets'}
                        </span>
                        <ChevronDown size={16} />
                      </button>
                      {petsOpen && (
                        <div className={styles.checkGrid2}>
                          {PETS.map((item) => (
                            <label key={item} className={styles.checkboxLabel}>
                              <input
                                type="checkbox"
                                checked={selectedPets.includes(item)}
                                onChange={() =>
                                  toggleItem(selectedPets, item, setSelectedPets)
                                }
                              />
                              <span>{item}</span>
                            </label>
                          ))}
                        </div>
                      )}
                    </div>

                    <div>
                      <button
                        type="button"
                        className={styles.subToggle}
                        onClick={() => setInfoOpen((prev) => !prev)}
                      >
                        <span>
                          {language === 'ua'
                            ? 'Додаткова інформація'
                            : 'Extra information'}
                        </span>
                        <ChevronDown size={16} />
                      </button>
                      {infoOpen && (
                        <div className={styles.checkGrid3}>
                          {EXTRA_INFO.map((item) => (
                            <label key={item} className={styles.checkboxLabel}>
                              <input
                                type="checkbox"
                                checked={selectedExtra.includes(item)}
                                onChange={() =>
                                  toggleItem(
                                    selectedExtra,
                                    item,
                                    setSelectedExtra
                                  )
                                }
                              />
                              <span>{item}</span>
                            </label>
                          ))}
                        </div>
                      )}
                    </div>
                  </div>
                )}
              </div>
            </>
          )}

          {activeTab === 'orders' && (
            <div className={styles.stack}>
              <Accordion
                title={language === 'ua' ? 'Мої замовлення' : 'My orders'}
                isOpen={ordersOpen}
                onToggle={() => setOrdersOpen((prev) => !prev)}
              >
                {orders.length === 0 ? (
                  <div className={styles.emptyOrders}>
                    <Package size={64} className={styles.emptyIcon} />
                    <h3>
                      {language === 'ua'
                        ? 'Список замовлень порожній'
                        : 'Your order list is empty'}
                    </h3>
                    <p>
                      {language === 'ua'
                        ? 'Ви ще нічого не замовляли, але це легко виправити!'
                        : 'You have not ordered anything yet, but that is easy to fix!'}
                    </p>
                    <Link to="/catalog" className={styles.limeBtn}>
                      {language === 'ua' ? 'До покупок' : 'Go shopping'}
                    </Link>
                  </div>
                ) : (
                  <div className={styles.stack}>
                    {orders.map((order) => {
                      const isCancelled = order.status === 'cancelled';

                      return (
                        <div key={order.id} className={styles.card}>
                          <div
                            style={{
                              display: 'flex',
                              justifyContent: 'space-between',
                              alignItems: 'center',
                              marginBottom: 8,
                              gap: 12,
                            }}
                          >
                            <strong>
                              {language === 'ua' ? 'Замовлення' : 'Order'} №{' '}
                              {order.number}
                            </strong>
                            <span style={{ fontSize: 13, color: '#6b7280' }}>
                              {order.createdAt}
                            </span>
                          </div>
                          <div
                            style={{
                              fontSize: 14,
                              color: '#374151',
                              marginBottom: 6,
                            }}
                          >
                            {order.deliveryLabel} • {order.paymentLabel}
                          </div>
                          <div
                            style={{
                              display: 'flex',
                              justifyContent: 'space-between',
                              alignItems: 'center',
                              fontWeight: 600,
                              marginBottom: 10,
                            }}
                          >
                            <span>
                              {order.itemsCount}{' '}
                              {language === 'ua' ? 'тов.' : 'items'}
                            </span>
                            <span>
                              {order.totalAmount.toLocaleString('uk-UA')} ₴
                            </span>
                          </div>
                          <div
                            style={{
                              display: 'flex',
                              justifyContent: 'space-between',
                              alignItems: 'center',
                              gap: 12,
                            }}
                          >
                            <span
                              style={{
                                fontSize: 13,
                                fontWeight: 600,
                                color: isCancelled ? '#dc2626' : '#15803d',
                              }}
                            >
                              {isCancelled
                                ? language === 'ua'
                                  ? 'Скасовано'
                                  : 'Cancelled'
                                : language === 'ua'
                                  ? 'Активне'
                                  : 'Active'}
                            </span>

                            {!isCancelled && (
                              <button
                                type="button"
                                className={styles.removeWishBtn}
                                onClick={() => cancelOrder(order.id)}
                              >
                                {language === 'ua'
                                  ? 'Скасувати замовлення'
                                  : 'Cancel order'}
                              </button>
                            )}
                          </div>
                        </div>
                      );
                    })}
                  </div>
                )}
              </Accordion>

              <Accordion
                title={
                  language === 'ua' ? 'Адреса доставки' : 'Delivery address'
                }
                isOpen={deliveryOpen}
                onToggle={() => setDeliveryOpen((prev) => !prev)}
              >
                <DeliverySection
                  city={city}
                  setCity={setCity}
                  deliveryMethod={deliveryMethod}
                  setDeliveryMethod={setDeliveryMethod}
                  showAllDelivery={showAllDelivery}
                  setShowAllDelivery={setShowAllDelivery}
                  branch={branch}
                  setBranch={setBranch}
                  otherRecipient={otherRecipient}
                  setOtherRecipient={setOtherRecipient}
                />
              </Accordion>

              <Accordion
                title={language === 'ua' ? 'Оплата' : 'Payment'}
                isOpen={paymentOpen}
                onToggle={() => setPaymentOpen((prev) => !prev)}
              >
                <PaymentSection
                  paymentMethod={paymentMethod}
                  setPaymentMethod={setPaymentMethod}
                />
              </Accordion>
            </div>
          )}

          {activeTab === 'wishlist' && (
            <div className={styles.card}>
              <h2 className={styles.cardTitle}>
                {language === 'ua' ? 'Улюблені товари' : 'Wishlist'}
              </h2>
              {wishlistItems.length === 0 ? (
                <div className={styles.emptyOrders}>
                  <Heart size={64} className={styles.emptyIcon} />
                  <h3>
                    {language === 'ua'
                      ? 'Тут поки що порожньо'
                      : 'Your wishlist is empty'}
                  </h3>
                  <p>
                    {language === 'ua'
                      ? 'Додавайте товари, які вам сподобалися, натискаючи на сердечко!'
                      : 'Save items you love by clicking the heart icon!'}
                  </p>
                  <Link to="/catalog" className={styles.limeBtn}>
                    {language === 'ua' ? 'До покупок' : 'Go shopping'}
                  </Link>
                </div>
              ) : (
                <div className={styles.wishlistGrid}>
                  {wishlistItems.map((item) => {
                    const isStringItem = typeof item === 'string';
                    const itemId = isStringItem ? item : item.id;
                    const itemName = isStringItem
                      ? item
                      : language === 'en' && item.nameEn
                        ? item.nameEn
                        : item.name;
                    const itemPrice = isStringItem ? undefined : item.price;
                    const itemImage = isStringItem ? undefined : item.imageUrl;

                    return (
                      <div key={itemId} className={styles.wishlistCard}>
                        <Link
                          to={`/product/${itemId}`}
                          className={styles.wishlistInfo}
                        >
                          {itemImage && (
                            <img
                              src={itemImage}
                              alt={itemName}
                              className={styles.wishlistImg}
                            />
                          )}
                          <div>
                            <div className={styles.wishlistName}>
                              {itemName}
                            </div>
                            {typeof itemPrice === 'number' && (
                              <div className={styles.wishlistPrice}>
                                {itemPrice.toLocaleString('uk-UA')} ₴
                              </div>
                            )}
                          </div>
                        </Link>
                        <button
                          type="button"
                          className={styles.removeWishBtn}
                          onClick={() => removeFromWishlist(itemId)}
                        >
                          {language === 'ua' ? 'Видалити' : 'Remove'}
                        </button>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          )}

          {activeTab === 'addresses' && (
            <div className={styles.card}>
              <h2 className={styles.cardTitle}>
                {language === 'ua' ? 'Адреса доставки' : 'Delivery address'}
              </h2>
              <DeliverySection
                city={city}
                setCity={setCity}
                deliveryMethod={deliveryMethod}
                setDeliveryMethod={setDeliveryMethod}
                showAllDelivery={showAllDelivery}
                setShowAllDelivery={setShowAllDelivery}
                branch={branch}
                setBranch={setBranch}
                otherRecipient={otherRecipient}
                setOtherRecipient={setOtherRecipient}
              />
            </div>
          )}

          {activeTab === 'notifications' && (
            <div className={styles.stack}>
              <div className={styles.notifGrid}>
                <div className={styles.card}>
                  <h2 className={styles.cardTitle}>
                    {language === 'ua' ? 'Сповіщення' : 'Notifications'}
                  </h2>
                  <div className={styles.checkStack}>
                    {NOTIFICATION_TOPICS.map((item) => (
                      <label key={item} className={styles.checkboxLabel}>
                        <input
                          type="checkbox"
                          checked={topics.includes(item)}
                          onChange={() => toggleItem(topics, item, setTopics)}
                        />
                        <span>{item}</span>
                      </label>
                    ))}
                  </div>
                </div>

                <div className={styles.card}>
                  <h2 className={styles.cardTitle}>
                    {language === 'ua'
                      ? 'Способи отримання'
                      : 'Delivery channels'}
                  </h2>
                  <div className={styles.checkStack}>
                    {NOTIFICATION_CHANNELS.map((item) => (
                      <label key={item} className={styles.checkboxLabel}>
                        <input
                          type="checkbox"
                          checked={channels.includes(item)}
                          onChange={() =>
                            toggleItem(channels, item, setChannels)
                          }
                        />
                        <span>{item}</span>
                      </label>
                    ))}
                  </div>
                </div>
              </div>

              <label className={styles.checkboxLabel}>
                <input
                  type="checkbox"
                  checked={disableAds}
                  onChange={(e) => setDisableAds(e.target.checked)}
                />
                <span>
                  {language === 'ua'
                    ? 'Вимкнути всі рекламні розсилки'
                    : 'Disable all promotional emails'}
                </span>
              </label>
            </div>
          )}

          {activeTab !== 'wishlist' && (
            <div className={styles.saveBar}>
              <button
                type="button"
                className={styles.saveBtn}
                onClick={handleSave}
              >
                {language === 'ua' ? 'Зберегти зміни' : 'Save changes'}
              </button>
              <div className={styles.confirmedText}>
                <Check size={16} />
                <span>
                  {savedNotice
                    ? language === 'ua'
                      ? 'Зміни збережено!'
                      : 'Changes saved!'
                    : language === 'ua'
                      ? 'Дані підтверджено'
                      : 'Data confirmed'}
                </span>
              </div>
            </div>
          )}
        </section>
      </div>
    </div>
  );
}