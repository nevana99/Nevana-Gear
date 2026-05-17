import { api } from './api'
import type { DashboardStatsResponse } from '@/core/models/dashboard'

export const dashboardService = {
  async getStats(): Promise<DashboardStatsResponse> {
    const { data } = await api.get<DashboardStatsResponse>('/dashboard/stats')
    return data
  }
}
