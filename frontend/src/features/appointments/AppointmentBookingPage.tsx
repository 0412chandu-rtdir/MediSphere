import { useNavigate, useSearchParams } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft } from 'lucide-react'
import { useState } from 'react'
import { Card, CardHeader, Button, Input, Select } from '@/components/ui'
import { patientsApi, type PatientSummary } from '@/lib/patients.api'
import { providersApi, type ProviderSummary } from '@/lib/providers.api'
import { appointmentsApi, type AppointmentDetail } from '@/lib/appointments.api'

const schema = z.object({
  patientId:    z.string().min(1, 'Select a patient'),
  providerId:   z.string().min(1, 'Select a provider'),
  date:         z.string().min(1, 'Select a date'),
  startTime:    z.string().min(1, 'Select a start time'),
  durationMins: z.coerce.number().min(15, 'Min 15 min').max(240, 'Max 4 hours'),
  type:         z.string().min(1, 'Select appointment type'),
  chiefComplaint: z.string().optional(),
})

type Form = z.infer<typeof schema>

const TIME_SLOTS = Array.from({ length: 22 }, (_, i) => {
  const totalMins = 8 * 60 + i * 30   // 08:00 to 18:30 in 30-min steps
  const h = String(Math.floor(totalMins / 60)).padStart(2, '0')
  const m = String(totalMins % 60).padStart(2, '0')
  return { value: `${h}:${m}`, label: `${h}:${m}` }
})

const DURATION_OPTIONS = [
  { value: '15',  label: '15 minutes' },
  { value: '20',  label: '20 minutes' },
  { value: '30',  label: '30 minutes (default)' },
  { value: '45',  label: '45 minutes' },
  { value: '60',  label: '60 minutes' },
  { value: '90',  label: '90 minutes' },
]

// Hardcoded location id from seeded data -- will be dynamic in Phase 6
const PLACEHOLDER_LOCATION_ID = '00000000-0000-0000-0000-000000000001'

export function AppointmentBookingPage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [searchParams] = useSearchParams()
  const preselectedPatientId = searchParams.get('patientId') ?? ''
  const [serverError, setServerError] = useState<string | null>(null)

  const { data: patientsData, isLoading: loadingPatients } = useQuery({
    queryKey: ['patients-list'],
    queryFn: () => patientsApi.search(undefined, 1, 100),
    staleTime: 60_000,
  })

  const { data: providersData, isLoading: loadingProviders } = useQuery({
    queryKey: ['providers-list'],
    queryFn: () => providersApi.list(1, 100),
    staleTime: 60_000,
  })

  const { register, handleSubmit, formState: { errors } } = useForm<Form>({
    resolver: zodResolver(schema),
    defaultValues: {
      patientId:    preselectedPatientId,
      durationMins: 30,
    },
  })

  const mutation = useMutation({
    mutationFn: (data: Form) => {
      // Combine date + startTime into an ISO datetime
      const start = new Date(`${data.date}T${data.startTime}:00`)
      const end   = new Date(start.getTime() + data.durationMins * 60_000)
      return appointmentsApi.book({
        patientId:      data.patientId,
        providerId:     data.providerId,
        locationId:     PLACEHOLDER_LOCATION_ID,
        scheduledStart: start.toISOString(),
        scheduledEnd:   end.toISOString(),
        type:           data.type,
        chiefComplaint: data.chiefComplaint || undefined,
      })
    },
    onSuccess: (appt: AppointmentDetail) => {
      queryClient.invalidateQueries({ queryKey: ['appointments'] })
      navigate(`/appointments`)
      console.info('Appointment booked:', appt.id)
    },
    onError: (err: unknown) => {
      const msg = (err as { response?: { data?: { errors?: string[] } } })
        ?.response?.data?.errors?.join(', ') ?? 'Booking failed. The slot may already be taken.'
      setServerError(msg)
    },
  })

  const patientOptions = (patientsData?.items ?? []).map((p: PatientSummary) => ({
    value: p.id,
    label: `${p.fullName} — ${p.mrn}`,
  }))

  const providerOptions = (providersData?.items ?? []).map((p: ProviderSummary) => ({
    value: p.id,
    label: `Dr. ${p.fullName}${p.specialization ? ` (${p.specialization})` : ''}`,
  }))

  const isLoading = loadingPatients || loadingProviders

  return (
    <div className="max-w-2xl mx-auto space-y-5">
      <div className="flex items-center gap-3">
        <button onClick={() => navigate('/appointments')}
          className="text-slate-500 hover:text-slate-700 p-1.5 rounded-lg hover:bg-slate-100">
          <ArrowLeft size={18} />
        </button>
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Book Appointment</h1>
          <p className="text-sm text-slate-500">Schedule a new patient visit</p>
        </div>
      </div>

      {serverError && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm rounded-lg px-4 py-3">
          {serverError}
        </div>
      )}

      <form onSubmit={handleSubmit(d => mutation.mutate(d))} className="space-y-5">
        <Card>
          <CardHeader title="Appointment Details" />

          {isLoading ? (
            <div className="space-y-3">
              {[1, 2, 3, 4].map(i => (
                <div key={i} className="h-10 bg-slate-100 rounded animate-pulse" />
              ))}
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <Select
                label="Patient" required
                options={patientOptions}
                placeholder="Search or select patient"
                error={errors.patientId?.message}
                {...register('patientId')}
              />
              <Select
                label="Provider" required
                options={providerOptions}
                placeholder="Select provider"
                error={errors.providerId?.message}
                {...register('providerId')}
              />
              <Input label="Date" type="date" required error={errors.date?.message} {...register('date')} />
              <Select
                label="Start time" required
                options={TIME_SLOTS}
                placeholder="Select time"
                error={errors.startTime?.message}
                {...register('startTime')}
              />
              <Select
                label="Duration"
                options={DURATION_OPTIONS}
                error={errors.durationMins?.message}
                {...register('durationMins')}
              />
              <Select
                label="Appointment type" required
                options={[
                  { value: 'NewPatient',   label: 'New Patient' },
                  { value: 'FollowUp',     label: 'Follow-up' },
                  { value: 'Consultation', label: 'Consultation' },
                  { value: 'LabReview',    label: 'Lab Review' },
                  { value: 'Urgent',       label: 'Urgent Care' },
                  { value: 'WellVisit',    label: 'Well Visit' },
                ]}
                placeholder="Select type"
                error={errors.type?.message}
                {...register('type')}
              />
              <div className="md:col-span-2">
                <label className="block text-sm font-medium text-slate-700 mb-1.5">
                  Chief complaint <span className="text-slate-400 font-normal">(optional)</span>
                </label>
                <textarea
                  rows={3}
                  className="block w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm text-slate-900 focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
                  placeholder="Reason for visit…"
                  {...register('chiefComplaint')}
                />
              </div>
            </div>
          )}
        </Card>

        <div className="flex justify-end gap-3">
          <Button variant="outline" type="button" onClick={() => navigate('/appointments')}>
            Cancel
          </Button>
          <Button type="submit" loading={mutation.isPending} disabled={isLoading}>
            Confirm booking
          </Button>
        </div>
      </form>
    </div>
  )
}
