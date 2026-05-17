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
        <h1 class="text-xl font-bold text-slate-900">Criar conta</h1>
        <p class="mt-1 text-sm text-slate-500">Preencha os dados abaixo para se cadastrar</p>

        <form @submit.prevent="handleRegister" class="mt-6 space-y-4" novalidate>
          <!-- Name -->
          <div>
            <label for="name" class="block text-sm font-medium text-slate-700 mb-1.5">
              Nome completo
            </label>
            <input
              id="name"
              v-model="form.name"
              type="text"
              autocomplete="name"
              placeholder="João da Silva"
              required
              class="input-field"
            />
          </div>

          <!-- Username -->
          <div>
            <label for="username" class="block text-sm font-medium text-slate-700 mb-1.5">
              Usuário
            </label>
            <input
              id="username"
              v-model="form.username"
              type="text"
              autocomplete="username"
              placeholder="joao.silva"
              required
              class="input-field"
            />
          </div>

          <!-- Secret Question -->
          <div>
            <label for="secretQuestion" class="block text-sm font-medium text-slate-700 mb-1.5">
              Pergunta secreta
            </label>
            <div class="relative">
              <select
                id="secretQuestion"
                v-model="form.secretQuestionId"
                required
                class="input-field appearance-none pr-10"
                :disabled="loadingQuestions"
              >
                <option value="" disabled>Selecione uma pergunta</option>
                <option v-for="q in questions" :key="q.id" :value="q.id">
                  {{ q.question }}
                </option>
              </select>
              <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400 pointer-events-none" />
            </div>
          </div>

          <!-- Secret Answer -->
          <div>
            <label for="secretAnswer" class="block text-sm font-medium text-slate-700 mb-1.5">
              Resposta secreta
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

          <!-- Password -->
          <div>
            <label for="password" class="block text-sm font-medium text-slate-700 mb-1.5">
              Senha <span class="text-slate-400 font-normal">(mín. 8 caracteres)</span>
            </label>
            <div class="relative">
              <input
                id="password"
                v-model="form.password"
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

          <!-- Confirm Password -->
          <div>
            <label for="confirmPassword" class="block text-sm font-medium text-slate-700 mb-1.5">
              Confirmar senha
            </label>
            <div class="relative">
              <input
                id="confirmPassword"
                v-model="form.confirmPassword"
                :type="showPassword ? 'text' : 'password'"
                autocomplete="new-password"
                placeholder="••••••••"
                required
                class="input-field pr-10"
              />
            </div>
          </div>

          <button
            type="submit"
            :disabled="loading"
            class="w-full flex items-center justify-center gap-2 py-2.5 px-4 bg-indigo-600 hover:bg-indigo-700 disabled:opacity-60 disabled:cursor-not-allowed text-white text-sm font-semibold rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2 min-h-10.5 mt-2"
          >
            <AppSpinner v-if="loading" size="sm" />
            <span>{{ loading ? 'Cadastrando...' : 'Criar conta' }}</span>
          </button>
        </form>
      </div>

      <p class="mt-4 text-center text-sm text-slate-500">
        Já tem conta?
        <RouterLink to="/login" class="text-indigo-600 hover:text-indigo-800 font-semibold transition-colors">
          Entrar
        </RouterLink>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import {
  WrenchScrewdriverIcon,
  EyeIcon,
  EyeSlashIcon,
  ChevronDownIcon
} from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import { authService } from '@/core/services/auth.service'
import type { SecretQuestionOption } from '@/core/models/auth'
import { setToken, setUser } from '@/core/shared/auth'
import { useToast } from '@/core/shared/useToast'
import { extractApiError } from '@/core/shared/formatters'

const router = useRouter()
const { success, error } = useToast()

const loading = ref(false)
const loadingQuestions = ref(false)
const showPassword = ref(false)
const questions = ref<SecretQuestionOption[]>([])

const form = reactive({
  name: '',
  username: '',
  secretQuestionId: '' as number | '',
  secretAnswer: '',
  password: '',
  confirmPassword: ''
})

onMounted(async () => {
  loadingQuestions.value = true
  try {
    questions.value = await authService.getSecretQuestions()
  } finally {
    loadingQuestions.value = false
  }
})

async function handleRegister() {
  if (!form.name.trim() || !form.username.trim() || !form.secretQuestionId || !form.secretAnswer.trim()) {
    error('Preencha todos os campos obrigatórios.')
    return
  }
  if (form.password.length < 8) {
    error('A senha deve ter pelo menos 8 caracteres.')
    return
  }
  if (form.password !== form.confirmPassword) {
    error('As senhas não conferem.')
    return
  }

  loading.value = true
  try {
    const res = await authService.register({
      name: form.name.trim(),
      username: form.username.trim(),
      secretQuestionId: form.secretQuestionId as number,
      secretAnswer: form.secretAnswer.trim(),
      password: form.password,
      confirmPassword: form.confirmPassword
    })
    setToken(res.token)
    setUser({ name: res.name, username: res.username })
    success('Conta criada com sucesso!')
    router.push({ name: 'dashboard' })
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
  @apply w-full px-3 py-2.5 text-sm border border-slate-300 rounded-lg bg-white text-slate-900 placeholder-slate-400 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition-shadow disabled:opacity-60 disabled:cursor-not-allowed;
}
</style>
