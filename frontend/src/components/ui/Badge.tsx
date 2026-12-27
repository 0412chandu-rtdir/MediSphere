import React from 'react'
import { clsx } from 'clsx'

type BadgeVariant = 'blue' | 'navy' | 'green' | 'yellow' | 'red' | 'purple' | 'gray'

interface BadgeProps {
  variant?: BadgeVariant
  children: React.ReactNode
  className?: string
}

const variantClasses: Record<BadgeVariant, string> = {
  blue:   'bg-blue-50 text-blue-700 ring-blue-200',
  navy:   'bg-indigo-50 text-indigo-700 ring-indigo-200',
  green:  'bg-green-50 text-green-700 ring-green-200',
  yellow: 'bg-yellow-50 text-yellow-700 ring-yellow-200',
  red:    'bg-red-50 text-red-700 ring-red-200',
  purple: 'bg-purple-50 text-purple-700 ring-purple-200',
  gray:   'bg-slate-100 text-slate-600 ring-slate-200',
}

export function Badge({ variant = 'blue', children, className }: BadgeProps) {
  return (
    <span className={clsx(
      'inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium ring-1 ring-inset',
      variantClasses[variant],
      className,
    )}>
      {children}
    </span>
  )
}
