import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowRight, ChevronRight } from 'lucide-react';
import { CATEGORIES_DATA } from '@/features/catalog/model/categoriesData';
import styles from './CategoryMenu.module.css';

interface CategoryMenuProps {
  isOpen: boolean;
  onClose: () => void;
}

export function CategoryMenu({ isOpen, onClose }: CategoryMenuProps) {
  const [activeId, setActiveId] = useState<string>(CATEGORIES_DATA[0].id);

  useEffect(() => {
    if (!isOpen) return;

    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };

    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [isOpen, onClose]);

  if (!isOpen) return null;

  const activeCategory =
    CATEGORIES_DATA.find((c) => c.id === activeId) ?? CATEGORIES_DATA[0];

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div
        className={styles.panel}
        onClick={(e) => e.stopPropagation()}
        role="dialog"
        aria-label="Каталог категорій"
      >
        <ul className={styles.categoriesList}>
          {CATEGORIES_DATA.map((category) => {
            const Icon = category.icon;
            const isActive = category.id === activeCategory.id;

            return (
              <li key={category.id}>
                <Link
                  to={`/catalog/${category.slug}`}
                  className={`${styles.categoryItem} ${isActive ? styles.categoryItemActive : ''}`}
                  onMouseEnter={() => setActiveId(category.id)}
                  onClick={onClose}
                >
                  <span className={styles.categoryItemLeft}>
                    <Icon size={18} strokeWidth={1.75} />
                    <span>{category.name}</span>
                  </span>
                  <ArrowRight size={15} />
                </Link>
              </li>
            );
          })}
        </ul>

        <div className={styles.subcategoriesArea}>
          <Link
            to={`/catalog/${activeCategory.slug}`}
            className={styles.activeTitle}
            onClick={onClose}
          >
            {activeCategory.name}
          </Link>

          <div className={styles.subcategoriesGrid}>
            {activeCategory.subcategories.map((sub) => {
              const SubIcon = sub.icon;

              return (
                <Link
                  key={sub.id}
                  to={`/catalog/${sub.slug}`}
                  className={styles.subcategoryCard}
                  onClick={onClose}
                >
                  <span className={styles.subcategoryLeft}>
                    <SubIcon size={20} strokeWidth={1.6} />
                    <span>{sub.name}</span>
                  </span>
                  <ChevronRight size={16} className={styles.chevron} />
                </Link>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
}