import { useNavigate } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft } from 'lucide-react'
import { Card, CardHeader, Button, Input, Select } from '@/components/ui'
import { patientsApi, type PatientDetail } from '@/lib/patients.api'
import { useState } from 'react'

const schema = z.object({
  firstName:   z.string().min(1, 'Required'),
  lastName:    z.string().min(1, 'Required'),
  dateOfBirth: z.string().min(1, 'Required'),
  gender:      z.string().min(1, 'Required'),
  email:       z.string().email('Enter valid email').or(z.literal('')).optional(),
  phone:       z.string().min(10, 'Enter valid phone number'),
  addressLine1: z.string().min(1, 'Required'),
  city:        z.string().min(1, 'Required'),
  state:       z.string().min(2, 'Required'),
  zipCode:     z.string().min(5, 'Required'),
  bloodType:   z.string().optional(),
  maritalStatus: z.string().optional(),
})

type Form = z.infer<typeof schema>

const US_STATES = [
  { value: 'AL', label: 'Alabama' }, { value: 'AK', label: 'Alaska' },
  { value: 'AZ', label: 'Arizona' }, { value: 'CA', label: 'California' },
  { value: 'CO', label: 'Colorado' }, { value: 'FL', label: 'Florida' },
  { value: 'GA', label: 'Georgia' }, { value: 'IL', label: 'Illinois' },
  { value: 'MA', label: 'Massachusetts' }, { value: 'MI', label: 'Michigan' },
  { value: 'MN', label: 'Minnesota' }, { value: 'NY', label: 'New York' },
  { value: 'NC', label: 'North Carolina' }, { value: 'OH', label: 'Ohio' },
  { value: 'PA', label: 'Pennsylvania' }, { value: 'TX', label: 'Texas' },
  { value: 'WA', label: 'Washington' }, { value: 'WI', label: 'Wisconsin' },
]

export function PatientRegistrationPage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [serverError, setServerError] = useState<string | null>(null)

  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<Form>({
    resolver: zodResolver(schema),
  })

  const mutation = useMutation({
    mutationFn: (data: Form) =>
      patientsApi.register({
        firstName:   data.firstName,
        lastName:    data.lastName,
        dateOfBirth: data.dateOfBirth,   // 'YYYY-MM-DD' — matches DateOnly serialization
        gender:      data.gender,
        email:       data.email || undefined,
        phone:       data.phone,
        addressLine1: data.addressLine1,
        city:        data.city,
        state:       data.state,
        zipCode:     data.zipCode,
        bloodType:   data.bloodType || undefined,
        maritalStatus: data.maritalStatus || undefined,
      }),
    onSuccess: (patient: PatientDetail) => {
      queryClient.invalidateQueries({ queryKey: ['patients'] })
      navigate(`/patients/${patient.id}`)
    },
    onError: (err: unknown) => {
      const msg = (err as { response?: { data?: { errors?: string[] } } })
        ?.response?.data?.errors?.join(', ') ?? 'Registration failed. Please try again.'
      setServerError(msg)
    },
  })

  const onSubmit = (data: Form) => {
    setServerError(null)
    mutation.mutate(data)
  }

  return (
    <div className="max-w-3xl mx-auto space-y-5">
      <div className="flex items-center gap-3">
        <button onClick={() => navigate('/patients')}
          className="text-slate-500 hover:text-slate-700 p-1.5 rounded-lg hover:bg-slate-100">
          <ArrowLeft size={18} />
        </button>
        <div>
          <h1 className="text-xl font-semibold text-slate-900">Register New Patient</h1>
          <p className="text-sm text-slate-500">Complete all required fields</p>
        </div>
      </div>

      {serverError && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm rounded-lg px-4 py-3">
          {serverError}
        </div>
      )}

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
        {/* Demographics */}
        <Card>
          <CardHeader title="Demographics" />
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <Input label="First name" required error={errors.firstName?.message} {...register('firstName')} />
            <Input label="Last name"  required error={errors.lastName?.message}  {...register('lastName')} />
            <Input label="Date of birth" type="date" required error={errors.dateOfBirth?.message} {...register('dateOfBirth')} />
            <Select label="Gender" required options={[
              { value: 'Female',  label: 'Female' },
              { value: 'Male',    label: 'Male' },
              { value: 'Other',   label: 'Other / Non-binary' },
              { value: 'Unknown', label: 'Prefer not to say' },
            ]} placeholder="Select gender" error={errors.gender?.message} {...register('gender')} />
            <Select label="Blood type" options={[
              { value: 'APositive',  label: 'A+' },
              { value: 'ANegative',  label: 'A−' },
              { value: 'BPositive',  label: 'B+' },
              { value: 'BNegative',  label: 'B−' },
              { value: 'ABPositive', label: 'AB+' },
              { value: 'ABNegative', label: 'AB−' },
              { value: 'OPositive',  label: 'O+' },
              { value: 'ONegative',  label: 'O−' },
              { value: 'Unknown',    label: 'Unknown' },
            ]} placeholder="Select blood type" {...register('bloodType')} />
            <Select label="Marital status" options={[
              { value: 'Single',    label: 'Single' },
              { value: 'Married',   label: 'Married' },
              { value: 'Divorced',  label: 'Divorced' },
              { value: 'Widowed',   label: 'Widowed' },
              { value: 'Separated', label: 'Separated' },
            ]} placeholder="Select status" {...register('maritalStatus')} />
          </div>
        </Card>

        {/* Contact */}
        <Card>
          <CardHeader title="Contact Information" />
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <Input label="Email address" type="email" error={errors.email?.message} {...register('email')} />
            <Input label="Phone number" type="tel" required error={errors.phone?.message} {...register('phone')} />
            <div className="md:col-span-2">
              <Input label="Street address" required error={errors.addressLine1?.message} {...register('addressLine1')} />
            </div>
            <Input label="City"     required error={errors.city?.message}    {...register('city')} />
            <Select label="State" required options={US_STATES} placeholder="Select state"
              error={errors.state?.message} {...register('state')} />
            <Input label="ZIP code" required error={errors.zipCode?.message} {...register('zipCode')} />
          </div>
        </Card>

        <div className="flex justify-end gap-3">
          <Button variant="outline" type="button" onClick={() => navigate('/patients')}>
            Cancel
          </Button>
          <Button type="submit" loading={isSubmitting || mutation.isPending}>
            Register patient
          </Button>
        </div>
      </form>
    </div>
  )
}
