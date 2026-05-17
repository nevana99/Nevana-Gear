import { ref, readonly } from 'vue'

interface ConfirmState {
  visible: boolean
  title: string
  message: string
  confirmLabel: string
  cancelLabel: string
  resolve: ((value: boolean) => void) | null
}

const state = ref<ConfirmState>({
  visible: false,
  title: '',
  message: '',
  confirmLabel: 'Confirmar',
  cancelLabel: 'Cancelar',
  resolve: null
})

export function useConfirm() {
  function confirm(
    title: string,
    message: string,
    opts?: { confirmLabel?: string; cancelLabel?: string }
  ): Promise<boolean> {
    return new Promise((resolve) => {
      state.value = {
        visible: true,
        title,
        message,
        confirmLabel: opts?.confirmLabel ?? 'Confirmar',
        cancelLabel: opts?.cancelLabel ?? 'Cancelar',
        resolve
      }
    })
  }

  function respond(result: boolean) {
    state.value.resolve?.(result)
    state.value.visible = false
  }

  return {
    state: readonly(state),
    confirm,
    respond
  }
}
