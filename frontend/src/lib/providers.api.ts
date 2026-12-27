import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface ProviderSummary {
  id: string
  fullName: string
  firstName: string
  lastName: string
  specialization: string | null
  type: string
  status: string
  npi: string | null
  departmentId: string
  createdAt: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export const providersApi = {
  list: (page = 1, pageSize = 50) =>
    api
      .get<PagedResult<ProviderSummary>>('/providers', { params: { page, pageSize } })
      .then((r: AxiosResponse<PagedResult<ProviderSummary>>) => r.data),

  getById: (id: string) =>
    api.get(`/providers/${id}`).then((r: AxiosResponse) => r.data),
}
