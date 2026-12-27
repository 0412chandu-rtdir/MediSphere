import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '@/lib/AuthContext'

/** Redirects to /login when not authenticated. */
export function ProtectedRoute() {
  const { isLoggedIn, isLoading } = useAuth()
  const location = useLocation()

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600" />
      </div>
    )
  }

  if (!isLoggedIn) {
    return <Navigate to="/login" state={{ from: location }} replace />
  }

  return <Outlet />
}

/** Redirects to /dashboard when already logged in. */
export function PublicRoute() {
  const { isLoggedIn, isLoading } = useAuth()

  if (isLoading) return null

  if (isLoggedIn) {
    return <Navigate to="/dashboard" replace />
  }

  return <Outlet />
}
