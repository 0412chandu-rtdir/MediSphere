/**
 * MediSphere Design Tokens
 * Single source of truth for colors, spacing, typography, shadows.
 * Use Tailwind classes derived from these in components.
 */

export const colors = {
  // Primary palette
  navy:    '#1e3a5f',
  blue:    '#2563eb',
  purple:  '#a855f7',

  // Surface
  white:   '#ffffff',
  surface: '#f8fafc',
  border:  '#e2e8f0',

  // Text
  textPrimary:   '#0f172a',
  textSecondary: '#475569',
  textMuted:     '#94a3b8',

  // Status
  success: '#22c55e',
  warning: '#f59e0b',
  danger:  '#ef4444',
  info:    '#3b82f6',
} as const

export const appointmentStatusColors: Record<string, string> = {
  Scheduled:   'bg-blue-50 text-blue-700',
  Confirmed:   'bg-indigo-50 text-indigo-700',
  Arrived:     'bg-yellow-50 text-yellow-700',
  InProgress:  'bg-purple-50 text-purple-700',
  Completed:   'bg-success-50 text-success-700',
  Cancelled:   'bg-danger-50 text-danger-700',
  NoShow:      'bg-gray-100 text-gray-600',
}

export const encounterStatusColors: Record<string, string> = {
  Draft:   'bg-yellow-50 text-yellow-700',
  Signed:  'bg-success-50 text-success-700',
  Amended: 'bg-blue-50 text-blue-700',
}
