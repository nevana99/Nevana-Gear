export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest {
  name: string
  username: string
  secretQuestionId: number
  secretAnswer: string
  password: string
  confirmPassword: string
}

export interface AuthResponse {
  token: string
  name: string
  username: string
}

export interface SecretQuestionOption {
  id: number
  question: string
}

export interface RecoveryQuestionResponse {
  username: string
  secretQuestionId: number
  question: string
}

export interface ResetPasswordRequest {
  username: string
  secretAnswer: string
  newPassword: string
  confirmPassword: string
}
