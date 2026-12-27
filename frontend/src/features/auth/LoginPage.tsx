import { useState } from 'react'
import { useNavigate, Link, useLocation } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Eye, EyeOff, Mail, Lock, AlertCircle } from 'lucide-react'
import { Button, Input } from '@/components/ui'
import { useAuth } from '@/lib/AuthContext'
import { isPatient } from '@/lib/auth'

const loginSchema = z.object({
  email:    z.string().email('Enter a valid email'),
  password: z.string().min(1, 'Password is required'),
})

type LoginForm = z.infer<typeof loginSchema>

export function LoginPage() {
  const [showPassword, setShowPassword] = useState(false)
  const [apiError, setApiError]         = useState<string | null>(null)
  const { login, user } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  // Redirect destination after login
  const from = (location.state as { from?: { pathname: string } })?.from?.pathname ?? '/dashboard'

  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
  })

  const onSubmit = async (data: LoginForm) => {
    setApiError(null)
    try {
      await login({ email: data.email, password: data.password })
      // After login, the AuthContext user is set.
      // If patient → go to portal; otherwise go to dashboard (or back to original page)
      const destination = isPatient(user) ? '/portal' : from
      navigate(destination, { replace: true })
    } catch (err: unknown) {
      const msg = extractError(err)
      setApiError(msg)
    }
  }

  return (
    <div>
      {/* Header */}
      <div className="mb-6">
        <h2 className="text-xl font-semibold text-slate-900">Welcome back</h2>
        <p className="text-sm text-slate-500 mt-1">Sign in to your MediSphere account</p>
      </div>

      {/* API error banner */}
      {apiError && (
        <div className="mb-4 flex items-start gap-2 rounded-lg border border-red-200 bg-red-50 p-3">
          <AlertCircle size={16} className="text-red-500 mt-0.5 shrink-0" />
          <p className="text-sm text-red-700">{apiError}</p>
        </div>
      )}

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <Input
          label="Email address"
          type="email"
          autoComplete="email"
          leftIcon={<Mail size={16} />}
          error={errors.email?.message}
          required
          {...register('email')}
        />
        <Input
          label="Password"
          type={showPassword ? 'text' : 'password'}
          autoComplete="current-password"
          leftIcon={<Lock size={16} />}
          rightIcon={
            <button
              type="button"
              onClick={() => setShowPassword(s => !s)}
              className="text-slate-400 hover:text-slate-600"
              tabIndex={-1}
            >
              {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
            </button>
          }
          error={errors.password?.message}
          required
          {...register('password')}
        />

        <div className="flex items-center justify-between text-sm">
          <label className="flex items-center gap-2 cursor-pointer">
            <input type="checkbox" className="rounded border-slate-300 text-blue-500" />
            <span className="text-slate-600">Remember me</span>
          </label>
          <Link to="/forgot-password" className="text-blue-600 hover:text-blue-700 font-medium">
            Forgot password?
          </Link>
        </div>

        <Button type="submit" className="w-full" loading={isSubmitting}>
          Sign in
        </Button>
      </form>

      <p className="text-center text-sm text-slate-500 mt-6">
        New organization?{' '}
        <Link to="/onboarding" className="text-blue-600 hover:text-blue-700 font-medium">
          Register here
        </Link>
      </p>

      {/* Dev hint: see docs/demo-credentials.md for login details */}
      {import.meta.env.DEV && (
        <div className="mt-6 rounded-lg border border-slate-200 bg-slate-50 p-3 text-center">
          <p className="text-xs text-slate-500">
            Demo accounts available — see{' '}
            <code className="font-mono">docs/demo-credentials.md</code>
          </p>
        </div>
      )}
    </div>
  )
}

// ── Error extraction helper ───────────────────────────────────────────────────
function extractError(err: unknown): string {
  if (err && typeof err === 'object' && 'response' in err) {
    const response = (err as { response?: { data?: { errors?: string[]; message?: string } } }).response
    const data = response?.data
    if (data?.errors?.length) return data.errors[0]
    if (data?.message) return data.message
    if ('status' in (err as object)) {
      const status = (err as { response: { status: number } }).response.status
      if (status === 401) return 'Invalid email or password.'
      if (status === 403) return 'You are not authorized for this organization.'
    }
  }
  return 'Something went wrong. Please try again.'
}
