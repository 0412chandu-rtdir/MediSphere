import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Pill, RefreshCw, Plus } from 'lucide-react'
import { prescriptionsApi, type PrescriptionSummary } from '@/lib/prescriptions.api'
import { Card, Badge, Button } from '@/components/ui'

type StatusVariant = 'gray' | 'blue' | 'green' | 'red' | 'yellow'

const STATUS_BADGE: Record<string, StatusVariant> = {
  Draft:     'gray',
  Active:    'green',
  Expired:   'yellow',
  Cancelled: 'red',
  Dispensed: 'blue',
}

function fmt(iso: string) {
  return new Date(iso).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })
}

export function PrescriptionsPage() {
  const queryClient = useQueryClient()
  const [statusFilter, setStatusFilter] = useState('')
  const [page, setPage] = useState(1)

  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ['prescriptions', statusFilter, page],
    queryFn: () => prescriptionsApi.list({ status: statusFilter || undefined, page, pageSize: 20 }),
    staleTime: 30_000,
  })

  const cancelMutation = useMutation({
    mutationFn: (id: string) => prescriptionsApi.cancel(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['prescriptions'] }),
  })

  const prescriptions = data?.items ?? []
  const totalPages = data?.totalPages ?? 1

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Prescriptions</h1>
          <p className="text-sm text-slate-500 mt-0.5">
            {isLoading ? 'Loading…' : `${data?.totalCount ?? 0} prescriptions`}
          </p>
        </div>
        <div className="flex gap-2">
          <Button variant="ghost" size="md" leftIcon={<RefreshCw size={15} />} onClick={() => refetch()} />
          <Button leftIcon={<Plus size={15} />}>New prescription</Button>
        </div>
      </div>

      {/* Status filter */}
      <div className="flex gap-2 flex-wrap">
        {['', 'Active', 'Draft', 'Expired', 'Cancelled'].map(s => (
          <button key={s}
            onClick={() => { setStatusFilter(s); setPage(1) }}
            className={`px-3 py-1 rounded-full text-xs font-medium transition-colors ${
              statusFilter === s
                ? 'bg-blue-600 text-white'
                : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
            }`}>
            {s || 'All'}
          </button>
        ))}
      </div>

      <Card padding="none">
        {isError && (
          <div className="p-6 text-center text-sm text-red-500">
            Failed to load prescriptions.{' '}
            <button onClick={() => refetch()} className="underline">Retry</button>
          </div>
        )}

        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-slate-100">
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Patient</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Items</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden lg:table-cell">Issued</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden lg:table-cell">Expires</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-50">
            {isLoading && Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>
                {[1,2,3,4,5,6].map(c => (
                  <td key={c} className="px-4 py-3">
                    <div className="h-4 bg-slate-100 rounded animate-pulse" />
                  </td>
                ))}
              </tr>
            ))}

            {!isLoading && prescriptions.length === 0 && (
              <tr>
                <td colSpan={6} className="px-4 py-10 text-center text-slate-400 text-sm">
                  <Pill size={32} className="mx-auto mb-2 text-slate-300" />
                  No prescriptions found.
                </td>
              </tr>
            )}

            {prescriptions.map((rx: PrescriptionSummary) => (
              <tr key={rx.id} className="hover:bg-slate-50 transition-colors">
                <td className="px-4 py-3">
                  <div className="flex items-center gap-2">
                    <Pill size={14} className="text-purple-500 shrink-0" />
                    <span className="font-medium text-slate-900 font-mono text-xs">{rx.patientId.slice(0, 8)}…</span>
                  </div>
                </td>
                <td className="px-4 py-3 text-slate-500 hidden md:table-cell">
                  {rx.itemCount} medication{rx.itemCount !== 1 ? 's' : ''}
                </td>
                <td className="px-4 py-3 text-slate-500 hidden lg:table-cell text-xs">{fmt(rx.issuedAt)}</td>
                <td className="px-4 py-3 text-slate-500 hidden lg:table-cell text-xs">
                  {rx.expiresAt ? fmt(rx.expiresAt) : '—'}
                </td>
                <td className="px-4 py-3">
                  <Badge variant={STATUS_BADGE[rx.status] ?? 'gray'}>{rx.status}</Badge>
                </td>
                <td className="px-4 py-3 flex items-center gap-1">
                  <Button variant="ghost" size="sm">View</Button>
                  {rx.status === 'Active' && (
                    <Button variant="ghost" size="sm"
                      loading={cancelMutation.isPending}
                      onClick={() => cancelMutation.mutate(rx.id)}
                      className="text-red-500 hover:text-red-600">
                      Cancel
                    </Button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {totalPages > 1 && (
          <div className="flex items-center justify-between px-4 py-3 border-t border-slate-100">
            <span className="text-xs text-slate-500">Page {page} of {totalPages}</span>
            <div className="flex gap-2">
              <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => setPage(p => p - 1)}>Previous</Button>
              <Button variant="outline" size="sm" disabled={page >= totalPages} onClick={() => setPage(p => p + 1)}>Next</Button>
            </div>
          </div>
        )}
      </Card>
    </div>
  )
}
