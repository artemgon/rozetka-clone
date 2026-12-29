import { createContext, useContext } from 'react';
import type {
  ApiTokens,
  ApiUser,
  ExternalLoginPayload,
  LoginPayload,
  RegisterPayload,
} from '@/features/auth/api/authApi';

export interface AuthContextValue {
  user: ApiUser | null;
  tokens: ApiTokens | null;
  isAuthenticated: boolean;
  login: (payload: LoginPayload) => Promise<void>;
  register: (payload: RegisterPayload) => Promise<void>;
  externalLogin: (payload: ExternalLoginPayload) => Promise<void>;
  logout: () => Promise<void>;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth must be used inside AuthProvider');
  }
  return ctx;
}