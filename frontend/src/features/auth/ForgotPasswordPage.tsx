import React from 'react'
import { Link } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Mail, ArrowLeft } from 'lucide-react'
import { Button, Input } from '@/components/ui'

const schema = z.object({ email: z.string().email('Enter a valid email') })
type Form = z.infer<typeof schema>

export function ForgotPasswordPage() {
  const [sent, setSent] = React.useState(false)
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<Form>({
    resolver: zodResolver(schema),
  })

  const onSubmit = async (_data: Form) => {
    await new Promise(r => setTimeout(r, 600))
    setSent(true)
  }

  if (sent) {
    return (
      <div className="text-center">
        <div className="w-12 h-12 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-4">
          <Mail size={22} className="text-green-600" />
        </div>
        <h2 className="text-lg font-semibold text-slate-900 mb-2">Check your inbox</h2>
        <p className="text-sm text-slate-500 mb-6">
          We've sent a password reset link. It expires in 1 hour.
        </p>
        <Link to="/login" className="text-blue-600 hover:text-blue-700 text-sm font-medium">
          Back to sign in
        </Link>
      </div>
    )
  }

  return (
    <div>
      <div className="mb-6">
        <h2 className="text-xl font-semibold text-slate-900">Reset password</h2>
        <p className="text-sm text-slate-500 mt-1">We'll send a reset link to your email.</p>
      </div>
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <Input label="Email address" type="email" leftIcon={<Mail size={16} />}
          error={errors.email?.message} required {...register('email')} />
        <Button type="submit" className="w-full" loading={isSubmitting}>
          Send reset link
        </Button>
      </form>
      <Link to="/login" className="flex items-center gap-1.5 text-sm text-slate-500 hover:text-slate-700 mt-5 justify-center">
        <ArrowLeft size={14} /> Back to sign in
      </Link>
    </div>
  )
}
