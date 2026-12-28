import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  ArrowRight,
  ChevronRight,
  Zap,
  Laptop,
  Smartphone,
  Gamepad2,
  WashingMachine,
  Home,
  Dumbbell,
  Shirt,
  Headphones,
  Tv,
  Camera,
  Watch,
  BatteryCharging,
  Battery,
  Wifi,
  Cable,
  Lightbulb,
  Tablet,
  Monitor,
  Cpu,
  Mouse,
  Keyboard,
  Wind,
  Sparkles,
  UtensilsCrossed,
  Armchair,
  Shield,
  Clock,
  Bike,
  Trophy,
  Tent,
  Fish,
  Music,
  ShoppingBag,
  Footprints,
  Baby,
  BedDouble,
  SprayCan,
  Brush,
  Flame,
  HeartPulse,
  Briefcase,
  Package,
  type LucideIcon,
} from 'lucide-react';
import { useTranslation } from '@/shared/i18n/useTranslation';
import {
  fetchCategories,
  type ApiCategory,
} from '@/features/catalog/api/catalogApi';
import styles from './CategoryMenu.module.css';

interface CategoryMenuProps {
  isOpen: boolean;
  onClose: () => void;
}

const CATEGORY_ICON_MAP: Record<string, LucideIcon> = {
  // 8 головних категорій
  'Енергонезалежність': Zap,
  "Ноутбуки та комп'ютери": Laptop,
  'Смартфони та електроніка': Smartphone,
  'Товари для геймерів': Gamepad2,
  'Побутова техніка': WashingMachine,
  'Товари для дому': Home,
  'Спорт і захоплення': Dumbbell,
  'Одяг та прикраси': Shirt,

  // Енергонезалежність
  'Зарядні станції': BatteryCharging,
  'Джерела безперебійного живлення': BatteryCharging,
  'Повербанки': Battery,
  'Маршрутизатори': Wifi,
  'Кабелі та адаптери': Cable,
  'Генератори': Zap,
  'Акумулятори та батарейки': Battery,
  'Освітлення': Lightbulb,

  // Ноутбуки та комп'ютери
  'Ноутбуки': Laptop,
  'Планшети': Tablet,
  "Комп'ютери": Monitor,
  'Монітори': Monitor,
  'Комплектуючі': Cpu,
  'Аксесуари для ноутбуків і ПК': Mouse,

  // Смартфони та електроніка
  'Телефони': Smartphone,
  'Аксесуари до телефонів': Cable,
  'Телевізори': Tv,
  'Фото та відео': Camera,
  'Портативна електроніка': Watch,
  'Аудіотехніка': Headphones,

  // Товари для геймерів
  'PlayStation': Gamepad2,
  'Ігрові ноутбуки': Laptop,
  "Ігрові комп'ютери": Cpu,
  'Ігрові монітори': Monitor,
  'Комплектуючі для геймерів': Cpu,
  'Ігрова периферія': Keyboard,

  // Побутова техніка
  'Велика побутова техніка': WashingMachine,
  'Догляд та прибирання': Brush,
  'Кліматична техніка': Wind,
  "Краса і здоров'я": HeartPulse,
  'Кухня': UtensilsCrossed,

  // Товари для дому
  'Меблі': Armchair,
  'Домашній текстиль': BedDouble,
  'Система охорони і безпеки': Shield,
  'Посуд': UtensilsCrossed,
  'Інвентар для дому та офісу': Briefcase,
  'Господарські товари': Brush,
  'Побутова хімія': SprayCan,
  'Годинники': Clock,

  // Спорт і захоплення
  'Тренажери та спортивне обладнання': Dumbbell,
  'Фітнес та аеробіка': HeartPulse,
  'Спортивні аксесуари': Trophy,
  'БАДи': Sparkles,
  'Велосипеди та аксесуари': Bike,
  'Електротранспорт': Zap,
  'Ігрові види спорту': Trophy,
  'Бокс і єдиноборства': Flame,
  'Басейн і аквафітнес': Wind,
  'Туризм і кемпінг': Tent,
  'Риболовля': Fish,
  'Музичні інструменти': Music,

  // Одяг та прикраси
  'Одяг для жінок': Shirt,
  'Одяг для чоловіків': Shirt,
  'Дитячий одяг': Baby,
  'Жіноче взуття': Footprints,
  'Чоловіче взуття': Footprints,
  'Дитяче взуття': Footprints,
  'Аксесуари для жінок': ShoppingBag,
  'Аксесуари для чоловіків': Watch,
  'Аксесуари для дітей': Baby,
};

function getCategoryIcon(name: string): LucideIcon {
  return CATEGORY_ICON_MAP[name] ?? Package;
}

export function CategoryMenu({ isOpen, onClose }: CategoryMenuProps) {
  const { language } = useTranslation();
  const [categories, setCategories] = useState<ApiCategory[]>([]);
  const [activeId, setActiveId] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    let isCancelled = false;

    fetchCategories()
      .then((data) => {
        if (isCancelled) return;
        setCategories(data);
        if (data.length > 0) {
          setActiveId((prev) => prev ?? data[0].id);
        }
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
    if (!isOpen) return;

    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };

    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [isOpen, onClose]);

  if (!isOpen) return null;

  const getLabel = (cat: ApiCategory) =>
    language === 'en' && cat.nameEn ? cat.nameEn : cat.name;

  const activeCategory =
    categories.find((c) => c.id === activeId) ?? categories[0] ?? null;

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div
        className={styles.panel}
        onClick={(e) => e.stopPropagation()}
        role="dialog"
        aria-label={language === 'ua' ? 'Каталог категорій' : 'Category catalog'}
      >
        {isLoading ? (
          <div style={{ padding: '24px 32px', gridColumn: '1 / -1' }}>
            {language === 'ua' ? 'Завантаження категорій...' : 'Loading categories...'}
          </div>
        ) : (
          <>
            <ul className={styles.categoriesList}>
              {categories.map((category) => {
                const Icon = getCategoryIcon(category.name);
                const isActive = category.id === activeCategory?.id;

                return (
                  <li key={category.id}>
                    <Link
                      to={`/catalog/${category.id}`}
                      className={`${styles.categoryItem} ${isActive ? styles.categoryItemActive : ''}`}
                      onMouseEnter={() => setActiveId(category.id)}
                      onClick={onClose}
                    >
                      <span className={styles.categoryItemLeft}>
                        <Icon size={18} strokeWidth={1.75} />
                        <span>{getLabel(category)}</span>
                      </span>
                      <ArrowRight size={15} />
                    </Link>
                  </li>
                );
              })}
            </ul>

            <div className={styles.subcategoriesArea}>
              {activeCategory && (
                <>
                  <Link
                    to={`/catalog/${activeCategory.id}`}
                    className={styles.activeTitle}
                    onClick={onClose}
                  >
                    {getLabel(activeCategory)}
                  </Link>

                  {activeCategory.children?.length > 0 ? (
                    <div className={styles.subcategoriesGrid}>
                      {activeCategory.children.map((sub) => {
                        const SubIcon = getCategoryIcon(sub.name);

                        return (
                          <Link
                            key={sub.id}
                            to={`/catalog/${sub.id}`}
                            className={styles.subcategoryCard}
                            onClick={onClose}
                          >
                            <span className={styles.subcategoryLeft}>
                              <SubIcon size={20} strokeWidth={1.6} />
                              <span>{getLabel(sub)}</span>
                            </span>
                            <ChevronRight size={16} className={styles.chevron} />
                          </Link>
                        );
                      })}
                    </div>
                  ) : (
                    <p style={{ color: 'var(--color-text-secondary)', fontSize: 14 }}>
                      {language === 'ua'
                        ? 'Натисніть на категорію, щоб переглянути товари.'
                        : 'Click the category to browse products.'}
                    </p>
                  )}
                </>
              )}
            </div>
          </>
        )}
      </div>
    </div>
  );
}