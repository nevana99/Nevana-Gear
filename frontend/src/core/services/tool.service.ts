import { api } from './api'
import type {
  ToolResponse,
  CreateToolRequest,
  UpdateToolRequest,
  CheckoutToolRequest,
  ReturnToolRequest,
  MarkToolLostRequest,
  ToolFilter
} from '@/core/models/tool'

export const toolService = {
  async search(filter?: ToolFilter): Promise<ToolResponse[]> {
    const params: Record<string, unknown> = {}
    if (filter?.search) params.search = filter.search
    if (filter?.status) params.status = filter.status
    if (filter?.storageLocationId) params.storageLocationId = filter.storageLocationId
    const { data } = await api.get<ToolResponse[]>('/tools', { params })
    return data
  },

  async create(req: CreateToolRequest): Promise<ToolResponse> {
    const { data } = await api.post<ToolResponse>('/tools', req)
    return data
  },

  async update(id: number, req: UpdateToolRequest): Promise<void> {
    await api.put(`/tools/${id}`, req)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/tools/${id}`)
  },

  async checkout(id: number, req: CheckoutToolRequest): Promise<void> {
    await api.post(`/tools/${id}/checkout`, req)
  },

  async returnTool(id: number, req: ReturnToolRequest): Promise<void> {
    await api.post(`/tools/${id}/return`, req)
  },

  async markLost(id: number, req: MarkToolLostRequest): Promise<void> {
    await api.post(`/tools/${id}/lost`, req)
  }
}
