export enum CollaboratorStatus {
  Active = 1,
  Inactive = 2
}

export interface CollaboratorResponse {
  id: number
  fullName: string
  role: string
  department: string
  status: CollaboratorStatus
}

export interface CreateCollaboratorRequest {
  fullName: string
  role: string
  department: string
}

export interface UpdateCollaboratorRequest {
  fullName: string
  role: string
  department: string
  status: CollaboratorStatus
}
