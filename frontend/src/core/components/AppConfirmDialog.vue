<template>
  <Teleport to="body">
    <Transition name="dialog">
      <div
        v-if="state.visible"
        class="fixed inset-0 z-50 flex items-center justify-center p-4"
        role="dialog"
        aria-modal="true"
        :aria-labelledby="titleId"
      >
        <div
          class="dialog-backdrop absolute inset-0"
          @click="respond(false)"
        />
        <div class="dialog-card relative bg-white rounded-2xl w-full max-w-md overflow-hidden">
          <div class="dialog-strip" />
          <div class="p-6">
            <div class="flex items-start gap-4">
              <div class="dialog-icon-wrap shrink-0 w-11 h-11 rounded-xl flex items-center justify-center">
                <ExclamationTriangleIcon class="w-5 h-5 text-rose-500" />
              </div>
              <div class="flex-1 min-w-0 pt-1">
                <h3 :id="titleId" class="text-base font-bold text-slate-900">
                  {{ state.title }}
                </h3>
                <p class="mt-1.5 text-sm text-slate-500 leading-relaxed">
                  {{ state.message }}
                </p>
              </div>
            </div>
            <div class="mt-6 flex gap-3 justify-end">
              <button
                @click="respond(false)"
                class="btn-cancel px-5 py-2.5 text-sm font-semibold rounded-xl transition-all duration-150 focus:outline-none"
              >
                {{ state.cancelLabel }}
              </button>
              <button
                @click="respond(true)"
                class="btn-confirm px-5 py-2.5 text-sm font-semibold text-white rounded-xl transition-all duration-150 focus:outline-none"
              >
                {{ state.confirmLabel }}
              </button>
            </div>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { ExclamationTriangleIcon } from '@heroicons/vue/24/outline'
import { useConfirm } from '@/core/shared/useConfirm'

const { state, respond } = useConfirm()
const titleId = 'confirm-dialog-title'
</script>

<style scoped>
.dialog-backdrop {
  background: rgba(15, 7, 36, 0.65);
  backdrop-filter: blur(8px);
}

.dialog-card {
  box-shadow: 0 24px 64px rgba(109, 40, 217, 0.22), 0 8px 20px rgba(0, 0, 0, 0.14);
}

.dialog-strip {
  height: 3px;
  background: linear-gradient(90deg, #7c3aed 0%, #06b6d4 100%);
}

.dialog-icon-wrap {
  background: linear-gradient(135deg, #fff1f2 0%, #ffe4e6 100%);
  border: 1px solid rgba(254, 202, 202, 0.8);
}

.btn-cancel {
  color: #475569;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
}
.btn-cancel:hover {
  background: #e2e8f0;
}

.btn-confirm {
  background: linear-gradient(135deg, #ef4444 0%, #e11d48 100%);
  box-shadow: 0 2px 8px rgba(239, 68, 68, 0.35);
}
.btn-confirm:hover {
  background: linear-gradient(135deg, #dc2626 0%, #be123c 100%);
  box-shadow: 0 4px 14px rgba(239, 68, 68, 0.45);
  transform: translateY(-1px);
}

.dialog-enter-active,
.dialog-leave-active {
  transition: all 0.28s cubic-bezier(0.34, 1.56, 0.64, 1);
}
.dialog-enter-from,
.dialog-leave-to {
  opacity: 0;
  transform: scale(0.90) translateY(10px);
}
</style>
