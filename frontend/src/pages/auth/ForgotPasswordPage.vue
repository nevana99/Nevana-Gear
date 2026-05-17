<template>
  <div class="min-h-screen bg-slate-50 flex items-center justify-center p-6">
    <div class="w-full max-w-md">
      <!-- Logo -->
      <div class="flex items-center gap-2 justify-center mb-8">
        <div class="w-9 h-9 rounded-xl bg-indigo-600 flex items-center justify-center shadow-lg shadow-indigo-200">
          <WrenchScrewdriverIcon class="w-5 h-5 text-white" />
        </div>
        <span class="text-slate-900 font-bold text-xl">Nevana Gear</span>
      </div>

      <div class="bg-white rounded-2xl shadow-sm border border-slate-100 p-8">
        <!-- Step indicator -->
        <div class="flex items-center gap-2 mb-6">
          <div
            v-for="i in 2"
            :key="i"
            class="h-1.5 rounded-full flex-1 transition-colors duration-300"
            :class="step >= i ? 'bg-indigo-600' : 'bg-slate-200'"
          />
        </div>

        <!-- STEP 1: Enter username -->
        <template v-if="step === 1">
          <h1 class="text-xl font-bold text-slate-900">Recuperar senha</h1>
          <p class="mt-1 text-sm text-slate-500">Informe seu usuário para continuar</p>

          <form @submit.prevent="handleStep1" class="mt-6 space-y-4" novalidate>
            <div>
              <label for="username" class="block text-sm font-medium text-slate-700 mb-1.5">
                Usuário
              </label>
              <div class="relative">
                <UserIcon class="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                <input
                  id="username"
                  v-model="username"
                  type="text"
                  autocomplete="username"
                  placeholder="seu.usuario"
                  required
                  class="input-field pl-9"
                />
              </div>
            </div>
            <button
              type="submit"
              :disabled="loading"
              class="w-full flex items-center justify-center gap-2 py-2.5 bg-indigo-600 hover:bg-indigo-700 disabled:opacity-60 text-white text-sm font-semibold rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2 min-h-10.5"
            >
              <AppSpinner v-if="loading" size="sm" />
              <span>{{ loading ? 'Buscando...' : 'Continuar' }}</span>
            </button>
          </form>
        </template>

        <!-- STEP 2: Answer question + new password -->
        <template v-else>
          <h1 class="text-xl font-bold text-slate-900">Nova senha</h1>
          <p class="mt-1 text-sm text-slate-500">Responda à pergunta secreta e defina sua nova senha</p>

          <div class="mt-4 p-3 bg-indigo-50 rounded-lg border border-indigo-100">
            <p class="text-xs font-medium text-indigo-600 uppercase tracking-wide mb-1">Pergunta secreta</p>
            <p class="text-sm text-slate-700">{{ recoveryQuestion?.question }}</p>
          </div>

          <form @submit.prevent="handleStep2" class="mt-4 space-y-4" novalidate>
            <div>
              <label for="secretAnswer" class="block text-sm font-medium text-slate-700 mb-1.5">
                Resposta
              </label>
              <input
                id="secretAnswer"
                v-model="form.secretAnswer"
                type="text"
                placeholder="Sua resposta"
                required
                class="input-field"
              />
            </div>

            <div>
              <label for="newPassword" class="block text-sm font-medium text-slate-700 mb-1.5">
                Nova senha <span class="text-slate-400 font-normal">(mín. 8 caracteres)</span>
              </label>
              <div class="relative">
                <input
                  id="newPassword"
                  v-model="form.newPassword"
                  :type="showPassword ? 'text' : 'password'"
                  autocomplete="new-password"
                  placeholder="••••••••"
                  required
                  class="input-field pr-10"
                />
                <button
                  type="button"
                  @click="showPassword = !showPassword"
                  class="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600 transition-colors"
                  :aria-label="showPassword ? 'Ocultar senha' : 'Mostrar senha'"
                >
                  <EyeSlashIcon v-if="showPassword" class="w-4 h-4" />
                  <EyeIcon v-else class="w-4 h-4" />
                </button>
              </div>
            </div>

            <div>
              <label for="confirmPassword" class="block text-sm font-medium text-slate-700 mb-1.5">
                Confirmar nova senha
              </label>
              <input
                id="confirmPassword"
                v-model="form.confirmPassword"
                :type="showPassword ? 'text' : 'password'"
                autocomplete="new-password"
                placeholder="••••••••"
                required
                class="input-field"
              />
            </div>

            <div class="flex gap-3 pt-1">
              <button
                type="button"
                @click="step = 1"
                class="flex-1 py-2.5 text-sm font-medium text-slate-700 bg-slate-100 hover:bg-slate-200 rounded-lg transition-colors"
              >
                Voltar
              </button>
              <button
                type="submit"
                :disabled="loading"
                class="flex-1 flex items-center justify-center gap-2 py-2.5 bg-indigo-600 hover:bg-indigo-700 disabled:opacity-60 text-white text-sm font-semibold rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2 min-h-10.5"
              >
                <AppSpinner v-if="loading" size="sm" />
                <span>{{ loading ? 'Salvando...' : 'Redefinir senha' }}</span>
              </button>
            </div>
          </form>
        </template>
      </div>

      <p class="mt-4 text-center text-sm text-slate-500">
        Lembrou a senha?
        <RouterLink to="/login" class="text-indigo-600 hover:text-indigo-800 font-semibold transition-colors">
          Entrar
        </RouterLink>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { WrenchScrewdriverIcon, UserIcon, EyeIcon, EyeSlashIcon } from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import { authService } from '@/core/services/auth.service'
import type { RecoveryQuestionResponse } from '@/core/models/auth'
import { useToast } from '@/core/shared/useToast'
import { extractApiError } from '@/core/shared/formatters'

const router = useRouter()
const { success, error } = useToast()

const step = ref(1)
const loading = ref(false)
const showPassword = ref(false)
const username = ref('')
const recoveryQuestion = ref<RecoveryQuestionResponse | null>(null)

const form = reactive({
  secretAnswer: '',
  newPassword: '',
  confirmPassword: ''
})

async function handleStep1() {
  if (!username.value.trim()) return
  loading.value = true
  try {
    recoveryQuestion.value = await authService.getRecoveryQuestion(username.value.trim())
    step.value = 2
  } catch (err) {
    error(extractApiError(err, 'Usuário não encontrado.'))
  } finally {
    loading.value = false
  }
}

async function handleStep2() {
  if (!form.secretAnswer.trim() || !form.newPassword || !form.confirmPassword) {
    error('Preencha todos os campos.')
    return
  }
  if (form.newPassword.length < 8) {
    error('A nova senha deve ter pelo menos 8 caracteres.')
    return
  }
  if (form.newPassword !== form.confirmPassword) {
    error('As senhas não conferem.')
    return
  }

  loading.value = true
  try {
    await authService.resetPassword({
      username: username.value.trim(),
      secretAnswer: form.secretAnswer.trim(),
      newPassword: form.newPassword,
      confirmPassword: form.confirmPassword
    })
    success('Senha redefinida com sucesso! Faça login.')
    router.push({ name: 'login' })
  } catch (err) {
    error(extractApiError(err))
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@reference "tailwindcss";
.input-field {
  @apply w-full px-3 py-2.5 text-sm border border-slate-300 rounded-lg bg-white text-slate-900 placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition-shadow;
}
</style>
