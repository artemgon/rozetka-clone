import { useAppSelector } from '@/app/hooks';
import { translations } from './translations';

export function useTranslation() {
  const language = useAppSelector((state) => state.settings.language);
  const t = translations[language];

  return { t, language };
}