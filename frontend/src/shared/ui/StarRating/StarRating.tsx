import { useId } from 'react';
import styles from './StarRating.module.css';

interface StarRatingProps {
  rating: number;
  max?: number;
  size?: number;
  activeColor?: string;
  inactiveColor?: string;
}

const STAR_PATH =
  'M12 2l2.92 5.91 6.52.95-4.72 4.6 1.11 6.5L12 16.9l-5.83 3.06 1.11-6.5-4.72-4.6 6.52-.95L12 2z';

export function StarRating({
  rating,
  max = 5,
  size = 15,
  activeColor = '#F59E0B',
  inactiveColor = '#E2E8F0',
}: StarRatingProps) {
  const baseId = useId();

  return (
    <div className={styles.stars} aria-label={`Рейтинг ${rating} з ${max}`}>
      {Array.from({ length: max }).map((_, index) => {
        const fillPercent = Math.max(
          0,
          Math.min(100, (rating - index) * 100)
        );
        const gradientId = `${baseId}-star-${index}`;

        return (
          <svg
            key={index}
            width={size}
            height={size}
            viewBox="0 0 24 24"
            className={styles.star}
            aria-hidden="true"
          >
            <defs>
              <linearGradient id={gradientId} x1="0%" y1="0%" x2="100%" y2="0%">
                <stop offset={`${fillPercent}%`} stopColor={activeColor} />
                <stop offset={`${fillPercent}%`} stopColor={inactiveColor} />
              </linearGradient>
            </defs>
            <path d={STAR_PATH} fill={`url(#${gradientId})`} />
          </svg>
        );
      })}
    </div>
  );
}