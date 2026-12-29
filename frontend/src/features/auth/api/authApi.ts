const API_BASE = import.meta.env.VITE_API_URL || 'https://localhost:7020/api';

export interface ApiUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  middleName: string | null;
  fullName: string;
  phoneNumber: string | null;
  avatarUrl: string | null;
  isStaff: boolean;
  isActive: boolean;
  roles: string[];
  createdAt: string;
}

export interface ApiTokens {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  refreshTokenExpiresAt: string;
}

export interface ApiAuthResponse {
  user: ApiUser;
  tokens: ApiTokens;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterPayload {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  middleName?: string;
  phoneNumber?: string;
}

export interface ExternalLoginPayload {
  provider: 'Google' | 'Facebook';
  token: string;
}

async function handleResponse<T>(res: Response): Promise<T> {
  if (!res.ok) {
    let message = 'Сталася помилка авторизації';
    try {
      const data = await res.json();
      message = data.detail || data.title || data.message || message;
    } catch {
      // ignore parse error
    }
    throw new Error(message);
  }
  return res.json();
}

export async function loginRequest(payload: LoginPayload): Promise<ApiAuthResponse> {
  const res = await fetch(`${API_BASE}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<ApiAuthResponse>(res);
}

export async function registerRequest(payload: RegisterPayload): Promise<ApiAuthResponse> {
  const res = await fetch(`${API_BASE}/auth/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<ApiAuthResponse>(res);
}

export async function refreshTokensRequest(refreshToken: string): Promise<ApiTokens> {
  const res = await fetch(`${API_BASE}/auth/refresh`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken }),
  });
  return handleResponse<ApiTokens>(res);
}

export async function logoutRequest(accessToken: string, refreshToken: string): Promise<void> {
  await fetch(`${API_BASE}/auth/logout`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${accessToken}`,
    },
    body: JSON.stringify({ refreshToken }),
  });
}

export async function externalLoginRequest(
  payload: ExternalLoginPayload
): Promise<ApiAuthResponse> {
  const res = await fetch(`${API_BASE}/auth/external-login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<ApiAuthResponse>(res);
}