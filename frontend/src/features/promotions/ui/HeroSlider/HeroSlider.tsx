import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, ArrowRight } from 'lucide-react';
import styles from './HeroSlider.module.css';

interface HeroSlide {
  id: string;
  imageUrl: string;
  title: string;
  subtitle: string;
  ctaLabel: string;
  ctaLink: string;
  badge?: string;
}

const SLIDES: HeroSlide[] = [
  {
    id: 'main',
    imageUrl: '/images/hero/hero_main.png',
    title: 'Час вигідних\nпокупок',
    subtitle: 'Знаходь своє за приємними цінами',
    ctaLabel: 'До каталогу',
    ctaLink: '/catalog',
  },
  {
    id: 'audio',
    imageUrl: '/images/hero/hero_slide_2.png',
    title: 'Твій звук\nТвоя вигода',
    subtitle: 'Навушники для твого ритму життя',
    ctaLabel: 'До каталогу',
    ctaLink: '/catalog/audio',
    badge: 'До -20% на аудіо',
  },
  {
    id: 'sport',
    imageUrl: '/images/hero/hero_slide_3.png',
    title: 'Більше руху\nБільше вигоди',
    subtitle: 'Усе для тренувань та улюблених занять',
    ctaLabel: 'До каталогу',
    ctaLink: '/catalog/sport',
    badge: 'До -15% на спорт',
  },
  {
    id: 'home',
    imageUrl: '/images/hero/hero_slide_4.png',
    title: 'Смачний ранок\nпочинається вдома',
    subtitle: 'Техніка для дому за вигідними цінами',
    ctaLabel: 'До каталогу',
    ctaLink: '/catalog/kitchen',
    badge: 'До -30% на техніку для дому',
  },
];

export function HeroSlider() {
  const [activeIndex, setActiveIndex] = useState(0);

  useEffect(() => {
    const timer = setInterval(() => {
      setActiveIndex((prev) => (prev + 1) % SLIDES.length);
    }, 6000);
    return () => clearInterval(timer);
  }, []);

  const prevSlide = () =>
    setActiveIndex((prev) => (prev - 1 + SLIDES.length) % SLIDES.length);

  const nextSlide = () =>
    setActiveIndex((prev) => (prev + 1) % SLIDES.length);

  const slide = SLIDES[activeIndex];

  return (
    <section className={styles.slider}>
      <img
        src={slide.imageUrl}
        alt={slide.title.replace('\n', ' ')}
        className={styles.bgImage}
      />

      {slide.badge && <span className={styles.badge}>{slide.badge}</span>}

      <div className={styles.content}>
        <h1 className={styles.title}>{slide.title}</h1>
        <p className={styles.subtitle}>{slide.subtitle}</p>
        <Link to={slide.ctaLink} className={styles.ctaBtn}>
          <span>{slide.ctaLabel}</span>
          <ArrowRight size={16} />
        </Link>

        <div className={styles.controls}>
          <button
            type="button"
            className={styles.navBtn}
            onClick={prevSlide}
            aria-label="Попередній слайд"
          >
            <ArrowLeft size={16} />
          </button>

          <div className={styles.dots}>
            {SLIDES.map((s, idx) => (
              <button
                key={s.id}
                type="button"
                className={`${styles.dot} ${idx === activeIndex ? styles.dotActive : ''}`}
                onClick={() => setActiveIndex(idx)}
                aria-label={`Слайд ${idx + 1}`}
              />
            ))}
          </div>

          <button
            type="button"
            className={styles.navBtn}
            onClick={nextSlide}
            aria-label="Наступний слайд"
          >
            <ArrowRight size={16} />
          </button>
        </div>
      </div>
    </section>
  );
}