export const API_ENDPOINTS = {
  auth: {
    login: '/auth/login',
    register: '/auth/register',
    refresh: '/auth/refresh',
    logout: '/auth/logout',
    externalLogin: '/auth/external-login',
  },
  users: {
    me: '/users/me',
    updateProfile: '/users/me',
    updateAvatar: '/users/me/avatar',
    changePassword: '/users/me/password',
    list: '/users',
    staff: '/users/staff',
    customers: '/users/customers',
  },
  catalog: {
    products: '/products',
    categories: '/categories',
    brands: '/brands',
  },
} as const;