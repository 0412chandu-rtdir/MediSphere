import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface LabTestCatalogDto {
  id: string
  code: string
  name: string
  description: string | null
  sampleType: string
  unit: string | null
  referenceMin: number | null
  referenceMax: number | null
  price: number
  isActive: boolean
}

export interface LabResultDto {
  id: string
  labOrderItemId: string
  status: string
  interpretation: string
  value: string | null
  numericValue: number | null
  unit: string | null
  referenceRange: string | null
  notes: string | null
  verifiedByProviderId: string | null
  verifiedAt: string | null
  reportedAt: string | null
}

export interface LabOrderItemDto {
  id: string
  testCatalogId: string
  testCode: string
  testName: string
  price: number
  result: LabResultDto | null
}

export interface LabOrderSummary {
  id: string
  patientId: string
  patientName: string
  providerId: string
  providerName: string
  orderNumber: string
  status: string
  priority: string
  orderedAt: string
  collectedAt: string | null
  completedAt: string | null
  itemCount: number
}

export interface LabOrderDetail extends LabOrderSummary {
  tenantId: string
  patientMrn: string
  encounterId: string | null
  notes: string | null
  cancelledAt: string | null
  cancellationReason: string | null
  items: LabOrderItemDto[]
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

export const labApi = {
  getCatalog: () =>
    api.get<LabTestCatalogDto[]>('/laboratory/catalog').then((r: AxiosResponse<LabTestCatalogDto[]>) => r.data),

  listOrders: (params?: { patientId?: string; status?: string; page?: number; pageSize?: number }) =>
    api.get<PagedResult<LabOrderSummary>>('/laboratory/orders', { params })
      .then((r: AxiosResponse<PagedResult<LabOrderSummary>>) => r.data),

  getOrder: (id: string) =>
    api.get<LabOrderDetail>(`/laboratory/orders/${id}`).then((r: AxiosResponse<LabOrderDetail>) => r.data),

  placeOrder: (data: { patientId: string; providerId: string; priority: string; encounterId?: string; notes?: string; testCatalogIds: string[] }) =>
    api.post<LabOrderDetail>('/laboratory/orders', data).then((r: AxiosResponse<LabOrderDetail>) => r.data),

  collectSample: (id: string) => api.post(`/laboratory/orders/${id}/collect`).then((r: AxiosResponse) => r.data),
  startProcessing: (id: string) => api.post(`/laboratory/orders/${id}/process`).then((r: AxiosResponse) => r.data),
  completeOrder: (id: string) => api.post(`/laboratory/orders/${id}/complete`).then((r: AxiosResponse) => r.data),
  cancelOrder: (id: string, reason: string) => api.post(`/laboratory/orders/${id}/cancel`, { reason }).then((r: AxiosResponse) => r.data),

  recordResult: (data: { labOrderItemId: string; value: string; unit?: string; referenceRange?: string; interpretation: string; notes?: string }) =>
    api.post<LabResultDto>('/laboratory/results', data).then((r: AxiosResponse<LabResultDto>) => r.data),

  verifyResult: (id: string) =>
    api.post<LabResultDto>(`/laboratory/results/${id}/verify`).then((r: AxiosResponse<LabResultDto>) => r.data),
}
