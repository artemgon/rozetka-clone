import { useState, type ReactNode } from 'react';
import {
  externalLoginRequest,
  loginRequest,
  logoutRequest,
  registerRequest,
  type ApiAuthResponse,
  type ApiTokens,
  type ApiUser,
  type ExternalLoginPayload,
  type LoginPayload,
  type RegisterPayload,
} from '@/features/auth/api/authApi';
import { AuthContext } from './useAuth';

const STORAGE_KEY = 'lumo_auth_session';

interface AuthSession {
  user: ApiUser;
  tokens: ApiTokens;
}

function loadSession(): AuthSession | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    return JSON.parse(raw) as AuthSession;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthSession | null>(() => loadSession());

  const saveSession = (data: ApiAuthResponse) => {
    const next: AuthSession = { user: data.user, tokens: data.tokens };
    setSession(next);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
  };

  const login = async (payload: LoginPayload) => {
    const data = await loginRequest(payload);
    saveSession(data);
  };

  const register = async (payload: RegisterPayload) => {
    const data = await registerRequest(payload);
    saveSession(data);
  };

  const externalLogin = async (payload: ExternalLoginPayload) => {
    const data = await externalLoginRequest(payload);
    saveSession(data);
  };

  const logout = async () => {
    if (session?.tokens) {
      try {
        await logoutRequest(
          session.tokens.accessToken,
          session.tokens.refreshToken
        );
      } catch {
        // ignore network error on logout
      }
    }
    setSession(null);
    localStorage.removeItem(STORAGE_KEY);
  };

  return (
    <AuthContext.Provider
      value={{
        user: session?.user ?? null,
        tokens: session?.tokens ?? null,
        isAuthenticated: Boolean(session?.tokens?.accessToken),
        login,
        register,
        externalLogin,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}