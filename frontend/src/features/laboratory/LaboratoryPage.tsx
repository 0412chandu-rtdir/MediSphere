import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { FlaskConical, Plus, RefreshCw } from 'lucide-react'
import { labApi, type LabOrderSummary } from '@/lib/lab.api'
import { Card, Badge, Button } from '@/components/ui'

type StatusVariant = 'yellow' | 'blue' | 'green' | 'purple' | 'gray' | 'red'

const STATUS_BADGE: Record<string, StatusVariant> = {
  Ordered:        'yellow',
  SampleCollected:'blue',
  InProgress:     'purple',
  PartialResults: 'blue',
  Completed:      'green',
  Cancelled:      'red',
}

function fmt(iso: string) {
  return new Date(iso).toLocaleString('en-US', { month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit' })
}

export function LaboratoryPage() {
  const queryClient = useQueryClient()
  const [statusFilter, setStatusFilter] = useState('')

  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ['lab-orders', statusFilter],
    queryFn: () => labApi.listOrders({ status: statusFilter || undefined, pageSize: 50 }),
    staleTime: 20_000,
  })

  const collectMutation = useMutation({
    mutationFn: (id: string) => labApi.collectSample(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['lab-orders'] }),
  })

  const orders = data?.items ?? []

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Laboratory</h1>
          <p className="text-sm text-slate-500 mt-0.5">
            {isLoading ? 'Loading…' : `${data?.totalCount ?? 0} orders`}
          </p>
        </div>
        <div className="flex gap-2">
          <Button variant="ghost" size="md" leftIcon={<RefreshCw size={15} />} onClick={() => refetch()} />
          <Button leftIcon={<Plus size={15} />}>New order</Button>
        </div>
      </div>

      {/* Status filter chips */}
      <div className="flex gap-2 flex-wrap">
        {['', 'Ordered', 'SampleCollected', 'InProgress', 'Completed'].map(s => (
          <button key={s}
            onClick={() => setStatusFilter(s)}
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
            Failed to load lab orders.{' '}
            <button onClick={() => refetch()} className="underline">Retry</button>
          </div>
        )}

        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-slate-100">
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Order #</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Patient</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Tests</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden lg:table-cell">Ordered</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Priority</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-50">
            {isLoading && Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>
                {[1,2,3,4,5,6,7].map(c => (
                  <td key={c} className="px-4 py-3">
                    <div className="h-4 bg-slate-100 rounded animate-pulse" />
                  </td>
                ))}
              </tr>
            ))}

            {!isLoading && orders.length === 0 && (
              <tr>
                <td colSpan={7} className="px-4 py-10 text-center text-slate-400 text-sm">
                  <FlaskConical size={32} className="mx-auto mb-2 text-slate-300" />
                  No lab orders found.
                </td>
              </tr>
            )}

            {orders.map((o: LabOrderSummary) => (
              <tr key={o.id} className="hover:bg-slate-50 transition-colors">
                <td className="px-4 py-3 font-mono text-xs text-slate-600">{o.orderNumber}</td>
                <td className="px-4 py-3 font-medium text-slate-900">{o.patientName}</td>
                <td className="px-4 py-3 text-slate-500 hidden md:table-cell">
                  {o.itemCount} test{o.itemCount !== 1 ? 's' : ''}
                </td>
                <td className="px-4 py-3 text-slate-500 hidden lg:table-cell text-xs">{fmt(o.orderedAt)}</td>
                <td className="px-4 py-3">
                  <Badge variant={o.priority === 'Stat' ? 'red' : o.priority === 'Urgent' ? 'yellow' : 'gray'}>
                    {o.priority}
                  </Badge>
                </td>
                <td className="px-4 py-3">
                  <Badge variant={STATUS_BADGE[o.status] ?? 'gray'}>{o.status}</Badge>
                </td>
                <td className="px-4 py-3">
                  {o.status === 'Ordered' && (
                    <Button variant="outline" size="sm"
                      loading={collectMutation.isPending}
                      onClick={() => collectMutation.mutate(o.id)}>
                      Collect
                    </Button>
                  )}
                  {o.status !== 'Ordered' && (
                    <Button variant="ghost" size="sm">View</Button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {!isLoading && !isError && (
          <div className="px-4 py-3 border-t border-slate-100 text-xs text-slate-400 flex gap-4">
            <span>{orders.filter((o: LabOrderSummary) => o.status === 'Completed').length} completed</span>
            <span>·</span>
            <span>{orders.filter((o: LabOrderSummary) => o.status === 'InProgress').length} in progress</span>
            <span>·</span>
            <span>{orders.filter((o: LabOrderSummary) => o.status === 'Ordered').length} pending collection</span>
          </div>
        )}
      </Card>
    </div>
  )
}
