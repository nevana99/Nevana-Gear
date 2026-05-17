<template>
  <div class="auth-root min-h-screen flex">
    <!-- Left panel -->
    <div class="left-panel hidden lg:flex w-1/2 flex-col justify-between p-12 relative overflow-hidden">
      <!-- Ambient glows -->
      <div class="glow-top" />
      <div class="glow-bottom" />

      <!-- Logo -->
      <div class="relative flex items-center gap-3 z-10">
        <div class="logo-icon w-11 h-11 rounded-2xl flex items-center justify-center">
          <WrenchScrewdriverIcon class="w-6 h-6 text-white" />
        </div>
        <span class="text-white font-bold text-xl tracking-tight">Nevana Gear</span>
      </div>

      <!-- Main content -->
      <div class="relative z-10">
        <h2 class="text-4xl font-bold text-white leading-tight tracking-tight">
          Gestão inteligente<br />
          <span class="hero-accent">de ferramentas.</span>
        </h2>
        <p class="mt-5 text-[#a78bfa]/70 text-base leading-relaxed max-w-md">
          Controle seu almoxarifado com precisão. Rastreie, gerencie e proteja suas ferramentas em tempo real.
        </p>
        <div class="mt-10 flex flex-col gap-3.5">
          <div v-for="feat in features" :key="feat" class="flex items-center gap-3.5">
            <div class="feat-check w-5 h-5 rounded-full flex items-center justify-center shrink-0">
              <CheckCircleIcon class="w-3.5 h-3.5 text-white" />
            </div>
            <span class="text-[#c4b5fd]/80 text-sm">{{ feat }}</span>
          </div>
        </div>
      </div>

      <p class="relative z-10 text-[#7c3aed]/40 text-sm">Powered by Nevana</p>
    </div>

    <!-- Right panel -->
    <div class="right-panel flex-1 flex items-center justify-center p-6">
      <div class="w-full max-w-sm">
        <!-- Mobile logo -->
        <div class="flex items-center gap-2 justify-center mb-8 lg:hidden">
          <div class="logo-icon w-9 h-9 rounded-xl flex items-center justify-center">
            <WrenchScrewdriverIcon class="w-5 h-5 text-white" />
          </div>
          <span class="font-bold text-slate-900 text-xl tracking-tight">Nevana Gear</span>
        </div>

        <div class="mb-8">
          <h1 class="form-title text-2xl font-bold">Bem-vindo de volta</h1>
          <p class="mt-1.5 text-sm text-slate-400">Entre com suas credenciais para continuar</p>
        </div>

        <form @submit.prevent="handleLogin" class="space-y-5" novalidate>
          <div>
            <label for="username" class="form-label">Usuário</label>
            <div class="relative">
              <UserIcon class="input-icon absolute top-1/2 -translate-y-1/2 w-4 h-4 pointer-events-none" />
              <input
                id="username"
                v-model="form.username"
                type="text"
                autocomplete="username"
                placeholder="seu.usuario"
                required
                class="input-field input-with-icon"
              />
            </div>
          </div>

          <div>
            <label for="password" class="form-label">Senha</label>
            <div class="relative">
              <LockClosedIcon class="input-icon absolute top-1/2 -translate-y-1/2 w-4 h-4 pointer-events-none" />
              <input
                id="password"
                v-model="form.password"
                :type="showPassword ? 'text' : 'password'"
                autocomplete="current-password"
                placeholder="••••••••"
                required
                class="input-field input-with-icon"
                style="padding-right: 2.75rem;"
              />
              <button
                type="button"
                @click="showPassword = !showPassword"
                class="eye-toggle absolute right-3 top-1/2 -translate-y-1/2 p-0.5 rounded transition-colors"
                :aria-label="showPassword ? 'Ocultar senha' : 'Mostrar senha'"
              >
                <EyeSlashIcon v-if="showPassword" class="w-4 h-4" />
                <EyeIcon v-else class="w-4 h-4" />
              </button>
            </div>
          </div>

          <div class="flex items-center justify-end">
            <RouterLink
              to="/forgot-password"
              class="forgot-link text-sm font-semibold transition-colors"
            >
              Esqueci minha senha
            </RouterLink>
          </div>

          <button
            type="submit"
            :disabled="loading"
            class="submit-btn w-full flex items-center justify-center gap-2 py-3 px-4 text-white text-sm font-bold rounded-2xl transition-all duration-200 disabled:opacity-60 disabled:cursor-not-allowed"
          >
            <AppSpinner v-if="loading" size="sm" />
            <span>{{ loading ? 'Entrando...' : 'Entrar' }}</span>
          </button>
        </form>

        <p class="mt-7 text-center text-sm text-slate-400">
          Não tem conta?
          <RouterLink to="/register" class="register-link font-bold ml-1 transition-colors">
            Cadastre-se
          </RouterLink>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import {
  WrenchScrewdriverIcon,
  UserIcon,
  LockClosedIcon,
  EyeIcon,
  EyeSlashIcon,
  CheckCircleIcon
} from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import { authService } from '@/core/services/auth.service'
import { setToken, setUser } from '@/core/shared/auth'
import { useToast } from '@/core/shared/useToast'
import { extractApiError } from '@/core/shared/formatters'

const router = useRouter()
const { error } = useToast()

const loading = ref(false)
const showPassword = ref(false)
const form = reactive({ username: '', password: '' })

const features = [
  'Controle completo do inventário de ferramentas',
  'Rastreamento de retiradas e devoluções',
  'Relatórios e exportação para Excel',
  'Gestão de colaboradores e almoxarifado'
]

async function handleLogin() {
  if (!form.username.trim() || !form.password) return
  loading.value = true
  try {
    const res = await authService.login({ username: form.username.trim(), password: form.password })
    setToken(res.token)
    setUser({ name: res.name, username: res.username })
    router.push({ name: 'dashboard' })
  } catch (err) {
    error(extractApiError(err, 'Usuário ou senha inválidos.'))
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
/* ── Layout ── */
.auth-root {
  background: #f7f4ff;
}

/* ── Left panel ── */
.left-panel {
  background: linear-gradient(155deg, #0d0720 0%, #18093a 45%, #0a1530 100%);
}

.glow-top {
  position: absolute;
  top: -80px;
  left: -80px;
  width: 400px;
  height: 400px;
  background: radial-gradient(circle, rgba(124, 58, 237, 0.22) 0%, transparent 65%);
  pointer-events: none;
}
.glow-bottom {
  position: absolute;
  bottom: -60px;
  right: -60px;
  width: 360px;
  height: 360px;
  background: radial-gradient(circle, rgba(6, 182, 212, 0.12) 0%, transparent 65%);
  pointer-events: none;
}

.logo-icon {
  background: linear-gradient(135deg, #7c3aed 0%, #0891b2 100%);
  box-shadow: 0 4px 16px rgba(124, 58, 237, 0.5), 0 0 0 1px rgba(255,255,255,0.06) inset;
}

.hero-accent {
  background: linear-gradient(90deg, #c084fc 0%, #67e8f9 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.feat-check {
  background: linear-gradient(135deg, rgba(124, 58, 237, 0.5) 0%, rgba(6, 182, 212, 0.4) 100%);
  border: 1px solid rgba(196, 181, 253, 0.25);
}

/* ── Right panel ── */
.right-panel {
  background: #f7f4ff;
}

.form-title {
  background: linear-gradient(135deg, #6d28d9 0%, #0891b2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.form-label {
  display: block;
  font-size: 0.875rem;
  font-weight: 600;
  color: #374151;
  margin-bottom: 0.375rem;
}

.input-field {
  width: 100%;
  padding: 0.75rem 0.875rem;
  font-size: 0.875rem;
  border: 1.5px solid #ddd6fe;
  border-radius: 0.875rem;
  background: white;
  color: #0f172a;
  outline: none;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
}
.input-field::placeholder { color: #94a3b8; }
.input-field:focus {
  border-color: #8b5cf6;
  box-shadow: 0 0 0 3px rgba(139, 92, 246, 0.14), 0 2px 8px rgba(0,0,0,0.04);
}

.input-icon {
  left: 0.875rem;
  color: #a78bfa;
}

/* Fix: use plain CSS padding to avoid specificity issues with classes */
.input-with-icon {
  padding-left: 2.625rem;
}

.eye-toggle {
  color: #a78bfa;
}
.eye-toggle:hover {
  color: #7c3aed;
}

.forgot-link {
  color: #7c3aed;
}
.forgot-link:hover {
  color: #5b21b6;
}

.submit-btn {
  background: linear-gradient(135deg, #7c3aed 0%, #6d28d9 100%);
  box-shadow: 0 4px 14px rgba(124, 58, 237, 0.4);
}
.submit-btn:hover:not(:disabled) {
  background: linear-gradient(135deg, #6d28d9 0%, #5b21b6 100%);
  box-shadow: 0 6px 20px rgba(124, 58, 237, 0.5);
  transform: translateY(-1px);
}

.register-link {
  color: #7c3aed;
}
.register-link:hover {
  color: #5b21b6;
}
</style>
