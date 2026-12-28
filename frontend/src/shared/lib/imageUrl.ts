const API_ORIGIN = (
  import.meta.env.VITE_API_URL || 'https://localhost:7020/api'
).replace(/\/api\/?$/, '');

export function resolveImageUrl(path?: string | null): string {
  if (!path) return '/images/products/placeholder.png';
  if (path.startsWith('http://') || path.startsWith('https://')) return path;
  return `${API_ORIGIN}${path.startsWith('/') ? '' : '/'}${path}`;
}