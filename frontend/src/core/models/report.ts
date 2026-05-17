import type { ToolStatus } from './tool'

export interface InventoryReportRow {
  id: number
  name: string
  brand: string
  serialNumber: string
  status: ToolStatus
  storageLocationCode: string
  lastBorrowedByCollaboratorName: string | null
}

export interface MovementReportRow {
  id: number
  toolName: string
  toolSerialNumber: string
  collaboratorName: string
  type: number
  occurredAt: string
  notes: string | null
}
