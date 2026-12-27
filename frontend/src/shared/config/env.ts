export const env = {
  apiUrl: import.meta.env.VITE_API_URL || 'https://localhost:7020/api',
} as const;