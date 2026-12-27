import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface PrescriptionItemResponse {
  id: string
  medicationName: string
  genericName: string
  dosage: string
  route: string
  frequency: string
  durationValue: number
  durationUnit: string
  refillsAllowed: number
  refillsUsed: number
  refillsRemaining: number
  instructions: string | null
}

export interface PrescriptionSummary {
  id: string
  patientId: string
  providerId: string
  encounterId: string | null
  status: string
  itemCount: number
  issuedAt: string
  expiresAt: string | null
  createdAt: string
}

export interface PrescriptionDetail {
  id: string
  tenantId: string
  patientId: string
  providerId: string
  encounterId: string | null
  status: string
  notes: string | null
  issuedAt: string
  expiresAt: string | null
  items: PrescriptionItemResponse[]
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

export const prescriptionsApi = {
  listForPatient: (patientId: string, page = 1, pageSize = 20) =>
    api.get<PagedResult<PrescriptionSummary>>('/prescriptions', { params: { patientId, page, pageSize } })
      .then((r: AxiosResponse<PagedResult<PrescriptionSummary>>) => r.data),

  list: (params?: { patientId?: string; status?: string; page?: number; pageSize?: number }) =>
    api.get<PagedResult<PrescriptionSummary>>('/prescriptions', { params })
      .then((r: AxiosResponse<PagedResult<PrescriptionSummary>>) => r.data),

  getById: (id: string) =>
    api.get<PrescriptionDetail>(`/prescriptions/${id}`)
      .then((r: AxiosResponse<PrescriptionDetail>) => r.data),

  create: (data: {
    patientId: string
    encounterId?: string
    notes?: string
    items: {
      medicationName: string
      genericName: string
      dosage: string
      route: string
      frequency: string
      durationValue: number
      durationUnit: string
      refillsAllowed: number
      instructions?: string
    }[]
  }) =>
    api.post<PrescriptionDetail>('/prescriptions', data)
      .then((r: AxiosResponse<PrescriptionDetail>) => r.data),

  activate: (id: string) =>
    api.post<PrescriptionDetail>(`/prescriptions/${id}/activate`)
      .then((r: AxiosResponse<PrescriptionDetail>) => r.data),

  cancel: (id: string, reason?: string) =>
    api.post(`/prescriptions/${id}/cancel`, { reason })
      .then((r: AxiosResponse) => r.data),

  useRefill: (id: string, itemId: string) =>
    api.post(`/prescriptions/${id}/items/${itemId}/refill`)
      .then((r: AxiosResponse) => r.data),
}
