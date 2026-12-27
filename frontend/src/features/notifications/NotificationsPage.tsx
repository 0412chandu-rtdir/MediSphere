import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { FlaskConical, Calendar, AlertCircle, CheckCircle, BellRing, FileText } from 'lucide-react'
import { Card, Button, Badge } from '@/components/ui'
import { notificationsApi, type NotificationDto } from '@/lib/notifications.api'

function iconFor(type: string) {
  if (type.startsWith('Lab')) return <FlaskConical size={18} className="text-blue-500" />
  if (type.startsWith('Prescription')) return <FileText size={18} className="text-purple-500" />
  if (type.startsWith('Appointment')) return <Calendar size={18} className="text-blue-500" />
  if (type.startsWith('Invoice') || type.startsWith('Payment')) return <CheckCircle size={18} className="text-green-500" />
  if (type.startsWith('System')) return <AlertCircle size={18} className="text-yellow-500" />
  return <BellRing size={18} className="text-slate-500" />
}

function timeAgo(iso: string): string {
  const seconds = Math.max(0, Math.floor((Date.now() - new Date(iso).getTime()) / 1000))
  if (seconds < 60) return 'just now'
  const minutes = Math.floor(seconds / 60)
  if (minutes < 60) return `${minutes} min ago`
  const hours = Math.floor(minutes / 60)
  if (hours < 24) return `${hours} hr ago`
  const days = Math.floor(hours / 24)
  return days === 1 ? 'Yesterday' : `${days} days ago`
}

function prettifyType(type: string): string {
  return type.replace(/([a-z])([A-Z])/g, '$1 $2')
}

export function NotificationsPage() {
  const queryClient = useQueryClient()
  const [unreadOnly, setUnreadOnly] = useState(false)
  const [page, setPage] = useState(1)

  const list = useQuery({
    queryKey: ['notifications', { unreadOnly, page }],
    queryFn: () => notificationsApi.list({ unreadOnly, page, pageSize: 20 }),
  })

  const summary = useQuery({
    queryKey: ['notifications-summary'],
    queryFn: () => notificationsApi.getSummary(),
  })

  const invalidate = () => {
    queryClient.invalidateQueries({ queryKey: ['notifications'] })
    queryClient.invalidateQueries({ queryKey: ['notifications-summary'] })
  }

  const markRead = useMutation({
    mutationFn: (id: string) => notificationsApi.markRead(id),
    onSuccess: invalidate,
  })

  const markAllRead = useMutation({
    mutationFn: () => notificationsApi.markAllRead(),
    onSuccess: invalidate,
  })

  const items: NotificationDto[] = list.data?.items ?? []
  const unread = summary.data?.totalUnread ?? 0

  return (
    <div className="max-w-2xl mx-auto space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Notifications</h1>
          <p className="text-sm text-slate-500 mt-0.5">{unread} unread</p>
        </div>
        <Button
          variant="outline"
          size="sm"
          onClick={() => markAllRead.mutate()}
          disabled={markAllRead.isPending || unread === 0}
        >
          {markAllRead.isPending ? 'Marking…' : 'Mark all read'}
        </Button>
      </div>

      <div className="flex gap-2">
        <Button
          variant={unreadOnly ? 'primary' : 'outline'}
          size="sm"
          onClick={() => { setUnreadOnly(false); setPage(1) }}
        >
          All
        </Button>
        <Button
          variant={unreadOnly ? 'outline' : 'primary'}
          size="sm"
          onClick={() => { setUnreadOnly(true); setPage(1) }}
        >
          Unread
        </Button>
      </div>

      {list.isLoading && (
        <Card padding="lg">
          <div className="space-y-4 animate-pulse">
            {[0, 1, 2].map((i) => (
              <div key={i} className="flex gap-4">
                <div className="w-9 h-9 rounded-full bg-slate-200" />
                <div className="flex-1 space-y-2">
                  <div className="h-3.5 bg-slate-200 rounded w-2/3" />
                  <div className="h-3 bg-slate-100 rounded w-5/6" />
                </div>
              </div>
            ))}
          </div>
        </Card>
      )}

      {list.isError && (
        <Card padding="lg">
          <p className="text-sm text-red-600">Could not load notifications. Please try again.</p>
        </Card>
      )}

      {!list.isLoading && !list.isError && items.length === 0 && (
        <Card padding="lg">
          <div className="text-center py-6">
            <BellRing size={28} className="mx-auto text-slate-300" />
            <p className="text-sm font-medium text-slate-900 mt-3">You're all caught up</p>
            <p className="text-sm text-slate-500 mt-1">
              {unreadOnly ? 'No unread notifications.' : 'No notifications yet.'}
            </p>
          </div>
        </Card>
      )}

      {items.length > 0 && (
        <Card padding="none">
          {items.map((n, i) => (
            <div
              key={n.id}
              className={`flex items-start gap-4 px-5 py-4 ${
                i < items.length - 1 ? 'border-b border-slate-100' : ''
              } ${!n.isRead ? 'bg-blue-50/40' : 'bg-white'} hover:bg-slate-50 transition-colors`}
            >
              <div className={`w-9 h-9 rounded-full flex items-center justify-center shrink-0 ${
                !n.isRead ? 'bg-white shadow-sm' : 'bg-slate-100'
              }`}>
                {iconFor(n.type)}
              </div>
              <div className="flex-1 min-w-0">
                <div className="flex items-center gap-2">
                  <p className="text-sm font-medium text-slate-900">{n.title}</p>
                  {!n.isRead && <Badge variant="blue">New</Badge>}
                </div>
                <p className="text-sm text-slate-500 mt-0.5">{n.body}</p>
                <p className="text-xs text-slate-400 mt-1">
                  {prettifyType(n.type)} · {timeAgo(n.createdAt)}
                </p>
              </div>
              {!n.isRead && (
                <button
                  onClick={() => markRead.mutate(n.id)}
                  disabled={markRead.isPending}
                  className="text-xs text-blue-600 hover:text-blue-800 font-medium shrink-0 mt-1 disabled:opacity-50"
                >
                  Mark read
                </button>
              )}
            </div>
          ))}
        </Card>
      )}

      {(list.data?.totalPages ?? 0) > 1 && (
        <div className="flex items-center justify-between">
          <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
            Previous
          </Button>
          <span className="text-xs text-slate-500">
            Page {list.data?.page} of {list.data?.totalPages}
          </span>
          <Button
            variant="outline"
            size="sm"
            disabled={(list.data?.page ?? 1) >= (list.data?.totalPages ?? 1)}
            onClick={() => setPage((p) => p + 1)}
          >
            Next
          </Button>
        </div>
      )}
    </div>
  )
}
