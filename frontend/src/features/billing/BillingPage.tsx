import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { DollarSign, RefreshCw, AlertCircle } from 'lucide-react'
import { billingApi, type InvoiceSummary } from '@/lib/billing.api'
import { Card, Badge, Button } from '@/components/ui'

type StatusVariant = 'gray' | 'blue' | 'yellow' | 'green' | 'red' | 'purple'

const STATUS_BADGE: Record<string, StatusVariant> = {
  Draft:          'gray',
  Issued:         'blue',
  PartiallyPaid:  'yellow',
  Paid:           'green',
  Overdue:        'red',
  Cancelled:      'gray',
  Void:           'gray',
}

function fmt(iso: string) {
  return new Date(iso).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })
}

function usd(n: number) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(n)
}

export function BillingPage() {
  const [statusFilter, setStatusFilter] = useState('')
  const [page, setPage] = useState(1)

  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ['invoices', statusFilter, page],
    queryFn: () => billingApi.listInvoices({ status: statusFilter || undefined, page, pageSize: 20 }),
    staleTime: 30_000,
  })

  const invoices = data?.items ?? []
  const totalPages = data?.totalPages ?? 1

  const totalRevenue = invoices.reduce((s: number, i: InvoiceSummary) => s + i.paidAmount, 0)
  const totalOutstanding = invoices.reduce((s: number, i: InvoiceSummary) => s + i.balanceDue, 0)

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Billing</h1>
          <p className="text-sm text-slate-500 mt-0.5">
            {isLoading ? 'Loading…' : `${data?.totalCount ?? 0} invoices`}
          </p>
        </div>
        <div className="flex gap-2">
          <Button variant="ghost" size="md" leftIcon={<RefreshCw size={15} />} onClick={() => refetch()} />
          <Button leftIcon={<DollarSign size={15} />}>New invoice</Button>
        </div>
      </div>

      {/* Summary cards */}
      {!isLoading && invoices.length > 0 && (
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <Card padding="sm" className="flex items-center gap-3">
            <div className="p-2 rounded-lg bg-green-100">
              <DollarSign size={18} className="text-green-600" />
            </div>
            <div>
              <div className="text-lg font-semibold text-slate-900">{usd(totalRevenue)}</div>
              <div className="text-xs text-slate-500">Collected (this page)</div>
            </div>
          </Card>
          <Card padding="sm" className="flex items-center gap-3">
            <div className="p-2 rounded-lg bg-yellow-100">
              <AlertCircle size={18} className="text-yellow-600" />
            </div>
            <div>
              <div className="text-lg font-semibold text-slate-900">{usd(totalOutstanding)}</div>
              <div className="text-xs text-slate-500">Outstanding (this page)</div>
            </div>
          </Card>
          <Card padding="sm" className="flex items-center gap-3">
            <div className="p-2 rounded-lg bg-blue-100">
              <DollarSign size={18} className="text-blue-600" />
            </div>
            <div>
              <div className="text-lg font-semibold text-slate-900">{invoices.length}</div>
              <div className="text-xs text-slate-500">Invoices loaded</div>
            </div>
          </Card>
        </div>
      )}

      {/* Status filter */}
      <div className="flex gap-2 flex-wrap">
        {['', 'Draft', 'Issued', 'PartiallyPaid', 'Paid', 'Overdue'].map(s => (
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
            Failed to load invoices.{' '}
            <button onClick={() => refetch()} className="underline">Retry</button>
          </div>
        )}

        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-slate-100">
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Invoice #</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Patient</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Issued</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Due</th>
              <th className="px-4 py-3 text-right text-xs font-semibold text-slate-500 uppercase">Total</th>
              <th className="px-4 py-3 text-right text-xs font-semibold text-slate-500 uppercase">Balance</th>
              <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-50">
            {isLoading && Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>
                {[1,2,3,4,5,6,7,8].map(c => (
                  <td key={c} className="px-4 py-3">
                    <div className="h-4 bg-slate-100 rounded animate-pulse" />
                  </td>
                ))}
              </tr>
            ))}

            {!isLoading && invoices.length === 0 && (
              <tr>
                <td colSpan={8} className="px-4 py-10 text-center text-slate-400 text-sm">
                  No invoices found.
                </td>
              </tr>
            )}

            {invoices.map((inv: InvoiceSummary) => (
              <tr key={inv.id} className="hover:bg-slate-50 transition-colors cursor-pointer">
                <td className="px-4 py-3 font-mono text-xs text-slate-600">{inv.invoiceNumber}</td>
                <td className="px-4 py-3 font-medium text-slate-900">{inv.patientName}</td>
                <td className="px-4 py-3 text-slate-500 hidden md:table-cell text-xs">{fmt(inv.issuedAt)}</td>
                <td className="px-4 py-3 text-slate-500 hidden md:table-cell text-xs">{fmt(inv.dueDate)}</td>
                <td className="px-4 py-3 text-right font-medium text-slate-900">{usd(inv.totalAmount)}</td>
                <td className={`px-4 py-3 text-right font-medium ${inv.balanceDue > 0 ? 'text-red-600' : 'text-green-600'}`}>
                  {usd(inv.balanceDue)}
                </td>
                <td className="px-4 py-3">
                  <Badge variant={STATUS_BADGE[inv.status] ?? 'gray'}>{inv.status}</Badge>
                </td>
                <td className="px-4 py-3">
                  <Button variant="ghost" size="sm">View</Button>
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
