<template>
  <Teleport to="body">
    <div class="fixed top-4 right-4 z-50 flex flex-col gap-2.5 w-full max-w-sm pointer-events-none">
      <TransitionGroup name="toast">
        <div
          v-for="toast in toasts"
          :key="toast.id"
          class="toast-item pointer-events-auto flex items-start gap-3 rounded-2xl px-4 py-3.5"
          :class="toastClasses(toast.type)"
        >
          <div
            class="shrink-0 w-8 h-8 rounded-xl flex items-center justify-center mt-0.5"
            :class="iconBgClass(toast.type)"
          >
            <component :is="toastIcon(toast.type)" class="w-4 h-4" :class="iconColorClass(toast.type)" />
          </div>
          <p class="text-sm font-medium flex-1 leading-snug pt-1.5" :class="textClass(toast.type)">
            {{ toast.message }}
          </p>
          <button
            @click="remove(toast.id)"
            class="shrink-0 mt-1.5 transition-opacity hover:opacity-100 opacity-50"
            :class="textClass(toast.type)"
            aria-label="Fechar notificação"
          >
            <XMarkIcon class="w-4 h-4" />
          </button>
        </div>
      </TransitionGroup>
    </div>
  </Teleport>
</template>

<script setup lang="ts">
import {
  CheckCircleIcon,
  ExclamationCircleIcon,
  ExclamationTriangleIcon,
  InformationCircleIcon,
  XMarkIcon
} from '@heroicons/vue/24/solid'
import { useToast, type ToastType } from '@/core/shared/useToast'

const { toasts, remove } = useToast()

function toastClasses(type: ToastType): string {
  const map: Record<ToastType, string> = {
    success: 'toast-success',
    error: 'toast-error',
    warning: 'toast-warning',
    info: 'toast-info'
  }
  return map[type]
}

function iconBgClass(type: ToastType): string {
  const map: Record<ToastType, string> = {
    success: 'bg-emerald-500/20',
    error: 'bg-red-500/20',
    warning: 'bg-amber-500/20',
    info: 'bg-cyan-500/20'
  }
  return map[type]
}

function iconColorClass(type: ToastType): string {
  const map: Record<ToastType, string> = {
    success: 'text-emerald-400',
    error: 'text-red-400',
    warning: 'text-amber-400',
    info: 'text-cyan-400'
  }
  return map[type]
}

function textClass(_type: ToastType): string {
  return 'text-white'
}

function toastIcon(type: ToastType) {
  const map = {
    success: CheckCircleIcon,
    error: ExclamationCircleIcon,
    warning: ExclamationTriangleIcon,
    info: InformationCircleIcon
  }
  return map[type]
}
</script>

<style scoped>
.toast-item {
  backdrop-filter: blur(20px);
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.4), 0 2px 8px rgba(0, 0, 0, 0.2);
}

.toast-success {
  background: rgba(10, 15, 30, 0.92);
  border: 1px solid rgba(52, 211, 153, 0.25);
  border-left: 3px solid #34d399;
}
.toast-error {
  background: rgba(10, 15, 30, 0.92);
  border: 1px solid rgba(248, 113, 113, 0.25);
  border-left: 3px solid #f87171;
}
.toast-warning {
  background: rgba(10, 15, 30, 0.92);
  border: 1px solid rgba(251, 191, 36, 0.25);
  border-left: 3px solid #fbbf24;
}
.toast-info {
  background: rgba(10, 15, 30, 0.92);
  border: 1px solid rgba(34, 211, 238, 0.25);
  border-left: 3px solid #22d3ee;
}

.toast-enter-active,
.toast-leave-active {
  transition: all 0.4s cubic-bezier(0.34, 1.56, 0.64, 1);
}
.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translateX(110%) scale(0.88);
}
.toast-move {
  transition: transform 0.35s ease;
}
</style>
