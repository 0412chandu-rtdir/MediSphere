import api from './api'

// ── Types ─────────────────────────────────────────────────────────────────────

export interface AuthUser {
  id: string
  email: string
  firstName: string
  lastName: string
  fullName: string
  roles: string[]
  organizationId?: string
  organizationName?: string
}

export interface LoginPayload {
  email: string
  password: string
  organizationId?: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: AuthUser
  organizationContext?: {
    id: string
    name: string
    type: string
    slug: string
  }
}

// ── Storage keys ──────────────────────────────────────────────────────────────
const ACCESS_KEY  = 'ms_access_token'
const REFRESH_KEY = 'ms_refresh_token'
const USER_KEY    = 'ms_user'

export function storeTokens(res: AuthResponse) {
  localStorage.setItem(ACCESS_KEY,  res.accessToken)
  localStorage.setItem(REFRESH_KEY, res.refreshToken)
  localStorage.setItem(USER_KEY,    JSON.stringify(res.user))
}

export function clearTokens() {
  localStorage.removeItem(ACCESS_KEY)
  localStorage.removeItem(REFRESH_KEY)
  localStorage.removeItem(USER_KEY)
}

export function getStoredUser(): AuthUser | null {
  try {
    const raw = localStorage.getItem(USER_KEY)
    return raw ? (JSON.parse(raw) as AuthUser) : null
  } catch {
    return null
  }
}

export function getAccessToken(): string | null {
  return localStorage.getItem(ACCESS_KEY)
}

export function isAuthenticated(): boolean {
  return !!getAccessToken()
}

// ── API calls ──────────────────────────────────────────────────────────────────

export async function login(payload: LoginPayload): Promise<AuthResponse> {
  const { data } = await api.post<AuthResponse>('/auth/login', payload)
  storeTokens(data)
  return data
}

export async function logout(): Promise<void> {
  try { await api.post('/auth/logout') } catch { /* ignore */ }
  clearTokens()
}

export async function refreshTokens(): Promise<AuthResponse | null> {
  const refreshToken = localStorage.getItem(REFRESH_KEY)
  if (!refreshToken) return null
  try {
    const { data } = await api.post<AuthResponse>('/auth/refresh', { refreshToken })
    storeTokens(data)
    return data
  } catch {
    clearTokens()
    return null
  }
}

// ── Role helpers ───────────────────────────────────────────────────────────────
export function hasRole(user: AuthUser | null, role: string): boolean {
  return user?.roles.includes(role) ?? false
}

export function isSuperAdmin(user: AuthUser | null): boolean {
  return hasRole(user, 'SuperAdmin')
}

export function isPatient(user: AuthUser | null): boolean {
  return hasRole(user, 'Patient')
}
