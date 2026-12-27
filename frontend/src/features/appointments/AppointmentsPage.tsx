import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Plus, ChevronLeft, ChevronRight, RefreshCw } from 'lucide-react'
import { Card, Badge, Button } from '@/components/ui'
import { appointmentsApi, type AppointmentSummary } from '@/lib/appointments.api'

const STATUS_BADGE: Record<string, React.ReactNode> = {
  Scheduled:  <Badge variant="blue">Scheduled</Badge>,
  Confirmed:  <Badge variant="navy">Confirmed</Badge>,
  CheckedIn:  <Badge variant="yellow">Arrived</Badge>,
  InProgress: <Badge variant="purple">In Progress</Badge>,
  Completed:  <Badge variant="green">Completed</Badge>,
  Cancelled:  <Badge variant="red">Cancelled</Badge>,
  NoShow:     <Badge variant="gray">No Show</Badge>,
}

function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })
}

function durationMinutes(start: string, end: string) {
  return Math.round((new Date(end).getTime() - new Date(start).getTime()) / 60000)
}

function toDateString(d: Date) {
  // 'YYYY-MM-DD' in local time
  return d.toLocaleDateString('en-CA')   // en-CA gives YYYY-MM-DD
}

function friendlyDate(d: Date) {
  return d.toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric', year: 'numeric' })
}

export function AppointmentsPage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [selectedDate, setSelectedDate] = useState(() => new Date())

  const dateStr = toDateString(selectedDate)
  const dayStart = new Date(selectedDate)
  dayStart.setHours(0, 0, 0, 0)
  const dayEnd = new Date(selectedDate)
  dayEnd.setHours(23, 59, 59, 999)

  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ['appointments', dateStr],
    queryFn: () =>
      appointmentsApi.list({
        from: dayStart.toISOString(),
        to:   dayEnd.toISOString(),
        pageSize: 50,
      }),
    staleTime: 20_000,
  })

  const appointments = data?.items ?? []

  const checkInMutation = useMutation({
    mutationFn: (id: string) => appointmentsApi.checkIn(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['appointments', dateStr] }),
  })

  const prevDay = () => setSelectedDate(d => { const n = new Date(d); n.setDate(n.getDate() - 1); return n })
  const nextDay = () => setSelectedDate(d => { const n = new Date(d); n.setDate(n.getDate() + 1); return n })
  const goToday = () => setSelectedDate(new Date())

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Appointments</h1>
          <p className="text-sm text-slate-500 mt-0.5">{friendlyDate(selectedDate)}</p>
        </div>
        <div className="flex items-center gap-2">
          <Button variant="ghost" size="md" leftIcon={<RefreshCw size={15} />} onClick={() => refetch()} />
          <Button leftIcon={<Plus size={15} />} onClick={() => navigate('/appointments/new')}>
            New appointment
          </Button>
        </div>
      </div>

      {/* Date nav */}
      <div className="flex items-center gap-2">
        <button className="p-1.5 rounded-lg hover:bg-slate-100 text-slate-500" onClick={prevDay}>
          <ChevronLeft size={16} />
        </button>
        <span className="text-sm font-medium text-slate-900 min-w-[160px] text-center">
          {friendlyDate(selectedDate).split(',').slice(0, 2).join(',')}
        </span>
        <button className="p-1.5 rounded-lg hover:bg-slate-100 text-slate-500" onClick={nextDay}>
          <ChevronRight size={16} />
        </button>
        <button className="text-xs text-blue-600 hover:text-blue-700 ml-1 underline-offset-2" onClick={goToday}>
          Today
        </button>
      </div>

      <Card padding="none">
        {isError && (
          <div className="p-6 text-center text-sm text-red-500">
            Failed to load appointments.{' '}
            <button onClick={() => refetch()} className="underline">Retry</button>
          </div>
        )}

        {!isError && (
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-slate-100">
                <th className="px-6 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Time</th>
                <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Patient</th>
                <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden md:table-cell">Provider</th>
                <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase hidden lg:table-cell">Type</th>
                <th className="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Status</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-50">
              {isLoading &&
                Array.from({ length: 6 }).map((_, i) => (
                  <tr key={i}>
                    {[1, 2, 3, 4, 5, 6].map(c => (
                      <td key={c} className="px-4 py-3">
                        <div className="h-4 bg-slate-100 rounded animate-pulse" />
                      </td>
                    ))}
                  </tr>
                ))}

              {!isLoading && appointments.length === 0 && (
                <tr>
                  <td colSpan={6} className="px-4 py-10 text-center text-slate-400 text-sm">
                    No appointments scheduled for this day.
                  </td>
                </tr>
              )}

              {!isLoading && appointments.map((apt: AppointmentSummary) => (
                <tr key={apt.id} className="hover:bg-slate-50 transition-colors cursor-pointer"
                  onClick={() => navigate(`/appointments/${apt.id}`)}>
                  <td className="px-6 py-3">
                    <div className="font-medium text-slate-900">{formatTime(apt.scheduledStart)}</div>
                    <div className="text-xs text-slate-400">{durationMinutes(apt.scheduledStart, apt.scheduledEnd)} min</div>
                  </td>
                  <td className="px-4 py-3">
                    <div className="font-medium text-slate-900">{apt.patientName}</div>
                    {apt.chiefComplaint && (
                      <div className="text-xs text-slate-400 truncate max-w-[180px]">{apt.chiefComplaint}</div>
                    )}
                  </td>
                  <td className="px-4 py-3 text-slate-600 hidden md:table-cell">{apt.providerName}</td>
                  <td className="px-4 py-3 text-slate-500 hidden lg:table-cell">{apt.type}</td>
                  <td className="px-4 py-3">{STATUS_BADGE[apt.status] ?? <Badge variant="gray">{apt.status}</Badge>}</td>
                  <td className="px-4 py-3">
                    {apt.status === 'Confirmed' ? (
                      <Button variant="outline" size="sm"
                        loading={checkInMutation.isPending}
                        onClick={e => { e.stopPropagation(); checkInMutation.mutate(apt.id) }}>
                        Check in
                      </Button>
                    ) : (
                      <Button variant="ghost" size="sm"
                        onClick={e => { e.stopPropagation(); navigate(`/appointments/${apt.id}`) }}>
                        Open
                      </Button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}

        {!isLoading && !isError && (
          <div className="px-6 py-3 border-t border-slate-100 flex items-center gap-4 text-xs text-slate-400">
            <span>{appointments.length} appointments</span>
            <span>·</span>
            <span>{appointments.filter((a: AppointmentSummary) => a.status === 'Completed').length} completed</span>
            <span>·</span>
            <span>{appointments.filter((a: AppointmentSummary) => ['Scheduled', 'Confirmed'].includes(a.status)).length} upcoming</span>
          </div>
        )}
      </Card>
    </div>
  )
}
