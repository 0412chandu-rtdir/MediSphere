import { api } from './api'
import type { AxiosResponse } from 'axios'

export interface InvoiceItemDto {
  id: string
  description: string
  cptCode: string | null
  unitPrice: number
  quantity: number
  lineTotal: number
}

export interface PaymentDto {
  id: string
  invoiceId: string
  amount: number
  method: string
  reference: string | null
  paidAt: string
}

export interface InvoiceSummary {
  id: string
  patientId: string
  patientName: string
  invoiceNumber: string
  status: string
  totalAmount: number
  paidAmount: number
  balanceDue: number
  issuedAt: string
  dueDate: string
}

export interface InvoiceDetail extends InvoiceSummary {
  tenantId: string
  encounterId: string | null
  appointmentId: string | null
  subTotal: number
  taxAmount: number
  discountAmount: number
  paidAt: string | null
  notes: string | null
  items: InvoiceItemDto[]
  payments: PaymentDto[]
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

export const billingApi = {
  listInvoices: (params?: { patientId?: string; status?: string; page?: number; pageSize?: number }) =>
    api.get<PagedResult<InvoiceSummary>>('/billing/invoices', { params })
      .then((r: AxiosResponse<PagedResult<InvoiceSummary>>) => r.data),

  getInvoice: (id: string) =>
    api.get<InvoiceDetail>(`/billing/invoices/${id}`).then((r: AxiosResponse<InvoiceDetail>) => r.data),

  createInvoice: (data: { patientId: string; encounterId?: string; appointmentId?: string; dueDays: number; notes?: string; items: { description: string; cptCode?: string; unitPrice: number; quantity: number }[] }) =>
    api.post<InvoiceDetail>('/billing/invoices', data).then((r: AxiosResponse<InvoiceDetail>) => r.data),

  issueInvoice: (id: string) =>
    api.post<InvoiceDetail>(`/billing/invoices/${id}/issue`).then((r: AxiosResponse<InvoiceDetail>) => r.data),

  recordPayment: (id: string, amount: number, method: string, reference?: string) =>
    api.post<InvoiceDetail>(`/billing/invoices/${id}/payments`, { amount, method, reference })
      .then((r: AxiosResponse<InvoiceDetail>) => r.data),

  cancelInvoice: (id: string, reason?: string) =>
    api.post(`/billing/invoices/${id}/cancel`, { reason }).then((r: AxiosResponse) => r.data),

  getPatientInsurance: (patientId: string) =>
    api.get(`/billing/insurance/${patientId}`).then((r: AxiosResponse) => r.data),
}
