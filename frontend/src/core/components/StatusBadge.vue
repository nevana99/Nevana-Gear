<template>
  <span
    class="status-badge inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-semibold"
    :class="config.classes"
  >
    <span class="w-1.5 h-1.5 rounded-full shrink-0" :class="config.dot" />
    {{ config.label }}
  </span>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{ type: 'tool' | 'collaborator'; status: number }>()

const TOOL_CONFIG: Record<number, { label: string; classes: string; dot: string }> = {
  1: {
    label: 'Disponível',
    classes: 'bg-emerald-50 text-emerald-700 ring-1 ring-emerald-200/80',
    dot: 'bg-emerald-500'
  },
  2: {
    label: 'Em Uso',
    classes: 'bg-amber-50 text-amber-700 ring-1 ring-amber-200/80',
    dot: 'bg-amber-400'
  },
  3: {
    label: 'Perdida',
    classes: 'bg-red-50 text-red-600 ring-1 ring-red-200/80',
    dot: 'bg-red-500'
  },
  4: {
    label: 'Inativa',
    classes: 'bg-slate-100 text-slate-500 ring-1 ring-slate-200/80',
    dot: 'bg-slate-400'
  }
}

const COLLABORATOR_CONFIG: Record<number, { label: string; classes: string; dot: string }> = {
  1: {
    label: 'Ativo',
    classes: 'bg-emerald-50 text-emerald-700 ring-1 ring-emerald-200/80',
    dot: 'bg-emerald-500'
  },
  2: {
    label: 'Inativo',
    classes: 'bg-slate-100 text-slate-500 ring-1 ring-slate-200/80',
    dot: 'bg-slate-400'
  }
}

const config = computed(() => {
  const map = props.type === 'tool' ? TOOL_CONFIG : COLLABORATOR_CONFIG
  return map[props.status] ?? {
    label: 'Desconhecido',
    classes: 'bg-slate-100 text-slate-500 ring-1 ring-slate-200/80',
    dot: 'bg-slate-400'
  }
})
</script>
