export interface StorageLocationResponse {
  id: number
  code: string
  description: string | null
  isActive: boolean
}

export interface CreateStorageLocationRequest {
  code: string
  description?: string
}

export interface UpdateStorageLocationRequest {
  code: string
  description?: string
  isActive: boolean
}
