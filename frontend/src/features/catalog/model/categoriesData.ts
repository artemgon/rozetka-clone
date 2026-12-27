import {
  Zap,
  Laptop,
  Smartphone,
  Gamepad2,
  WashingMachine,
  Home,
  Dumbbell,
  Shirt,
  BatteryCharging,
  Power,
  Wifi,
  Cable,
  Lightbulb,
  Monitor,
  Cpu,
  Mouse,
  Tablet,
  Tv,
  Camera,
  Watch,
  Speaker,
  Keyboard,
  Wind,
  Sparkles,
  Utensils,
  Sofa,
  Shield,
  Briefcase,
  ShoppingBag,
  Clock,
  Bike,
  Trophy,
  Fish,
  Music,
  Tent,
  Baby,
  Footprints,
  type LucideIcon,
} from 'lucide-react';

export interface SubCategory {
  id: string;
  slug: string;
  name: string;
  icon: LucideIcon;
  hasChildren?: boolean;
}

export interface CategoryNode {
  id: string;
  slug: string;
  name: string;
  description?: string;
  icon: LucideIcon;
  subcategories: SubCategory[];
}

export const CATEGORIES_DATA: CategoryNode[] = [
  {
    id: 'energy',
    slug: 'energy',
    name: 'Енергонезалежність',
    description: 'Рішення для автономної роботи та дому',
    icon: Zap,
    subcategories: [
      { id: 'charging-stations', slug: 'charging-stations', name: 'Зарядні станції', icon: BatteryCharging },
      { id: 'ups', slug: 'ups', name: 'Джерела безперебійного живлення', icon: Power },
      { id: 'powerbanks', slug: 'powerbanks', name: 'Повербанки', icon: BatteryCharging },
      { id: 'routers', slug: 'routers', name: 'Маршрутизатори', icon: Wifi },
      { id: 'cables', slug: 'cables', name: 'Кабелі та адаптери', icon: Cable },
      { id: 'generators', slug: 'generators', name: 'Генератори', icon: Zap },
      { id: 'batteries', slug: 'batteries', name: 'Акумулятори та батарейки', icon: BatteryCharging },
      { id: 'energy-lighting', slug: 'energy-lighting', name: 'Освітлення', icon: Lightbulb },
    ],
  },
  {
    id: 'computers',
    slug: 'computers',
    name: "Ноутбуки та комп'ютери",
    description: 'Техніка для роботи, навчання та творчості',
    icon: Laptop,
    subcategories: [
      { id: 'laptops', slug: 'laptops', name: 'Ноутбуки', icon: Laptop },
      { id: 'tablets', slug: 'tablets', name: 'Планшети', icon: Tablet },
      { id: 'pcs', slug: 'pcs', name: "Комп'ютери", icon: Monitor },
      { id: 'monitors', slug: 'monitors', name: 'Монітори', icon: Monitor },
      { id: 'components', slug: 'components', name: 'Комплектуючі', icon: Cpu },
      { id: 'pc-accessories', slug: 'pc-accessories', name: 'Аксесуари для ноутбуків і ПК', icon: Mouse },
    ],
  },
  {
    id: 'smartphones',
    slug: 'smartphones',
    name: 'Смартфони та електроніка',
    description: 'Технології для твого щодня',
    icon: Smartphone,
    subcategories: [
      { id: 'phones', slug: 'phones', name: 'Телефони', icon: Smartphone },
      { id: 'phone-accessories', slug: 'phone-accessories', name: 'Аксесуари для телефонів', icon: Mouse },
      { id: 'tvs', slug: 'tvs', name: 'Телевізори', icon: Tv },
      { id: 'photo-video', slug: 'photo-video', name: 'Фото та відео', icon: Camera },
      { id: 'wearables', slug: 'wearables', name: 'Портативна електроніка', icon: Watch },
      { id: 'audio', slug: 'audio', name: 'Аудіотехніка', icon: Speaker },
    ],
  },
  {
    id: 'gaming',
    slug: 'gaming',
    name: 'Товари для геймерів',
    description: 'Максимум продуктивності та емоцій у грі',
    icon: Gamepad2,
    subcategories: [
      { id: 'playstation', slug: 'playstation', name: 'PlayStation', icon: Gamepad2 },
      { id: 'gaming-laptops', slug: 'gaming-laptops', name: 'Ігрові ноутбуки', icon: Laptop },
      { id: 'gaming-pcs', slug: 'gaming-pcs', name: "Ігрові комп'ютери", icon: Monitor },
      { id: 'gaming-monitors', slug: 'gaming-monitors', name: 'Ігрові монітори', icon: Monitor },
      { id: 'gaming-components', slug: 'gaming-components', name: 'Комплектуючі для геймерів', icon: Cpu },
      { id: 'gaming-peripherals', slug: 'gaming-peripherals', name: 'Ігрова периферія', icon: Keyboard },
    ],
  },
  {
    id: 'appliances',
    slug: 'appliances',
    name: 'Побутова техніка',
    description: 'Комфорт і зручність у кожній кімнаті',
    icon: WashingMachine,
    subcategories: [
      { id: 'large-appliances', slug: 'large-appliances', name: 'Велика побутова техніка', icon: WashingMachine },
      { id: 'cleaning', slug: 'cleaning', name: 'Догляд та прибирання', icon: Sparkles },
      { id: 'climate', slug: 'climate', name: 'Кліматична техніка', icon: Wind },
      { id: 'beauty-health', slug: 'beauty-health', name: "Краса і здоров'я", icon: Sparkles },
      { id: 'kitchen', slug: 'kitchen', name: 'Кухня', icon: Utensils },
    ],
  },
  {
    id: 'home',
    slug: 'home',
    name: 'Товари для дому',
    description: 'Усе для затишку та порядку',
    icon: Home,
    subcategories: [
      { id: 'furniture', slug: 'furniture', name: 'Меблі', icon: Sofa },
      { id: 'textile', slug: 'textile', name: 'Домашній текстиль', icon: Home },
      { id: 'security', slug: 'security', name: 'Система охорони і безпеки', icon: Shield },
      { id: 'dishes', slug: 'dishes', name: 'Посуд', icon: Utensils },
      { id: 'home-office', slug: 'home-office', name: 'Інвентар для дому та офісу', icon: Briefcase },
      { id: 'household', slug: 'household', name: 'Господарські товари', icon: ShoppingBag },
      { id: 'chemistry', slug: 'chemistry', name: 'Побутова хімія', icon: Sparkles },
      { id: 'lighting', slug: 'lighting', name: 'Освітлення', icon: Lightbulb },
      { id: 'clocks', slug: 'clocks', name: 'Годинники', icon: Clock },
    ],
  },
  {
    id: 'sport',
    slug: 'sport',
    name: 'Спорт і захоплення',
    description: 'Активний відпочинок та хобі',
    icon: Dumbbell,
    subcategories: [
      { id: 'gym-equipment', slug: 'gym-equipment', name: 'Тренажери та спортивне обладнання', icon: Dumbbell },
      { id: 'fitness', slug: 'fitness', name: 'Фітнес та аеробіка', icon: Dumbbell },
      { id: 'sport-accessories', slug: 'sport-accessories', name: 'Спортивні аксесуари', icon: Trophy },
      { id: 'supplements', slug: 'supplements', name: 'БАДи', icon: Sparkles },
      { id: 'bikes', slug: 'bikes', name: 'Велосипеди та аксесуари', icon: Bike },
      { id: 'e-transport', slug: 'e-transport', name: 'Електротранспорт', icon: Zap },
      { id: 'team-sports', slug: 'team-sports', name: 'Ігрові види спорту', icon: Trophy },
      { id: 'boxing', slug: 'boxing', name: 'Бокс і єдиноборства', icon: Trophy },
      { id: 'swimming', slug: 'swimming', name: 'Басейн і аквафітнес', icon: Dumbbell },
      { id: 'tourism', slug: 'tourism', name: 'Туризм і кемпінг', icon: Tent },
      { id: 'fishing', slug: 'fishing', name: 'Риболовля', icon: Fish },
      { id: 'music', slug: 'music', name: 'Музичні інструменти', icon: Music },
    ],
  },
  {
    id: 'clothing',
    slug: 'clothing',
    name: 'Одяг та прикраси',
    description: 'Стильні образи на кожен день',
    icon: Shirt,
    subcategories: [
      { id: 'women-clothing', slug: 'women-clothing', name: 'Одяг для жінок', icon: Shirt },
      { id: 'men-clothing', slug: 'men-clothing', name: 'Одяг для чоловіків', icon: Shirt },
      { id: 'kids-clothing', slug: 'kids-clothing', name: 'Дитячий одяг', icon: Baby },
      { id: 'women-shoes', slug: 'women-shoes', name: 'Жіноче взуття', icon: Footprints },
      { id: 'men-shoes', slug: 'men-shoes', name: 'Чоловіче взуття', icon: Footprints },
      { id: 'kids-shoes', slug: 'kids-shoes', name: 'Дитяче взуття', icon: Footprints },
      { id: 'women-accessories', slug: 'women-accessories', name: 'Аксесуари для жінок', icon: ShoppingBag },
      { id: 'men-accessories', slug: 'men-accessories', name: 'Аксесуари для чоловіків', icon: Watch },
      { id: 'kids-accessories', slug: 'kids-accessories', name: 'Аксесуари для дітей', icon: Baby },
    ],
  },
];