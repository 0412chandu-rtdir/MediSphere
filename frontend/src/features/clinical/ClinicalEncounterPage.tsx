import { useState, useEffect } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Save, CheckCircle, Plus } from 'lucide-react'
import { Card, CardHeader, Badge, Button } from '@/components/ui'
import { encountersApi, type EncounterDetail } from '@/lib/encounters.api'

// ── Vitals config ─────────────────────────────────────────────────────────────
const VITAL_FIELDS = [
  { type: 'BloodPressure', label: 'Blood Pressure', unit: 'mmHg', placeholder: '120/80' },
  { type: 'HeartRate',     label: 'Heart Rate',     unit: 'bpm',  placeholder: '72' },
  { type: 'Temperature',   label: 'Temperature',    unit: '°F',   placeholder: '98.6' },
  { type: 'OxygenSat',     label: 'SpO₂',           unit: '%',    placeholder: '98' },
  { type: 'Weight',        label: 'Weight',         unit: 'lbs',  placeholder: '165' },
  { type: 'Height',        label: 'Height',         unit: 'in',   placeholder: '67' },
]

function fmtDate(iso: string) {
  return new Date(iso).toLocaleString('en-US', {
    month: 'long', day: 'numeric', year: 'numeric',
    hour: '2-digit', minute: '2-digit',
  })
}

function NewEncounterStub() {
  const navigate = useNavigate()
  return (
    <div className="max-w-lg mx-auto mt-16 text-center space-y-4">
      <div className="text-4xl">🩺</div>
      <h2 className="text-lg font-semibold text-slate-900">Start a New Encounter</h2>
      <p className="text-sm text-slate-500">
        Open a patient chart and click <strong>New encounter</strong> from there,
        so the encounter is linked to a patient and provider.
      </p>
      <Button onClick={() => navigate('/patients')}>Go to Patients</Button>
    </div>
  )
}

export function ClinicalEncounterPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const [localVitals, setLocalVitals]       = useState<Record<string, string>>({})
  const [narrative, setNarrative]           = useState<Record<string, string>>({})
  const [narrativeDirty, setNarrativeDirty] = useState(false)
  const [newDiag, setNewDiag]               = useState({ icd10Code: '', description: '' })
  const [showDiagForm, setShowDiagForm]     = useState(false)
  const [serverError, setServerError]       = useState<string | null>(null)
  const [narrativeSeeded, setNarrativeSeeded] = useState(false)

  // ── Fetch ─────────────────────────────────────────────────────────────────
  const { data: encounter, isLoading, isError } = useQuery({
    queryKey: ['encounter', id],
    queryFn: () => encountersApi.getById(id!),
    enabled: !!id,
  })

  // Seed narrative fields once after first load (TanStack Query v5: no onSuccess in useQuery)
  useEffect(() => {
    if (encounter && !narrativeSeeded) {
      setNarrative({
        chiefComplaint:      encounter.chiefComplaint      ?? '',
        hpi:                 encounter.hpi                 ?? '',
        reviewOfSystems:     encounter.reviewOfSystems     ?? '',
        physicalExamination: encounter.physicalExamination ?? '',
        assessment:          encounter.assessment          ?? '',
        plan:                encounter.plan                ?? '',
      })
      setNarrativeSeeded(true)
    }
  }, [encounter, narrativeSeeded])

  // ── Mutations ─────────────────────────────────────────────────────────────
  const saveNarrative = useMutation({
    mutationFn: () => encountersApi.updateNarrative(id!, {
      chiefComplaint:      narrative.chiefComplaint      || undefined,
      hpi:                 narrative.hpi                 || undefined,
      reviewOfSystems:     narrative.reviewOfSystems     || undefined,
      physicalExamination: narrative.physicalExamination || undefined,
      assessment:          narrative.assessment          || undefined,
      plan:                narrative.plan                || undefined,
    }),
    onSuccess: () => {
      setNarrativeDirty(false)
      queryClient.invalidateQueries({ queryKey: ['encounter', id] })
    },
    onError: () => setServerError('Failed to save notes.'),
  })

  const addVital = useMutation({
    mutationFn: ({ type, value, unit }: { type: string; value: number; unit: string }) =>
      encountersApi.addVital(id!, { type, value, unit }),
    onSuccess: () => {
      setLocalVitals({})
      queryClient.invalidateQueries({ queryKey: ['encounter', id] })
    },
    onError: () => setServerError('Failed to record vital.'),
  })

  const addDiagnosis = useMutation({
    mutationFn: () => encountersApi.addDiagnosis(id!, {
      icd10Code:   newDiag.icd10Code,
      description: newDiag.description,
      role:        'Primary',
      status:      'Active',
    }),
    onSuccess: () => {
      setNewDiag({ icd10Code: '', description: '' })
      setShowDiagForm(false)
      queryClient.invalidateQueries({ queryKey: ['encounter', id] })
    },
    onError: () => setServerError('Failed to add diagnosis.'),
  })

  const signEncounter = useMutation({
    mutationFn: () => encountersApi.sign(id!),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['encounter', id] }),
    onError: () => setServerError('Failed to sign encounter.'),
  })

  const amendEncounter = useMutation({
    mutationFn: () => encountersApi.amend(id!, 'Provider-initiated amendment'),
    onSuccess: (data: EncounterDetail) => navigate(`/clinical/${data.id}`),
    onError: () => setServerError('Failed to create amendment.'),
  })

  const saveVitals = () => {
    for (const v of VITAL_FIELDS) {
      const raw = localVitals[v.type]?.trim()
      if (raw) {
        addVital.mutate({ type: v.type, value: parseFloat(raw), unit: v.unit })
      }
    }
  }

  // ── Edge cases ────────────────────────────────────────────────────────────
  if (!id) return <NewEncounterStub />

  if (isLoading) {
    return (
      <div className="max-w-4xl mx-auto space-y-5">
        <div className="h-10 bg-slate-100 rounded animate-pulse w-64" />
        {[1, 2, 3, 4].map(i => (
          <div key={i} className="h-32 bg-slate-100 rounded-xl animate-pulse" />
        ))}
      </div>
    )
  }

  if (isError || !encounter) {
    return (
      <div className="text-center py-16 text-slate-500">
        Encounter not found.{' '}
        <button onClick={() => navigate(-1)} className="text-blue-600 underline">Go back</button>
      </div>
    )
  }

  const isSigned = encounter.isSigned
  const disabled = isSigned

  // Build a type→value map from recorded vitals
  const vitalMap: Record<string, string> = {}
  for (const v of encounter.vitals ?? []) {
    vitalMap[v.type] = String(v.value)
  }

  const SOAP_FIELDS: { key: keyof typeof narrative; label: string; placeholder: string; rows: number }[] = [
    { key: 'chiefComplaint',      label: 'Chief Complaint',                rows: 2, placeholder: 'Patient presents with…' },
    { key: 'hpi',                 label: 'History of Present Illness',      rows: 4, placeholder: 'Detailed history…' },
    { key: 'assessment',          label: 'Assessment',                      rows: 3, placeholder: 'Clinical assessment and differential…' },
    { key: 'plan',                label: 'Plan',                            rows: 3, placeholder: 'Treatment plan and follow-up…' },
  ]

  return (
    <div className="max-w-4xl mx-auto space-y-5">

      {/* Header */}
      <div className="flex items-center gap-3">
        <button onClick={() => navigate(-1)}
          className="text-slate-500 hover:text-slate-700 p-1.5 rounded-lg hover:bg-slate-100">
          <ArrowLeft size={18} />
        </button>
        <div className="flex-1">
          <div className="flex items-center gap-3">
            <h1 className="text-xl font-semibold text-slate-900">Clinical Encounter</h1>
            <Badge variant={isSigned ? 'green' : 'yellow'}>{encounter.status}</Badge>
          </div>
          <p className="text-sm text-slate-500 mt-0.5">
            {fmtDate(encounter.encounterDate)} · {encounter.type}
          </p>
        </div>
        {!isSigned && (
          <div className="flex gap-2">
            {narrativeDirty && (
              <Button variant="outline" size="sm" leftIcon={<Save size={14} />}
                loading={saveNarrative.isPending}
                onClick={() => saveNarrative.mutate()}>
                Save draft
              </Button>
            )}
            <Button size="sm" leftIcon={<CheckCircle size={14} />}
              loading={signEncounter.isPending}
              onClick={() => {
                if (narrativeDirty) saveNarrative.mutate()
                signEncounter.mutate()
              }}>
              Sign encounter
            </Button>
          </div>
        )}
        {isSigned && (
          <Button variant="outline" size="sm"
            loading={amendEncounter.isPending}
            onClick={() => amendEncounter.mutate()}>
            Create amendment
          </Button>
        )}
      </div>

      {/* Signed banner */}
      {isSigned && encounter.signedAt && (
        <div className="flex items-center gap-2 p-3 bg-green-50 border border-green-200 rounded-lg">
          <CheckCircle size={16} className="text-green-500 shrink-0" />
          <span className="text-sm text-green-700">
            Signed on {fmtDate(encounter.signedAt)}. Use <strong>Create amendment</strong> to make corrections.
          </span>
        </div>
      )}

      {serverError && (
        <div className="p-3 bg-red-50 border border-red-200 text-red-700 text-sm rounded-lg flex justify-between">
          <span>{serverError}</span>
          <button className="underline ml-2" onClick={() => setServerError(null)}>Dismiss</button>
        </div>
      )}

      {/* Vitals */}
      <Card>
        <CardHeader title="Vital Signs"
          action={
            !disabled && Object.values(localVitals).some(v => v.trim()) ? (
              <Button size="sm" loading={addVital.isPending} onClick={saveVitals}>
                Save vitals
              </Button>
            ) : undefined
          }
        />
        <div className="grid grid-cols-2 md:grid-cols-3 gap-3">
          {VITAL_FIELDS.map(v => {
            const recorded = vitalMap[v.type]
            return (
              <div key={v.type} className="bg-slate-50 rounded-lg p-3">
                <div className="text-xs text-slate-500 mb-1">{v.label}</div>
                {disabled || recorded ? (
                  <div className="text-base font-semibold text-slate-900">
                    {recorded ?? '—'}
                    {recorded && <span className="text-xs font-normal text-slate-400 ml-1">{v.unit}</span>}
                  </div>
                ) : (
                  <div className="flex items-center gap-1.5">
                    <input
                      className="flex-1 bg-white border border-slate-200 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-blue-500"
                      placeholder={v.placeholder}
                      value={localVitals[v.type] ?? ''}
                      onChange={e => setLocalVitals(prev => ({ ...prev, [v.type]: e.target.value }))}
                    />
                    <span className="text-xs text-slate-400 shrink-0">{v.unit}</span>
                  </div>
                )}
              </div>
            )
          })}
        </div>
      </Card>

      {/* SOAP sections */}
      {SOAP_FIELDS.map(({ key, label, placeholder, rows }) => (
        <Card key={key}>
          <CardHeader title={label} />
          <textarea
            rows={rows}
            disabled={disabled}
            className="block w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm text-slate-900 focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none disabled:bg-slate-50 disabled:text-slate-600"
            placeholder={disabled ? '' : placeholder}
            value={narrative[key] ?? ''}
            onChange={e => {
              setNarrative(prev => ({ ...prev, [key]: e.target.value }))
              setNarrativeDirty(true)
            }}
          />
        </Card>
      ))}

      {/* Diagnoses */}
      <Card>
        <CardHeader title="Diagnoses"
          action={
            !disabled ? (
              <Button variant="outline" size="sm" leftIcon={<Plus size={14} />}
                onClick={() => setShowDiagForm(d => !d)}>
                Add diagnosis
              </Button>
            ) : undefined
          }
        />

        {showDiagForm && (
          <div className="mb-4 p-3 bg-slate-50 rounded-lg flex gap-2 items-end flex-wrap">
            <div className="w-28">
              <label className="text-xs text-slate-500 block mb-1">ICD-10</label>
              <input
                className="w-full border border-slate-300 rounded px-2 py-1.5 text-sm uppercase focus:outline-none focus:ring-1 focus:ring-blue-500"
                placeholder="J06.9"
                value={newDiag.icd10Code}
                onChange={e => setNewDiag(d => ({ ...d, icd10Code: e.target.value.toUpperCase() }))}
              />
            </div>
            <div className="flex-1 min-w-[180px]">
              <label className="text-xs text-slate-500 block mb-1">Description</label>
              <input
                className="w-full border border-slate-300 rounded px-2 py-1.5 text-sm focus:outline-none focus:ring-1 focus:ring-blue-500"
                placeholder="Acute upper respiratory infection"
                value={newDiag.description}
                onChange={e => setNewDiag(d => ({ ...d, description: e.target.value }))}
              />
            </div>
            <Button size="sm"
              loading={addDiagnosis.isPending}
              disabled={!newDiag.icd10Code || !newDiag.description}
              onClick={() => addDiagnosis.mutate()}>
              Add
            </Button>
          </div>
        )}

        {(encounter.diagnoses ?? []).length === 0 && (
          <p className="text-sm text-slate-400">No diagnoses recorded.</p>
        )}

        <div className="space-y-2">
          {(encounter.diagnoses ?? []).map(diag => (
            <div key={diag.id}
              className="flex items-center justify-between p-3 bg-slate-50 rounded-lg">
              <div>
                <span className="font-mono text-xs text-blue-600 mr-2">{diag.icd10Code}</span>
                <span className="text-sm text-slate-900">{diag.description}</span>
                {diag.notes && <div className="text-xs text-slate-500 mt-0.5">{diag.notes}</div>}
              </div>
              <Badge variant={diag.role === 'Primary' ? 'blue' : 'gray'}>{diag.role}</Badge>
            </div>
          ))}
        </div>
      </Card>

      {/* Clinical notes (read-only list) */}
      {(encounter.notes ?? []).length > 0 && (
        <Card>
          <CardHeader title="Clinical Notes" />
          <div className="space-y-3">
            {encounter.notes.map(note => (
              <div key={note.id} className="border-l-2 border-blue-200 pl-3">
                <div className="text-xs text-slate-500 mb-1">{note.noteType} · {fmtDate(note.createdAt)}</div>
                <p className="text-sm text-slate-700 whitespace-pre-wrap">{note.content}</p>
              </div>
            ))}
          </div>
        </Card>
      )}

      {/* Treatment plans (read-only list) */}
      {(encounter.treatmentPlans ?? []).length > 0 && (
        <Card>
          <CardHeader title="Treatment Plans" />
          <div className="space-y-2">
            {encounter.treatmentPlans.map(tp => (
              <div key={tp.id} className="flex items-start gap-3 p-3 bg-slate-50 rounded-lg">
                <input type="checkbox" readOnly checked={tp.isCompleted} className="mt-0.5 accent-blue-600" />
                <span className={`text-sm ${tp.isCompleted ? 'line-through text-slate-400' : 'text-slate-700'}`}>
                  {tp.description}
                </span>
              </div>
            ))}
          </div>
        </Card>
      )}

    </div>
  )
}
