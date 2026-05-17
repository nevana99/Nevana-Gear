import { api } from './api'
import type { InventoryReportRow, MovementReportRow } from '@/core/models/report'

export const reportService = {
  async getInventory(): Promise<InventoryReportRow[]> {
    const { data } = await api.get<InventoryReportRow[]>('/reports/inventory')
    return data
  },

  async exportInventory(): Promise<Blob> {
    const { data } = await api.get<Blob>('/reports/inventory/export', { responseType: 'blob' })
    return data
  },

  async getMovements(startDate: string, endDate: string): Promise<MovementReportRow[]> {
    const { data } = await api.get<MovementReportRow[]>('/reports/movements', {
      params: { startDate, endDate }
    })
    return data
  },

  async exportMovements(startDate: string, endDate: string): Promise<Blob> {
    const { data } = await api.get<Blob>('/reports/movements/export', {
      params: { startDate, endDate },
      responseType: 'blob'
    })
    return data
  }
}
