import axios from 'axios'
import { env } from '@/core/config/environment'
import { getToken, clearToken } from '@/core/shared/auth'
import { router } from '@/router'

export const api = axios.create({
  baseURL: env.apiBaseUrl,
  headers: { 'Content-Type': 'application/json' }
})

api.interceptors.request.use((config) => {
  const token = getToken()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

api.interceptors.response.use(
  (res) => res,
  (error: unknown) => {
    if (
      error &&
      typeof error === 'object' &&
      'response' in error &&
      (error as { response?: { status?: number } }).response?.status === 401
    ) {
      clearToken()
      router.push({ name: 'login' })
    }
    return Promise.reject(error)
  }
)
