import { api } from './api'
import type {
  StorageLocationResponse,
  CreateStorageLocationRequest,
  UpdateStorageLocationRequest
} from '@/core/models/storage-location'

export const storageLocationService = {
  async getAll(): Promise<StorageLocationResponse[]> {
    const { data } = await api.get<StorageLocationResponse[]>('/storage-locations')
    return data
  },

  async create(req: CreateStorageLocationRequest): Promise<StorageLocationResponse> {
    const { data } = await api.post<StorageLocationResponse>('/storage-locations', req)
    return data
  },

  async update(id: number, req: UpdateStorageLocationRequest): Promise<void> {
    await api.put(`/storage-locations/${id}`, req)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/storage-locations/${id}`)
  }
}
