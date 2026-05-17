import { ToolStatus } from '@/core/models/tool'
import { CollaboratorStatus } from '@/core/models/collaborator'

export const TOOL_STATUS_LABELS: Record<ToolStatus, string> = {
  [ToolStatus.Available]: 'Disponível',
  [ToolStatus.Borrowed]: 'Em Uso',
  [ToolStatus.Lost]: 'Perdida',
  [ToolStatus.Inactive]: 'Inativa'
}

export const COLLABORATOR_STATUS_LABELS: Record<CollaboratorStatus, string> = {
  [CollaboratorStatus.Active]: 'Ativo',
  [CollaboratorStatus.Inactive]: 'Inativo'
}

export const MOVEMENT_TYPE_LABELS: Record<number, string> = {
  1: 'Retirada',
  2: 'Devolução',
  3: 'Perda'
}

export const MOVEMENT_TYPE_COLORS: Record<number, string> = {
  1: 'bg-amber-100 text-amber-700',
  2: 'bg-emerald-100 text-emerald-700',
  3: 'bg-red-100 text-red-700'
}

export function formatDateTime(value: string | Date): string {
  const date = typeof value === 'string' ? new Date(value) : value
  return new Intl.DateTimeFormat('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(date)
}

export function formatDate(value: string | Date): string {
  const date = typeof value === 'string' ? new Date(value) : value
  return new Intl.DateTimeFormat('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  }).format(date)
}

export function extractApiError(error: unknown, fallback = 'Ocorreu um erro inesperado.'): string {
  if (
    error &&
    typeof error === 'object' &&
    'response' in error &&
    error.response &&
    typeof error.response === 'object' &&
    'data' in error.response
  ) {
    const data = (error.response as { data?: { message?: string } }).data
    if (data?.message) return data.message
  }
  return fallback
}
