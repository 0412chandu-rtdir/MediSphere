import axios, { AxiosError, type InternalAxiosRequestConfig } from 'axios'

export const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5295'

export const api = axios.create({
  baseURL: `${BASE_URL}/api/v1`,
  headers: { 'Content-Type': 'application/json' },
  timeout: 15_000,
})

// ── Attach token on every request ────────────────────────────────────────────
api.interceptors.request.use((config: InternalAxiosRequestConfig) => {
  const token = localStorage.getItem('ms_access_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// ── 401 → clear tokens, redirect to login ────────────────────────────────────
api.interceptors.response.use(
  res => res,
  (error: AxiosError) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('ms_access_token')
      localStorage.removeItem('ms_refresh_token')
      localStorage.removeItem('ms_user')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default api
