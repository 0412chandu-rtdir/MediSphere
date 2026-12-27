import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useQuery } from '@tanstack/react-query'
import { Search, Plus, Filter, RefreshCw } from 'lucide-react'
import { useDebounce } from '@/lib/useDebounce'
import { patientsApi, type PatientSummary } from '@/lib/patients.api'
import { Card, Button, Badge, Table, Input } from '@/components/ui'

export function PatientsPage() {
  const navigate = useNavigate()
  const [search, setSearch] = useState('')
  const [page, setPage] = useState(1)
  const debouncedSearch = useDebounce(search, 350)

  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ['patients', debouncedSearch, page],
    queryFn: () => patientsApi.search(debouncedSearch || undefined, page, 20),
    staleTime: 30_000,
  })

  const patients = data?.items ?? []
  const totalCount = data?.totalCount ?? 0
  const totalPages = data?.totalPages ?? 1

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Patients</h1>
          <p className="text-sm text-slate-500 mt-0.5">
            {isLoading ? 'Loading…' : `${totalCount.toLocaleString()} total patients`}
          </p>
        </div>
        <Button leftIcon={<Plus size={15} />} onClick={() => navigate('/patients/new')}>
          Register patient
        </Button>
      </div>

      <Card padding="none">
        {/* Search + filter bar */}
        <div className="flex items-center gap-3 p-4 border-b border-slate-100">
          <div className="flex-1">
            <Input
              placeholder="Search by name, MRN or email…"
              leftIcon={<Search size={15} />}
              value={search}
              onChange={e => { setSearch(e.target.value); setPage(1) }}
            />
          </div>
          <Button variant="outline" size="md" leftIcon={<Filter size={15} />}>
            Filters
          </Button>
          <Button variant="ghost" size="md" leftIcon={<RefreshCw size={15} />} onClick={() => refetch()} />
        </div>

        {isError && (
          <div className="p-6 text-center text-sm text-red-500">
            Failed to load patients.{' '}
            <button onClick={() => refetch()} className="underline">Retry</button>
          </div>
        )}

        {!isError && (
          <Table<PatientSummary>
            columns={[
              { key: 'mrn', header: 'MRN', className: 'font-mono text-xs text-slate-500' },
              {
                key: 'fullName', header: 'Patient',
                render: (row: PatientSummary) => (
                  <div>
                    <div className="font-medium text-slate-900">{row.fullName}</div>
                    <div className="text-xs text-slate-400">
                      {row.gender} · DOB {row.dateOfBirth} · Age {row.age}
                    </div>
                  </div>
                ),
              },
              { key: 'phone', header: 'Phone', render: (row: PatientSummary) => row.phone ?? '—' },
              {
                key: 'email', header: 'Email',
                className: 'hidden lg:table-cell text-slate-500',
                render: (row: PatientSummary) => row.email ?? '—',
              },
              {
                key: 'status', header: 'Status',
                render: (row: PatientSummary) => (
                  <Badge variant={row.status === 'Active' ? 'green' : 'gray'}>{row.status}</Badge>
                ),
              },
              {
                key: 'actions', header: '',
                render: (row: PatientSummary) => (
                  <Button
                    variant="ghost" size="sm"
                    onClick={(e: React.MouseEvent) => { e.stopPropagation(); navigate(`/patients/${row.id}`) }}
                  >
                    View chart
                  </Button>
                ),
              },
            ]}
            data={patients}
            keyExtractor={(r: PatientSummary) => r.id}
            onRowClick={(r: PatientSummary) => navigate(`/patients/${r.id}`)}
            loading={isLoading}
            emptyMessage={
              debouncedSearch
                ? `No patients match "${debouncedSearch}"`
                : 'No patients registered yet.'
            }
          />
        )}

        {/* Pagination */}
        {totalPages > 1 && (
          <div className="flex items-center justify-between px-4 py-3 border-t border-slate-100">
            <span className="text-xs text-slate-500">
              Page {page} of {totalPages}
            </span>
            <div className="flex gap-2">
              <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => setPage(p => p - 1)}>
                Previous
              </Button>
              <Button variant="outline" size="sm" disabled={page >= totalPages} onClick={() => setPage(p => p + 1)}>
                Next
              </Button>
            </div>
          </div>
        )}
      </Card>
    </div>
  )
}
