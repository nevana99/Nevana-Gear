<template>
  <div class="p-6 lg:p-8">
    <!-- Header -->
    <div class="mb-8">
      <h1 class="page-title text-2xl font-bold">Dashboard</h1>
      <p class="mt-1 text-sm text-slate-400">Visão geral do almoxarifado em tempo real</p>
    </div>

    <!-- Stats grid -->
    <div class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-5">
      <StatCard
        label="Total de Ferramentas"
        :value="stats?.totalTools ?? 0"
        :icon="WrenchScrewdriverIcon"
        icon-bg="bg-violet-100"
        icon-color="text-violet-600"
        :loading="loading"
      />
      <StatCard
        label="Disponíveis"
        :value="stats?.availableTools ?? 0"
        :icon="CheckCircleIcon"
        icon-bg="bg-emerald-100"
        icon-color="text-emerald-600"
        :loading="loading"
      />
      <StatCard
        label="Em Uso / Emprestadas"
        :value="stats?.borrowedTools ?? 0"
        :icon="ArrowUpTrayIcon"
        icon-bg="bg-amber-100"
        icon-color="text-amber-600"
        :loading="loading"
      />
      <StatCard
        label="Índice de Perdas"
        :value="stats?.lossRate ?? 0"
        :icon="ExclamationTriangleIcon"
        icon-bg="bg-red-100"
        icon-color="text-red-500"
        suffix="%"
        :loading="loading"
      />
    </div>

    <!-- Details row -->
    <div class="mt-6 grid grid-cols-1 md:grid-cols-2 gap-5">
      <!-- Lost tools -->
      <div class="info-card p-6">
        <div class="flex items-center gap-2.5 mb-4">
          <div class="w-8 h-8 rounded-lg bg-red-50 flex items-center justify-center ring-1 ring-red-100">
            <ExclamationCircleIcon class="w-4 h-4 text-red-500" />
          </div>
          <h2 class="text-sm font-bold text-slate-700">Ferramentas Perdidas</h2>
        </div>
        <div v-if="loading" class="h-10 w-16 bg-violet-50 rounded-lg animate-pulse" />
        <div v-else class="flex items-baseline gap-2">
          <span class="text-4xl font-bold text-red-500 tabular-nums">{{ stats?.lostTools ?? 0 }}</span>
          <span class="text-sm text-slate-400">ferramenta{{ (stats?.lostTools ?? 0) !== 1 ? 's' : '' }}</span>
        </div>
        <p class="mt-2 text-xs text-slate-400 leading-relaxed">Registros de ferramentas marcadas como perdidas</p>
      </div>

      <!-- Quick links -->
      <div class="info-card p-6">
        <h2 class="text-sm font-bold text-slate-700 mb-4">Acesso Rápido</h2>
        <div class="space-y-1.5">
          <RouterLink
            v-for="link in quickLinks"
            :key="link.to"
            :to="link.to"
            class="quick-link flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-medium transition-all duration-150 group"
          >
            <div class="quick-icon w-7 h-7 rounded-lg flex items-center justify-center transition-all duration-150 group-hover:scale-110">
              <component :is="link.icon" class="w-4 h-4" />
            </div>
            <span class="flex-1">{{ link.label }}</span>
            <ChevronRightIcon class="w-4 h-4 text-slate-300 group-hover:text-violet-400 transition-colors" />
          </RouterLink>
        </div>
      </div>
    </div>

    <!-- Error state -->
    <div
      v-if="loadError"
      class="mt-6 p-4 bg-red-50 border border-red-100 rounded-2xl flex items-center gap-3"
    >
      <ExclamationCircleIcon class="w-5 h-5 text-red-500 shrink-0" />
      <p class="text-sm text-red-700">{{ loadError }}</p>
      <button
        @click="load"
        class="ml-auto text-sm font-semibold text-red-600 hover:text-red-800 transition-colors"
      >
        Tentar novamente
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import {
  WrenchScrewdriverIcon,
  CheckCircleIcon,
  ArrowUpTrayIcon,
  ExclamationTriangleIcon,
  ExclamationCircleIcon,
  ChevronRightIcon,
  ArchiveBoxIcon,
  WrenchIcon,
  UsersIcon,
  ChartBarIcon
} from '@heroicons/vue/24/outline'
import StatCard from '@/core/components/StatCard.vue'
import { dashboardService } from '@/core/services/dashboard.service'
import type { DashboardStatsResponse } from '@/core/models/dashboard'
import { extractApiError } from '@/core/shared/formatters'

const loading = ref(true)
const loadError = ref('')
const stats = ref<DashboardStatsResponse | null>(null)

const quickLinks = [
  { to: '/tools', label: 'Gerenciar Ferramentas', icon: WrenchIcon },
  { to: '/storage-locations', label: 'Endereços do Almoxarifado', icon: ArchiveBoxIcon },
  { to: '/collaborators', label: 'Colaboradores', icon: UsersIcon },
  { to: '/reports', label: 'Relatórios', icon: ChartBarIcon }
]

async function load() {
  loading.value = true
  loadError.value = ''
  try {
    stats.value = await dashboardService.getStats()
  } catch (err) {
    loadError.value = extractApiError(err, 'Erro ao carregar estatísticas.')
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<style scoped>
.page-title {
  background: linear-gradient(135deg, #6d28d9 0%, #0891b2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.info-card {
  background: white;
  border-radius: 1rem;
  border: 1px solid rgba(221, 214, 254, 0.65);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.07), 0 1px 3px rgba(0, 0, 0, 0.04);
}

.quick-link {
  color: #64748b;
}
.quick-link:hover {
  background: #f5f3ff;
  color: #6d28d9;
}
.quick-icon {
  background: #f5f3ff;
  color: #8b5cf6;
}
.quick-link:hover .quick-icon {
  background: #ede9fe;
  color: #6d28d9;
}
</style>
