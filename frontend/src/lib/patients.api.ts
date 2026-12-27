import { api } from './api'
import type { AxiosResponse } from 'axios'

// ── Types ────────────────────────────────────────────────────────────────────

export interface PatientSummary {
  id: string
  mrn: string
  fullName: string
  firstName: string
  lastName: string
  dateOfBirth: string   // ISO date string
  age: number
  gender: string
  status: string
  email: string | null
  phone: string | null
  createdAt: string
}

export interface AllergyResponse {
  id: string
  substance: string
  type: string
  severity: string
  reaction: string | null
  isActive: boolean
}

export interface ContactResponse {
  id: string
  name: string
  relationship: string
  phone: string | null
  email: string | null
  isPrimary: boolean
}

export interface PatientDetail {
  id: string
  mrn: string
  firstName: string
  lastName: string
  middleName: string | null
  fullName: string
  dateOfBirth: string
  age: number
  gender: string
  bloodType: string
  maritalStatus: string
  status: string
  email: string | null
  phone: string | null
  addressLine1: string | null
  addressLine2: string | null
  city: string | null
  state: string | null
  zipCode: string | null
  allergies: AllergyResponse[]
  contacts: ContactResponse[]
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

export interface RegisterPatientRequest {
  firstName: string
  lastName: string
  middleName?: string
  dateOfBirth: string   // 'YYYY-MM-DD'
  gender: string
  email?: string
  phone?: string
  addressLine1?: string
  addressLine2?: string
  city?: string
  state?: string
  zipCode?: string
  bloodType?: string
  maritalStatus?: string
}

// ── API calls ────────────────────────────────────────────────────────────────

export const patientsApi = {
  search: (q?: string, page = 1, pageSize = 20) =>
    api
      .get<PagedResult<PatientSummary>>('/patients', { params: { q, page, pageSize } })
      .then((r: AxiosResponse<PagedResult<PatientSummary>>) => r.data),

  getById: (id: string) =>
    api.get<PatientDetail>(`/patients/${id}`).then((r: AxiosResponse<PatientDetail>) => r.data),

  register: (data: RegisterPatientRequest) =>
    api.post<PatientDetail>('/patients', data).then((r: AxiosResponse<PatientDetail>) => r.data),

  update: (id: string, data: Partial<RegisterPatientRequest>) =>
    api.put<PatientDetail>(`/patients/${id}`, data).then((r: AxiosResponse<PatientDetail>) => r.data),

  addAllergy: (id: string, data: { substance: string; type: string; severity: string; reaction?: string }) =>
    api.post(`/patients/${id}/allergies`, data).then((r: AxiosResponse) => r.data),

  addContact: (id: string, data: { name: string; relationship: string; phone?: string; email?: string; isPrimary: boolean }) =>
    api.post(`/patients/${id}/contacts`, data).then((r: AxiosResponse) => r.data),
}
