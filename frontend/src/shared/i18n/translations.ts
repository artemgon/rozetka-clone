export const translations = {
  ua: {
    common: {
      catalog: 'Каталог',
      searchPlaceholder: 'Я шукаю...',
      find: 'Знайти',
      login: 'Увійти',
      profile: 'Кабінет',
      wishlist: 'Обране',
      cart: 'Кошик',
      buy: 'Купити',
      addToCart: 'Додати в кошик',
      inStock: 'Є в наявності',
      outOfStock: 'Немає в наявності',
      currency: '₴',
      productCode: 'Код товару',
    },
    home: {
      topSales: 'Топ продажів',
      recommended: 'Рекомендовані товари',
      promotions: 'Акційні пропозиції',
    },
  },
  en: {
    common: {
      catalog: 'Catalog',
      searchPlaceholder: 'I am looking for...',
      find: 'Search',
      login: 'Sign in',
      profile: 'Profile',
      wishlist: 'Wishlist',
      cart: 'Cart',
      buy: 'Buy',
      addToCart: 'Add to cart',
      inStock: 'In stock',
      outOfStock: 'Out of stock',
      currency: '₴',
      productCode: 'Product code',
    },
    home: {
      topSales: 'Top Sales',
      recommended: 'Recommended Products',
      promotions: 'Promotional Offers',
    },
  },
} as const;

export type TranslationDictionary = typeof translations.ua;