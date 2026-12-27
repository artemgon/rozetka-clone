export type RequestStatus = 'idle' | 'loading' | 'succeeded' | 'failed';

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}