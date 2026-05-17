<template>
  <div class="flex flex-col items-center justify-center py-16 px-6 text-center">
    <div class="empty-icon w-16 h-16 rounded-2xl flex items-center justify-center mb-5">
      <component :is="icon" class="w-8 h-8 text-violet-400" />
    </div>
    <h3 class="text-base font-bold text-slate-700">{{ title }}</h3>
    <p v-if="description" class="mt-2 text-sm text-slate-400 max-w-xs leading-relaxed">{{ description }}</p>
    <slot />
  </div>
</template>

<script setup lang="ts">
import type { Component } from 'vue'

defineProps<{
  icon: Component
  title: string
  description?: string
}>()
</script>

<style scoped>
.empty-icon {
  background: linear-gradient(135deg, #ede9fe 0%, #cffafe 100%);
  box-shadow: 0 4px 16px rgba(139, 92, 246, 0.12);
}
</style>
