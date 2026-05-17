import { api } from './api'
import type {
  CollaboratorResponse,
  CreateCollaboratorRequest,
  UpdateCollaboratorRequest
} from '@/core/models/collaborator'

export const collaboratorService = {
  async getAll(): Promise<CollaboratorResponse[]> {
    const { data } = await api.get<CollaboratorResponse[]>('/collaborators')
    return data
  },

  async getById(id: number): Promise<CollaboratorResponse> {
    const { data } = await api.get<CollaboratorResponse>(`/collaborators/${id}`)
    return data
  },

  async create(req: CreateCollaboratorRequest): Promise<CollaboratorResponse> {
    const { data } = await api.post<CollaboratorResponse>('/collaborators', req)
    return data
  },

  async update(id: number, req: UpdateCollaboratorRequest): Promise<void> {
    await api.put(`/collaborators/${id}`, req)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/collaborators/${id}`)
  }
}
