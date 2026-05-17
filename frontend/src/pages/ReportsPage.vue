<template>
  <div class="p-6 lg:p-8">
    <!-- Header -->
    <div class="mb-8">
      <h1 class="page-title text-2xl font-bold">Relatórios</h1>
      <p class="mt-1 text-sm text-slate-400">Inventário e movimentação de ferramentas</p>
    </div>

    <!-- Tabs -->
    <div class="tabs-wrapper flex gap-1 p-1 rounded-2xl w-fit mb-6">
      <button
        v-for="tab in tabs"
        :key="tab.key"
        @click="activeTab = tab.key"
        class="tab-btn px-5 py-2.5 text-sm font-semibold rounded-xl transition-all duration-200"
        :class="activeTab === tab.key ? 'tab-active' : 'tab-inactive'"
      >
        {{ tab.label }}
      </button>
    </div>

    <!-- INVENTORY TAB -->
    <div v-if="activeTab === 'inventory'">
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-5">
        <p class="text-sm text-slate-500">
          <strong class="text-slate-800 font-bold">{{ inventoryRows.length }}</strong>
          <span class="ml-1">itens no inventário ativo</span>
        </p>
        <button
          @click="handleExportInventory"
          :disabled="exportingInventory || loadingInventory"
          class="btn-outline"
        >
          <AppSpinner v-if="exportingInventory" size="sm" class="text-violet-500" />
          <ArrowDownTrayIcon v-else class="w-4 h-4" />
          {{ exportingInventory ? 'Exportando...' : 'Exportar Excel' }}
        </button>
      </div>

      <div v-if="loadingInventory" class="table-card overflow-hidden">
        <div class="p-4 space-y-3">
          <div v-for="i in 6" :key="i" class="h-12 bg-violet-50/60 rounded-xl animate-pulse" />
        </div>
      </div>

      <div v-else-if="!inventoryRows.length" class="table-card">
        <EmptyState :icon="DocumentChartBarIcon" title="Nenhum item no inventário" description="O inventário ativo está vazio." />
      </div>

      <div v-else class="table-card overflow-hidden">
        <div class="overflow-x-auto">
          <table class="w-full text-sm">
            <thead>
              <tr class="table-head border-b">
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Ferramenta</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden sm:table-cell">Marca</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden md:table-cell">Nº Série</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Status</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden lg:table-cell">Endereço</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden xl:table-cell">Último Responsável</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="row in inventoryRows" :key="row.id" class="table-row transition-colors border-b last:border-0">
                <td class="px-5 py-4 font-semibold text-slate-800">{{ row.name }}</td>
                <td class="px-5 py-4 text-slate-500 hidden sm:table-cell">{{ row.brand }}</td>
                <td class="px-5 py-4 hidden md:table-cell">
                  <span class="font-mono text-xs text-slate-500">{{ row.serialNumber }}</span>
                </td>
                <td class="px-5 py-4">
                  <StatusBadge type="tool" :status="row.status" />
                </td>
                <td class="px-5 py-4 hidden lg:table-cell">
                  <span class="font-mono font-bold text-xs loc-badge">{{ row.storageLocationCode }}</span>
                </td>
                <td class="px-5 py-4 text-slate-500 text-xs hidden xl:table-cell">
                  {{ row.lastBorrowedByCollaboratorName || '—' }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- MOVEMENTS TAB -->
    <div v-if="activeTab === 'movements'">
      <!-- Filters -->
      <div class="filter-bar rounded-2xl p-4 mb-5 flex flex-col sm:flex-row items-end gap-3">
        <div class="flex-1 grid grid-cols-2 gap-3">
          <div>
            <label class="filter-label">Data inicial</label>
            <input v-model="movementFilter.startDate" type="date" class="input-field" />
          </div>
          <div>
            <label class="filter-label">Data final</label>
            <input v-model="movementFilter.endDate" type="date" class="input-field" />
          </div>
        </div>
        <button @click="loadMovements" :disabled="loadingMovements" class="btn-primary whitespace-nowrap">
          <AppSpinner v-if="loadingMovements" size="sm" />
          <MagnifyingGlassIcon v-else class="w-4 h-4" />
          Buscar
        </button>
        <button
          @click="handleExportMovements"
          :disabled="exportingMovements || !movementRows.length"
          class="btn-outline whitespace-nowrap"
        >
          <AppSpinner v-if="exportingMovements" size="sm" class="text-violet-500" />
          <ArrowDownTrayIcon v-else class="w-4 h-4" />
          Exportar Excel
        </button>
      </div>

      <div v-if="!movementsSearched" class="table-card">
        <EmptyState :icon="CalendarIcon" title="Selecione um período" description="Defina o intervalo de datas e clique em Buscar para ver as movimentações." />
      </div>

      <div v-else-if="loadingMovements" class="table-card overflow-hidden">
        <div class="p-4 space-y-3">
          <div v-for="i in 5" :key="i" class="h-14 bg-violet-50/60 rounded-xl animate-pulse" />
        </div>
      </div>

      <div v-else-if="!movementRows.length" class="table-card">
        <EmptyState :icon="DocumentChartBarIcon" title="Nenhuma movimentação encontrada" description="Não há registros para o período selecionado." />
      </div>

      <div v-else class="table-card overflow-hidden">
        <div class="px-5 py-3.5 border-b flex items-center justify-between" style="border-color: rgba(221,214,254,0.5);">
          <p class="text-sm text-slate-500">
            <strong class="text-slate-800 font-bold">{{ movementRows.length }}</strong> movimentações encontradas
          </p>
        </div>
        <div class="overflow-x-auto">
          <table class="w-full text-sm">
            <thead>
              <tr class="table-head border-b">
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Ferramenta</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden sm:table-cell">Colaborador</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Tipo</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden md:table-cell">Data/Hora</th>
                <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden xl:table-cell">Observações</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="row in movementRows" :key="row.id" class="table-row transition-colors border-b last:border-0">
                <td class="px-5 py-4">
                  <p class="font-semibold text-slate-800">{{ row.toolName }}</p>
                  <p class="text-xs text-slate-400 font-mono mt-0.5">{{ row.toolSerialNumber }}</p>
                </td>
                <td class="px-5 py-4 text-slate-500 hidden sm:table-cell">{{ row.collaboratorName }}</td>
                <td class="px-5 py-4">
                  <span
                    class="inline-flex items-center px-2.5 py-1 rounded-full text-xs font-semibold ring-1"
                    :class="movementTypeColor(row.type)"
                  >
                    {{ movementTypeLabel(row.type) }}
                  </span>
                </td>
                <td class="px-5 py-4 text-slate-500 text-xs hidden md:table-cell tabular-nums">
                  {{ formatDateTime(row.occurredAt) }}
                </td>
                <td class="px-5 py-4 text-slate-400 text-xs hidden xl:table-cell">
                  {{ row.notes || '—' }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import {
  ArrowDownTrayIcon,
  MagnifyingGlassIcon,
  DocumentChartBarIcon,
  CalendarIcon
} from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import EmptyState from '@/core/components/EmptyState.vue'
import StatusBadge from '@/core/components/StatusBadge.vue'
import { reportService } from '@/core/services/report.service'
import type { InventoryReportRow, MovementReportRow } from '@/core/models/report'
import { useToast } from '@/core/shared/useToast'
import { formatDateTime, MOVEMENT_TYPE_LABELS, MOVEMENT_TYPE_COLORS, extractApiError } from '@/core/shared/formatters'

const { success, error } = useToast()

type TabKey = 'inventory' | 'movements'

const tabs = [
  { key: 'inventory' as const, label: 'Inventário Ativo' },
  { key: 'movements' as const, label: 'Movimentações' }
]
const activeTab = ref<TabKey>('inventory')

const loadingInventory = ref(false)
const exportingInventory = ref(false)
const inventoryRows = ref<InventoryReportRow[]>([])

async function loadInventory() {
  loadingInventory.value = true
  try {
    inventoryRows.value = await reportService.getInventory()
  } catch (err) {
    error(extractApiError(err, 'Erro ao carregar inventário.'))
  } finally {
    loadingInventory.value = false
  }
}

async function handleExportInventory() {
  exportingInventory.value = true
  try {
    const blob = await reportService.exportInventory()
    downloadBlob(blob, 'inventario.xlsx')
    success('Inventário exportado com sucesso!')
  } catch (err) {
    error(extractApiError(err, 'Erro ao exportar.'))
  } finally {
    exportingInventory.value = false
  }
}

const loadingMovements = ref(false)
const exportingMovements = ref(false)
const movementsSearched = ref(false)
const movementRows = ref<MovementReportRow[]>([])

const today = new Date().toISOString().split('T')[0]
const firstDayOfMonth = new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().split('T')[0]
const movementFilter = reactive({ startDate: firstDayOfMonth, endDate: today })

async function loadMovements() {
  if (!movementFilter.startDate || !movementFilter.endDate) {
    error('Selecione o intervalo de datas.')
    return
  }
  loadingMovements.value = true
  movementsSearched.value = true
  try {
    movementRows.value = await reportService.getMovements(movementFilter.startDate, movementFilter.endDate)
  } catch (err) {
    error(extractApiError(err, 'Erro ao carregar movimentações.'))
  } finally {
    loadingMovements.value = false
  }
}

async function handleExportMovements() {
  exportingMovements.value = true
  try {
    const blob = await reportService.exportMovements(movementFilter.startDate, movementFilter.endDate)
    downloadBlob(blob, `movimentacoes_${movementFilter.startDate}_${movementFilter.endDate}.xlsx`)
    success('Relatório exportado com sucesso!')
  } catch (err) {
    error(extractApiError(err, 'Erro ao exportar.'))
  } finally {
    exportingMovements.value = false
  }
}

function movementTypeLabel(type: number): string {
  return MOVEMENT_TYPE_LABELS[type] ?? 'Desconhecido'
}

function movementTypeColor(type: number): string {
  return MOVEMENT_TYPE_COLORS[type] ?? 'bg-slate-100 text-slate-600 ring-slate-200/80'
}

function downloadBlob(blob: Blob, filename: string) {
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = filename
  a.click()
  URL.revokeObjectURL(url)
}

onMounted(loadInventory)
</script>

<style scoped>
.page-title {
  background: linear-gradient(135deg, #6d28d9 0%, #0891b2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

/* Tabs */
.tabs-wrapper {
  background: #f5f3ff;
  border: 1px solid rgba(221, 214, 254, 0.8);
}
.tab-active {
  background: white;
  color: #6d28d9;
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.15), 0 1px 3px rgba(0,0,0,0.06);
}
.tab-inactive {
  color: #94a3b8;
}
.tab-inactive:hover {
  color: #6d28d9;
}

/* Filter bar */
.filter-bar {
  background: white;
  border: 1px solid rgba(221, 214, 254, 0.65);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.06);
}
.filter-label {
  display: block;
  font-size: 0.75rem;
  font-weight: 600;
  color: #6d28d9;
  margin-bottom: 0.25rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

/* Table */
.table-card {
  background: white;
  border-radius: 1rem;
  border: 1px solid rgba(221, 214, 254, 0.65);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.07), 0 1px 3px rgba(0, 0, 0, 0.04);
}
.table-head {
  background: #faf8ff;
  border-color: rgba(221, 214, 254, 0.5);
}
.table-head th { color: #7c3aed; }
.table-row {
  border-color: rgba(245, 243, 255, 0.8);
}
.table-row:hover { background: rgba(245, 243, 255, 0.6); }

.loc-badge {
  color: #6d28d9;
  background: #f5f3ff;
  padding: 0.125rem 0.5rem;
  border-radius: 0.5rem;
  border: 1px solid rgba(221, 214, 254, 0.7);
}

/* Inputs */
.input-field {
  width: 100%;
  padding: 0.625rem 0.75rem;
  font-size: 0.875rem;
  border: 1px solid #ddd6fe;
  border-radius: 0.75rem;
  background: white;
  color: #0f172a;
  outline: none;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
}
.input-field::placeholder { color: #94a3b8; }
.input-field:focus {
  border-color: #8b5cf6;
  box-shadow: 0 0 0 3px rgba(139, 92, 246, 0.12);
}

/* Buttons */
.btn-primary {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  font-size: 0.875rem;
  font-weight: 600;
  color: white;
  border-radius: 0.75rem;
  background: linear-gradient(135deg, #7c3aed 0%, #6d28d9 100%);
  box-shadow: 0 2px 8px rgba(124, 58, 237, 0.35);
  transition: all 0.2s ease;
}
.btn-primary:hover:not(:disabled) {
  background: linear-gradient(135deg, #6d28d9 0%, #5b21b6 100%);
  transform: translateY(-1px);
}
.btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }

.btn-outline {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  font-size: 0.875rem;
  font-weight: 500;
  color: #6d28d9;
  border-radius: 0.75rem;
  background: white;
  border: 1px solid #ddd6fe;
  transition: all 0.15s ease;
}
.btn-outline:hover:not(:disabled) {
  background: #f5f3ff;
}
.btn-outline:disabled { opacity: 0.6; cursor: not-allowed; }
</style>
