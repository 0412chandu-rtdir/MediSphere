import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface NotificationDto {
  id: string
  recipientUserId: string
  type: string
  channel: string
  status: string
  title: string
  body: string
  actionUrl: string | null
  referenceId: string | null
  referenceType: string | null
  isRead: boolean
  readAt: string | null
  createdAt: string
}

export interface NotificationSummaryDto {
  totalUnread: number
  recent: NotificationDto[]
}

export interface NotificationPagedResult {
  items: NotificationDto[]
  page: number
  pageSize: number
  total: number
  totalPages: number
}

export const notificationsApi = {
  getSummary: () =>
    api.get<NotificationSummaryDto>('/notifications/summary')
      .then((r: AxiosResponse<NotificationSummaryDto>) => r.data),

  list: (params?: { unreadOnly?: boolean; page?: number; pageSize?: number }) =>
    api.get<NotificationPagedResult>('/notifications', { params })
      .then((r: AxiosResponse<NotificationPagedResult>) => r.data),

  markRead: (id: string) =>
    api.post(`/notifications/${id}/read`).then((r: AxiosResponse) => r.data),

  markAllRead: () =>
    api.post('/notifications/read-all').then((r: AxiosResponse) => r.data),
}
