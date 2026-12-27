import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface VitalResponse {
  id: string
  type: string
  value: number
  unit: string
  recordedById: string
  recordedAt: string
}

export interface DiagnosisResponse {
  id: string
  icd10Code: string
  description: string
  role: string
  status: string
  notes: string | null
}

export interface NoteResponse {
  id: string
  noteType: string
  content: string
  authorId: string
  createdAt: string
}

export interface TreatmentPlanResponse {
  id: string
  description: string
  authorId: string
  isCompleted: boolean
  createdAt: string
}

export interface EncounterSummary {
  id: string
  patientId: string
  providerId: string
  type: string
  status: string
  encounterDate: string
  chiefComplaint: string | null
  isSigned: boolean
  signedAt: string | null
  createdAt: string
}

export interface EncounterDetail {
  id: string
  tenantId: string
  patientId: string
  providerId: string
  appointmentId: string | null
  type: string
  status: string
  encounterDate: string
  chiefComplaint: string | null
  hpi: string | null
  reviewOfSystems: string | null
  physicalExamination: string | null
  assessment: string | null
  plan: string | null
  isSigned: boolean
  signedById: string | null
  signedAt: string | null
  amendedFromId: string | null
  vitals: VitalResponse[]
  diagnoses: DiagnosisResponse[]
  notes: NoteResponse[]
  treatmentPlans: TreatmentPlanResponse[]
  createdAt: string
  updatedAt: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export const encountersApi = {
  listForPatient: (patientId: string, page = 1, pageSize = 20) =>
    api.get<PagedResult<EncounterSummary>>(`/encounters/patient/${patientId}`, { params: { page, pageSize } })
      .then((r: AxiosResponse<PagedResult<EncounterSummary>>) => r.data),

  getById: (id: string) =>
    api.get<EncounterDetail>(`/encounters/${id}`)
      .then((r: AxiosResponse<EncounterDetail>) => r.data),

  create: (data: { patientId: string; providerId: string; type: string; encounterDate: string; appointmentId?: string }) =>
    api.post<EncounterDetail>('/encounters', data)
      .then((r: AxiosResponse<EncounterDetail>) => r.data),

  updateNarrative: (id: string, data: { chiefComplaint?: string; hpi?: string; reviewOfSystems?: string; physicalExamination?: string; assessment?: string; plan?: string }) =>
    api.put<EncounterDetail>(`/encounters/${id}/narrative`, data)
      .then((r: AxiosResponse<EncounterDetail>) => r.data),

  addVital: (id: string, data: { type: string; value: number; unit: string }) =>
    api.post<VitalResponse>(`/encounters/${id}/vitals`, data)
      .then((r: AxiosResponse<VitalResponse>) => r.data),

  addDiagnosis: (id: string, data: { icd10Code: string; description: string; role: string; status: string; notes?: string }) =>
    api.post<DiagnosisResponse>(`/encounters/${id}/diagnoses`, data)
      .then((r: AxiosResponse<DiagnosisResponse>) => r.data),

  addNote: (id: string, data: { noteType: string; content: string }) =>
    api.post<NoteResponse>(`/encounters/${id}/notes`, data)
      .then((r: AxiosResponse<NoteResponse>) => r.data),

  sign: (id: string) =>
    api.post<EncounterDetail>(`/encounters/${id}/sign`)
      .then((r: AxiosResponse<EncounterDetail>) => r.data),

  amend: (id: string, reason: string) =>
    api.post<EncounterDetail>(`/encounters/${id}/amend`, { reason })
      .then((r: AxiosResponse<EncounterDetail>) => r.data),
}
