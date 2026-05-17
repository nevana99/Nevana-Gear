export enum ToolStatus {
  Available = 1,
  Borrowed = 2,
  Lost = 3,
  Inactive = 4
}

export interface ToolResponse {
  id: number
  name: string
  brand: string
  serialNumber: string
  status: ToolStatus
  storageLocationId: number
  storageLocationCode: string
  lastBorrowedByCollaboratorId: number | null
  lastBorrowedByCollaboratorName: string | null
}

export interface CreateToolRequest {
  name: string
  brand: string
  serialNumber: string
  storageLocationId: number
}

export interface UpdateToolRequest {
  name: string
  brand: string
  serialNumber: string
  storageLocationId: number
  status: ToolStatus
}

export interface CheckoutToolRequest {
  collaboratorId: number
  notes?: string
}

export interface ReturnToolRequest {
  collaboratorId: number
  notes?: string
}

export interface MarkToolLostRequest {
  notes?: string
}

export interface ToolFilter {
  search?: string
  status?: ToolStatus | ''
  storageLocationId?: number | ''
}
