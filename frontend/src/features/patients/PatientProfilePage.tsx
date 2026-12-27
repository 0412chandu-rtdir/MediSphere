import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { useQuery } from '@tanstack/react-query'
import { ArrowLeft, Phone, Mail, MapPin, AlertTriangle, Calendar, FileText, Pill } from 'lucide-react'
import { Card, CardHeader, Badge, Button } from '@/components/ui'
import { patientsApi, type AllergyResponse, type ContactResponse } from '@/lib/patients.api'

const TABS = ['Overview', 'Encounters', 'Prescriptions', 'Lab Results', 'Billing']

const severityVariant: Record<string, 'red' | 'yellow' | 'blue'> = {
  Severe:   'red',
  Moderate: 'yellow',
  Mild:     'blue',
}

export function PatientProfilePage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [activeTab, setActiveTab] = useState('Overview')

  const { data: patient, isLoading, isError } = useQuery({
    queryKey: ['patient', id],
    queryFn: () => patientsApi.getById(id!),
    enabled: !!id,
  })

  if (isLoading) {
    return (
      <div className="space-y-5">
        <div className="h-8 w-48 bg-slate-100 rounded animate-pulse" />
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
          <div className="lg:col-span-1 h-80 bg-slate-100 rounded-xl animate-pulse" />
          <div className="lg:col-span-2 h-80 bg-slate-100 rounded-xl animate-pulse" />
        </div>
      </div>
    )
  }

  if (isError || !patient) {
    return (
      <div className="text-center py-16 text-slate-500">
        Patient not found.{' '}
        <button onClick={() => navigate('/patients')} className="text-blue-600 underline">
          Back to patients
        </button>
      </div>
    )
  }

  const primaryContact = patient.contacts.find((c: ContactResponse) => c.isPrimary) ?? patient.contacts[0]

  const addressParts = [patient.addressLine1, patient.city, patient.state, patient.zipCode].filter(Boolean)
  const fullAddress = addressParts.join(', ')

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center gap-3">
        <button onClick={() => navigate('/patients')}
          className="text-slate-500 hover:text-slate-700 p-1.5 rounded-lg hover:bg-slate-100">
          <ArrowLeft size={18} />
        </button>
        <div className="flex-1">
          <div className="flex items-center gap-3">
            <h1 className="text-xl font-semibold text-slate-900">{patient.fullName}</h1>
            <Badge variant={patient.status === 'Active' ? 'green' : 'gray'}>{patient.status}</Badge>
          </div>
          <p className="text-sm text-slate-500 mt-0.5">
            MRN: <span className="font-mono">{patient.mrn}</span>
            {' · '}{patient.gender}{' · '}DOB {patient.dateOfBirth}{' · '}Age {patient.age}
          </p>
        </div>
        <Button leftIcon={<Calendar size={15} />} onClick={() => navigate('/appointments/new')}>
          Book appointment
        </Button>
      </div>

      {/* Tabs */}
      <div className="flex gap-1 border-b border-slate-200">
        {TABS.map(tab => (
          <button
            key={tab}
            onClick={() => setActiveTab(tab)}
            className={`px-4 py-2 text-sm font-medium transition-colors border-b-2 -mb-px ${
              activeTab === tab
                ? 'border-blue-600 text-blue-600'
                : 'border-transparent text-slate-500 hover:text-slate-700'
            }`}
          >
            {tab}
          </button>
        ))}
      </div>

      {activeTab === 'Overview' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
          {/* Left: demographics */}
          <div className="space-y-4">
            <Card>
              <CardHeader title="Contact" />
              <div className="space-y-2.5 text-sm">
                {patient.phone && (
                  <div className="flex items-center gap-2 text-slate-600">
                    <Phone size={14} className="text-slate-400" />
                    {patient.phone}
                  </div>
                )}
                {patient.email && (
                  <div className="flex items-center gap-2 text-slate-600">
                    <Mail size={14} className="text-slate-400" />
                    {patient.email}
                  </div>
                )}
                {fullAddress && (
                  <div className="flex items-start gap-2 text-slate-600">
                    <MapPin size={14} className="text-slate-400 mt-0.5 shrink-0" />
                    {fullAddress}
                  </div>
                )}
              </div>
            </Card>

            <Card>
              <CardHeader title="Medical Info" />
              <div className="space-y-2 text-sm">
                <div className="flex justify-between">
                  <span className="text-slate-500">Blood type</span>
                  <span className="font-medium text-slate-900">{patient.bloodType || '—'}</span>
                </div>
                <div className="flex justify-between">
                  <span className="text-slate-500">Marital status</span>
                  <span className="font-medium text-slate-900">{patient.maritalStatus || '—'}</span>
                </div>
              </div>
            </Card>

            {primaryContact && (
              <Card>
                <CardHeader title="Emergency Contact" />
                <div className="text-sm space-y-1">
                  <div className="font-medium text-slate-900">{primaryContact.name}</div>
                  <div className="text-slate-500">{primaryContact.relationship}</div>
                  {primaryContact.phone && (
                    <div className="flex items-center gap-2 text-slate-600 mt-1">
                      <Phone size={13} className="text-slate-400" />
                      {primaryContact.phone}
                    </div>
                  )}
                </div>
              </Card>
            )}
          </div>

          {/* Right: allergies + activity */}
          <div className="lg:col-span-2 space-y-4">
            {/* Allergies */}
            <Card>
              <CardHeader
                title="Allergies"
                action={
                  patient.allergies.length > 0
                    ? <Badge variant="red">{patient.allergies.length} known</Badge>
                    : <Badge variant="gray">None on file</Badge>
                }
              />
              {patient.allergies.length === 0 ? (
                <p className="text-sm text-slate-400">No allergies documented.</p>
              ) : (
                <div className="space-y-2">
                  {patient.allergies.map((a: AllergyResponse) => (
                    <div key={a.id}
                      className="flex items-center justify-between py-2 px-3 rounded-lg bg-red-50 border border-red-100">
                      <div className="flex items-center gap-2">
                        <AlertTriangle size={14} className="text-red-500" />
                        <span className="text-sm font-medium text-slate-900">{a.substance}</span>
                        {a.reaction && (
                          <span className="text-xs text-slate-500">— {a.reaction}</span>
                        )}
                      </div>
                      <Badge variant={severityVariant[a.severity] ?? 'yellow'}>{a.severity}</Badge>
                    </div>
                  ))}
                </div>
              )}
            </Card>

            {/* Quick links */}
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              {[
                { icon: FileText, label: 'Encounters',   count: '—', color: 'blue',   tab: 'Encounters' },
                { icon: Pill,     label: 'Prescriptions', count: '—', color: 'purple', tab: 'Prescriptions' },
                { icon: Calendar, label: 'Appointments',  count: '—', color: 'navy',   tab: 'Overview' },
              ].map(item => (
                <button key={item.label} onClick={() => setActiveTab(item.tab)}
                  className="flex items-center gap-3 p-4 rounded-xl border border-slate-200 hover:border-blue-200 hover:bg-blue-50 transition-colors text-left">
                  <div className="p-2 rounded-lg bg-blue-100">
                    <item.icon size={16} className="text-blue-600" />
                  </div>
                  <div>
                    <div className="text-lg font-semibold text-slate-900">{item.count}</div>
                    <div className="text-xs text-slate-500">{item.label}</div>
                  </div>
                </button>
              ))}
            </div>
          </div>
        </div>
      )}

      {activeTab !== 'Overview' && (
        <Card>
          <div className="py-10 text-center text-sm text-slate-400">
            {activeTab} records will be connected in Phase 6.
          </div>
        </Card>
      )}
    </div>
  )
}
