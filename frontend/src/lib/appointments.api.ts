import { api } from './api'
import type { AxiosResponse } from 'axios'

// ── Types ────────────────────────────────────────────────────────────────────

export interface AppointmentSummary {
  id: string
  patientId: string
  patientName: string
  providerId: string
  providerName: string
  scheduledStart: string   // ISO datetime
  scheduledEnd: string
  type: string
  status: string
  chiefComplaint: string | null
  createdAt: string
}

export interface AppointmentDetail extends AppointmentSummary {
  tenantId: string
  patientMrn: string
  providerSpecialization: string | null
  locationId: string
  notes: string | null
  checkedInAt: string | null
  cancellationReason: string | null
  cancellationNote: string | null
  cancelledAt: string | null
  updatedAt: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export interface BookAppointmentRequest {
  patientId: string
  providerId: string
  locationId: string
  scheduledStart: string    // ISO datetime
  scheduledEnd: string
  type: string
  chiefComplaint?: string
}

// ── API calls ────────────────────────────────────────────────────────────────

export const appointmentsApi = {
  list: (params?: {
    patientId?: string
    providerId?: string
    from?: string
    to?: string
    status?: string
    page?: number
    pageSize?: number
  }) =>
    api
      .get<PagedResult<AppointmentSummary>>('/appointments', { params })
      .then((r: AxiosResponse<PagedResult<AppointmentSummary>>) => r.data),

  getById: (id: string) =>
    api.get<AppointmentDetail>(`/appointments/${id}`).then((r: AxiosResponse<AppointmentDetail>) => r.data),

  book: (data: BookAppointmentRequest) =>
    api.post<AppointmentDetail>('/appointments', data).then((r: AxiosResponse<AppointmentDetail>) => r.data),

  checkIn: (id: string) =>
    api.post(`/appointments/${id}/check-in`).then((r: AxiosResponse) => r.data),

  complete: (id: string) =>
    api.post(`/appointments/${id}/complete`).then((r: AxiosResponse) => r.data),

  cancel: (id: string, reason: string, note?: string) =>
    api.post(`/appointments/${id}/cancel`, { reason, note }).then((r: AxiosResponse) => r.data),

  reschedule: (id: string, newStart: string, newEnd: string) =>
    api.post(`/appointments/${id}/reschedule`, { newStart, newEnd }).then((r: AxiosResponse) => r.data),

  markNoShow: (id: string) =>
    api.post(`/appointments/${id}/no-show`).then((r: AxiosResponse) => r.data),
}
