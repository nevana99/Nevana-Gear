<template>
  <div class="stat-card bg-white rounded-2xl p-6 flex items-start gap-4 transition-all duration-300 cursor-default">
    <div
      class="shrink-0 w-12 h-12 rounded-xl flex items-center justify-center"
      :class="iconBg"
    >
      <component :is="icon" class="w-6 h-6" :class="iconColor" />
    </div>
    <div class="flex-1 min-w-0">
      <p class="text-sm font-medium text-slate-500">{{ label }}</p>
      <div class="mt-1 flex items-baseline gap-1.5">
        <span
          v-if="loading"
          class="h-8 w-16 bg-violet-50 rounded-lg animate-pulse block"
        />
        <template v-else>
          <span class="text-3xl font-bold text-slate-900 tabular-nums">{{ value }}</span>
          <span v-if="suffix" class="text-sm font-medium text-slate-400">{{ suffix }}</span>
        </template>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { Component } from 'vue'

defineProps<{
  label: string
  value: number | string
  icon: Component
  iconBg: string
  iconColor: string
  suffix?: string
  loading?: boolean
}>()
</script>

<style scoped>
.stat-card {
  border: 1px solid rgba(221, 214, 254, 0.7);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.07), 0 1px 3px rgba(0, 0, 0, 0.04);
  transition: transform 0.25s ease, box-shadow 0.25s ease;
}
.stat-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 10px 28px rgba(139, 92, 246, 0.14), 0 4px 8px rgba(0, 0, 0, 0.06);
}
</style>
