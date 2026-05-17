import { api } from './api'
import type {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  SecretQuestionOption,
  RecoveryQuestionResponse,
  ResetPasswordRequest
} from '@/core/models/auth'

export const authService = {
  async getSecretQuestions(): Promise<SecretQuestionOption[]> {
    const { data } = await api.get<SecretQuestionOption[]>('/auth/secret-questions')
    return data
  },

  async login(req: LoginRequest): Promise<AuthResponse> {
    const { data } = await api.post<AuthResponse>('/auth/login', req)
    return data
  },

  async register(req: RegisterRequest): Promise<AuthResponse> {
    const { data } = await api.post<AuthResponse>('/auth/register', req)
    return data
  },

  async getRecoveryQuestion(username: string): Promise<RecoveryQuestionResponse> {
    const { data } = await api.get<RecoveryQuestionResponse>(
      `/auth/recovery-question/${encodeURIComponent(username)}`
    )
    return data
  },

  async resetPassword(req: ResetPasswordRequest): Promise<void> {
    await api.post('/auth/reset-password', req)
  }
}
