<template>
  <div class="p-6 lg:p-8">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
      <div>
        <h1 class="page-title text-2xl font-bold">Ferramentas</h1>
        <p class="mt-1 text-sm text-slate-400">Inventário e movimentação de ferramentas</p>
      </div>
      <button @click="openCreateModal" class="btn-primary">
        <PlusIcon class="w-4 h-4" />
        Nova Ferramenta
      </button>
    </div>

    <!-- Filters -->
    <div class="filter-bar rounded-2xl p-4 mb-5 flex flex-col sm:flex-row gap-3">
      <div class="relative flex-1">
        <MagnifyingGlassIcon class="search-icon absolute top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
        <input
          v-model="filter.search"
          type="search"
          placeholder="Buscar por nome, marca, série ou endereço..."
          class="input-field input-search w-full"
          @input="debouncedSearch"
        />
      </div>
      <div class="relative">
        <select v-model="filter.status" @change="load" class="input-field appearance-none pr-8 min-w-40">
          <option value="">Todos os status</option>
          <option value="1">Disponível</option>
          <option value="2">Em Uso</option>
          <option value="3">Perdida</option>
          <option value="4">Inativa</option>
        </select>
        <ChevronDownIcon class="absolute right-2.5 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
      </div>
      <div class="relative">
        <select v-model="filter.storageLocationId" @change="load" class="input-field appearance-none pr-8 min-w-45">
          <option value="">Todos os endereços</option>
          <option v-for="loc in locations" :key="loc.id" :value="loc.id">{{ loc.code }}</option>
        </select>
        <ChevronDownIcon class="absolute right-2.5 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
      </div>
    </div>

    <!-- Loading skeleton -->
    <div v-if="loading" class="table-card overflow-hidden">
      <div class="p-4 space-y-3">
        <div v-for="i in 6" :key="i" class="h-16 bg-violet-50/60 rounded-xl animate-pulse" />
      </div>
    </div>

    <!-- Empty -->
    <div v-else-if="!tools.length" class="table-card">
      <EmptyState :icon="WrenchIcon" title="Nenhuma ferramenta encontrada" description="Tente ajustar os filtros ou adicione uma nova ferramenta.">
        <button @click="openCreateModal" class="btn-primary mt-4">
          <PlusIcon class="w-4 h-4" />
          Nova Ferramenta
        </button>
      </EmptyState>
    </div>

    <!-- Table -->
    <div v-else class="table-card overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full text-sm">
          <thead>
            <tr class="table-head border-b">
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Ferramenta</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden md:table-cell">Nº Série</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden lg:table-cell">Endereço</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Status</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden xl:table-cell">Responsável</th>
              <th class="px-5 py-4" />
            </tr>
          </thead>
          <tbody class="table-body">
            <tr v-for="tool in tools" :key="tool.id" class="table-row transition-colors">
              <td class="px-5 py-4">
                <p class="font-semibold text-slate-800">{{ tool.name }}</p>
                <p class="text-xs text-slate-400 mt-0.5">{{ tool.brand }}</p>
              </td>
              <td class="px-5 py-4 hidden md:table-cell">
                <span class="font-mono text-xs code-badge">{{ tool.serialNumber }}</span>
              </td>
              <td class="px-5 py-4 hidden lg:table-cell">
                <span class="font-mono font-semibold text-xs loc-badge">{{ tool.storageLocationCode }}</span>
              </td>
              <td class="px-5 py-4">
                <StatusBadge type="tool" :status="tool.status" />
              </td>
              <td class="px-5 py-4 hidden xl:table-cell">
                <span class="text-slate-500 text-xs">{{ tool.lastBorrowedByCollaboratorName || '—' }}</span>
              </td>
              <td class="px-5 py-4">
                <div class="flex items-center justify-end gap-1">
                  <button
                    v-if="tool.status === 1"
                    @click="openCheckoutModal(tool)"
                    class="action-btn text-amber-500 hover:text-amber-700 hover:bg-amber-50"
                    title="Retirar"
                  >
                    <ArrowUpTrayIcon class="w-4 h-4" />
                  </button>
                  <button
                    v-if="tool.status === 2"
                    @click="openReturnModal(tool)"
                    class="action-btn text-emerald-500 hover:text-emerald-700 hover:bg-emerald-50"
                    title="Devolver"
                  >
                    <ArrowDownTrayIcon class="w-4 h-4" />
                  </button>
                  <button
                    v-if="tool.status !== 3 && tool.status !== 4"
                    @click="handleMarkLost(tool)"
                    class="action-btn text-slate-400 hover:text-red-500 hover:bg-red-50"
                    title="Marcar como perdida"
                  >
                    <ExclamationTriangleIcon class="w-4 h-4" />
                  </button>
                  <button
                    @click="openEditModal(tool)"
                    class="action-btn text-slate-400 hover:text-violet-600 hover:bg-violet-50"
                    title="Editar"
                  >
                    <PencilIcon class="w-4 h-4" />
                  </button>
                  <button
                    v-if="tool.status !== 4"
                    @click="handleDelete(tool)"
                    class="action-btn text-slate-400 hover:text-red-500 hover:bg-red-50"
                    title="Inativar"
                  >
                    <TrashIcon class="w-4 h-4" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Create/Edit Modal -->
    <Teleport to="body">
      <Transition name="modal">
        <div v-if="toolModal.open" class="modal-backdrop fixed inset-0 z-50 flex items-center justify-center p-4">
          <div class="absolute inset-0" @click="closeToolModal" />
          <div class="modal-card relative bg-white rounded-2xl w-full max-w-md overflow-hidden">
            <div class="modal-strip" />
            <div class="p-6">
              <div class="flex items-center justify-between mb-5">
                <h2 class="text-base font-bold text-slate-900">
                  {{ toolModal.editing ? 'Editar Ferramenta' : 'Nova Ferramenta' }}
                </h2>
                <button @click="closeToolModal" class="modal-close p-1.5 rounded-lg transition-colors">
                  <XMarkIcon class="w-5 h-5" />
                </button>
              </div>

              <form @submit.prevent="handleToolSubmit" class="space-y-4" novalidate>
                <div class="grid grid-cols-2 gap-4">
                  <div class="col-span-2">
                    <label class="form-label">Nome <span class="text-rose-500">*</span></label>
                    <input v-model="toolForm.name" type="text" placeholder="Chave de Fenda" required class="input-field" />
                  </div>
                  <div>
                    <label class="form-label">Marca <span class="text-rose-500">*</span></label>
                    <input v-model="toolForm.brand" type="text" placeholder="Tramontina" required class="input-field" />
                  </div>
                  <div>
                    <label class="form-label">Número de Série <span class="text-rose-500">*</span></label>
                    <input v-model="toolForm.serialNumber" type="text" placeholder="SN-001234" required class="input-field" />
                  </div>
                  <div class="col-span-2">
                    <label class="form-label">Endereço Físico <span class="text-rose-500">*</span></label>
                    <div class="relative">
                      <select v-model="toolForm.storageLocationId" required class="input-field appearance-none pr-10">
                        <option value="" disabled>Selecione...</option>
                        <option v-for="loc in activeLocations" :key="loc.id" :value="loc.id">
                          {{ loc.code }}{{ loc.description ? ` — ${loc.description}` : '' }}
                        </option>
                      </select>
                      <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
                    </div>
                  </div>
                  <div v-if="toolModal.editing" class="col-span-2">
                    <label class="form-label">Status</label>
                    <div class="relative">
                      <select v-model="toolForm.status" class="input-field appearance-none pr-10">
                        <option :value="1">Disponível</option>
                        <option :value="2">Em Uso</option>
                        <option :value="3">Perdida</option>
                        <option :value="4">Inativa</option>
                      </select>
                      <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
                    </div>
                  </div>
                </div>
                <div class="flex gap-3 pt-2">
                  <button type="button" @click="closeToolModal" class="flex-1 btn-secondary">Cancelar</button>
                  <button type="submit" :disabled="saving" class="flex-1 btn-primary">
                    <AppSpinner v-if="saving" size="sm" />
                    {{ saving ? 'Salvando...' : 'Salvar' }}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </Transition>
    </Teleport>

    <!-- Checkout Modal -->
    <Teleport to="body">
      <Transition name="modal">
        <div v-if="checkoutModal.open" class="modal-backdrop fixed inset-0 z-50 flex items-center justify-center p-4">
          <div class="absolute inset-0" @click="checkoutModal.open = false" />
          <div class="modal-card relative bg-white rounded-2xl w-full max-w-md overflow-hidden">
            <div class="modal-strip-amber" />
            <div class="p-6">
              <div class="flex items-center justify-between mb-5">
                <div>
                  <h2 class="text-base font-bold text-slate-900">Retirar Ferramenta</h2>
                  <p class="text-sm text-slate-400 mt-0.5">{{ checkoutModal.toolName }}</p>
                </div>
                <button @click="checkoutModal.open = false" class="modal-close p-1.5 rounded-lg transition-colors">
                  <XMarkIcon class="w-5 h-5" />
                </button>
              </div>
              <form @submit.prevent="handleCheckout" class="space-y-4" novalidate>
                <div>
                  <label class="form-label">Colaborador <span class="text-rose-500">*</span></label>
                  <div class="relative">
                    <select v-model="checkoutForm.collaboratorId" required class="input-field appearance-none pr-10">
                      <option value="" disabled>Selecione o colaborador</option>
                      <option v-for="c in activeCollaborators" :key="c.id" :value="c.id">
                        {{ c.fullName }} — {{ c.department }}
                      </option>
                    </select>
                    <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
                  </div>
                </div>
                <div>
                  <label class="form-label">Observações</label>
                  <input v-model="checkoutForm.notes" type="text" placeholder="Opcional" class="input-field" />
                </div>
                <div class="flex gap-3 pt-2">
                  <button type="button" @click="checkoutModal.open = false" class="flex-1 btn-secondary">Cancelar</button>
                  <button type="submit" :disabled="saving" class="flex-1 btn-amber">
                    <AppSpinner v-if="saving" size="sm" />
                    {{ saving ? 'Registrando...' : 'Confirmar Retirada' }}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </Transition>
    </Teleport>

    <!-- Return Modal -->
    <Teleport to="body">
      <Transition name="modal">
        <div v-if="returnModal.open" class="modal-backdrop fixed inset-0 z-50 flex items-center justify-center p-4">
          <div class="absolute inset-0" @click="returnModal.open = false" />
          <div class="modal-card relative bg-white rounded-2xl w-full max-w-md overflow-hidden">
            <div class="modal-strip-emerald" />
            <div class="p-6">
              <div class="flex items-center justify-between mb-5">
                <div>
                  <h2 class="text-base font-bold text-slate-900">Devolver Ferramenta</h2>
                  <p class="text-sm text-slate-400 mt-0.5">{{ returnModal.toolName }}</p>
                </div>
                <button @click="returnModal.open = false" class="modal-close p-1.5 rounded-lg transition-colors">
                  <XMarkIcon class="w-5 h-5" />
                </button>
              </div>
              <div v-if="returnModal.lastCollaboratorName" class="mb-4 p-3 bg-violet-50 rounded-xl border border-violet-100">
                <p class="text-xs text-violet-500 font-medium">Último responsável</p>
                <p class="text-sm font-semibold text-slate-800 mt-0.5">{{ returnModal.lastCollaboratorName }}</p>
              </div>
              <form @submit.prevent="handleReturn" class="space-y-4" novalidate>
                <div>
                  <label class="form-label">Quem está devolvendo? <span class="text-rose-500">*</span></label>
                  <div class="relative">
                    <select v-model="returnForm.collaboratorId" required class="input-field appearance-none pr-10">
                      <option value="" disabled>Selecione o colaborador</option>
                      <option v-for="c in collaborators" :key="c.id" :value="c.id">
                        {{ c.fullName }} — {{ c.department }}
                      </option>
                    </select>
                    <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
                  </div>
                </div>
                <div>
                  <label class="form-label">Observações</label>
                  <input v-model="returnForm.notes" type="text" placeholder="Opcional" class="input-field" />
                </div>
                <div class="flex gap-3 pt-2">
                  <button type="button" @click="returnModal.open = false" class="flex-1 btn-secondary">Cancelar</button>
                  <button type="submit" :disabled="saving" class="flex-1 btn-emerald">
                    <AppSpinner v-if="saving" size="sm" />
                    {{ saving ? 'Registrando...' : 'Confirmar Devolução' }}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </Transition>
    </Teleport>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import {
  PlusIcon, PencilIcon, TrashIcon, XMarkIcon, WrenchIcon, MagnifyingGlassIcon,
  ChevronDownIcon, ArrowUpTrayIcon, ArrowDownTrayIcon, ExclamationTriangleIcon
} from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import EmptyState from '@/core/components/EmptyState.vue'
import StatusBadge from '@/core/components/StatusBadge.vue'
import { toolService } from '@/core/services/tool.service'
import { storageLocationService } from '@/core/services/storage-location.service'
import { collaboratorService } from '@/core/services/collaborator.service'
import type { ToolResponse } from '@/core/models/tool'
import type { StorageLocationResponse } from '@/core/models/storage-location'
import type { CollaboratorResponse } from '@/core/models/collaborator'
import { ToolStatus } from '@/core/models/tool'
import { useToast } from '@/core/shared/useToast'
import { useConfirm } from '@/core/shared/useConfirm'
import { extractApiError } from '@/core/shared/formatters'

const { success, error } = useToast()
const { confirm } = useConfirm()

const loading = ref(true)
const saving = ref(false)
const tools = ref<ToolResponse[]>([])
const locations = ref<StorageLocationResponse[]>([])
const collaborators = ref<CollaboratorResponse[]>([])

const filter = reactive({ search: '', status: '' as string, storageLocationId: '' as string | number })

const activeLocations = computed(() => locations.value.filter(l => l.isActive))
const activeCollaborators = computed(() => collaborators.value.filter(c => c.status === 1))

let searchTimer: ReturnType<typeof setTimeout>
function debouncedSearch() {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(load, 400)
}

async function load() {
  loading.value = true
  try {
    tools.value = await toolService.search({
      search: filter.search || undefined,
      status: filter.status ? Number(filter.status) as ToolStatus : undefined,
      storageLocationId: filter.storageLocationId ? Number(filter.storageLocationId) : undefined
    })
  } catch (err) {
    error(extractApiError(err, 'Erro ao carregar ferramentas.'))
  } finally {
    loading.value = false
  }
}

async function loadSupport() {
  const [locs, colls] = await Promise.all([
    storageLocationService.getAll(),
    collaboratorService.getAll()
  ])
  locations.value = locs
  collaborators.value = colls
}

const toolModal = reactive({ open: false, editing: false, editId: 0 })
const toolForm = reactive({ name: '', brand: '', serialNumber: '', storageLocationId: '' as number | '', status: 1 as ToolStatus })

function openCreateModal() {
  Object.assign(toolForm, { name: '', brand: '', serialNumber: '', storageLocationId: '', status: 1 })
  Object.assign(toolModal, { open: true, editing: false, editId: 0 })
}

function openEditModal(tool: ToolResponse) {
  Object.assign(toolForm, {
    name: tool.name, brand: tool.brand, serialNumber: tool.serialNumber,
    storageLocationId: tool.storageLocationId, status: tool.status
  })
  Object.assign(toolModal, { open: true, editing: true, editId: tool.id })
}

function closeToolModal() { toolModal.open = false }

async function handleToolSubmit() {
  if (!toolForm.name.trim() || !toolForm.brand.trim() || !toolForm.serialNumber.trim() || !toolForm.storageLocationId) {
    error('Preencha todos os campos obrigatórios.')
    return
  }
  saving.value = true
  try {
    if (toolModal.editing) {
      await toolService.update(toolModal.editId, {
        name: toolForm.name.trim(), brand: toolForm.brand.trim(),
        serialNumber: toolForm.serialNumber.trim(),
        storageLocationId: toolForm.storageLocationId as number,
        status: toolForm.status
      })
      success('Ferramenta atualizada!')
    } else {
      await toolService.create({
        name: toolForm.name.trim(), brand: toolForm.brand.trim(),
        serialNumber: toolForm.serialNumber.trim(),
        storageLocationId: toolForm.storageLocationId as number
      })
      success('Ferramenta cadastrada!')
    }
    closeToolModal()
    await load()
  } catch (err) {
    error(extractApiError(err))
  } finally {
    saving.value = false
  }
}

async function handleDelete(tool: ToolResponse) {
  const confirmed = await confirm(
    'Inativar ferramenta',
    `Deseja inativar a ferramenta "${tool.name}" (${tool.serialNumber})?`,
    { confirmLabel: 'Inativar', cancelLabel: 'Cancelar' }
  )
  if (!confirmed) return
  try {
    await toolService.remove(tool.id)
    success('Ferramenta inativada.')
    await load()
  } catch (err) {
    error(extractApiError(err))
  }
}

const checkoutModal = reactive({ open: false, toolId: 0, toolName: '' })
const checkoutForm = reactive({ collaboratorId: '' as number | '', notes: '' })

function openCheckoutModal(tool: ToolResponse) {
  Object.assign(checkoutForm, { collaboratorId: '', notes: '' })
  Object.assign(checkoutModal, { open: true, toolId: tool.id, toolName: tool.name })
}

async function handleCheckout() {
  if (!checkoutForm.collaboratorId) { error('Selecione um colaborador.'); return }
  saving.value = true
  try {
    await toolService.checkout(checkoutModal.toolId, {
      collaboratorId: checkoutForm.collaboratorId as number,
      notes: checkoutForm.notes.trim() || undefined
    })
    success('Retirada registrada!')
    checkoutModal.open = false
    await load()
  } catch (err) {
    error(extractApiError(err))
  } finally {
    saving.value = false
  }
}

const returnModal = reactive({ open: false, toolId: 0, toolName: '', lastCollaboratorName: '' })
const returnForm = reactive({ collaboratorId: '' as number | '', notes: '' })

function openReturnModal(tool: ToolResponse) {
  Object.assign(returnForm, { collaboratorId: '', notes: '' })
  Object.assign(returnModal, {
    open: true, toolId: tool.id, toolName: tool.name,
    lastCollaboratorName: tool.lastBorrowedByCollaboratorName ?? ''
  })
}

async function handleReturn() {
  if (!returnForm.collaboratorId) { error('Selecione um colaborador.'); return }
  saving.value = true
  try {
    await toolService.returnTool(returnModal.toolId, {
      collaboratorId: returnForm.collaboratorId as number,
      notes: returnForm.notes.trim() || undefined
    })
    success('Devolução registrada!')
    returnModal.open = false
    await load()
  } catch (err) {
    error(extractApiError(err))
  } finally {
    saving.value = false
  }
}

async function handleMarkLost(tool: ToolResponse) {
  const confirmed = await confirm(
    'Registrar como perdida',
    `Confirma que a ferramenta "${tool.name}" (${tool.serialNumber}) foi perdida? O último responsável será registrado.`,
    { confirmLabel: 'Confirmar Perda', cancelLabel: 'Cancelar' }
  )
  if (!confirmed) return
  try {
    await toolService.markLost(tool.id, {})
    success('Ferramenta registrada como perdida.')
    await load()
  } catch (err) {
    error(extractApiError(err))
  }
}

onMounted(async () => {
  await Promise.all([load(), loadSupport()])
})
</script>

<style scoped>
/* ── Page title ── */
.page-title {
  background: linear-gradient(135deg, #6d28d9 0%, #0891b2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

/* ── Filter bar ── */
.filter-bar {
  background: white;
  border: 1px solid rgba(221, 214, 254, 0.65);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.06);
}

/* ── Inputs ── */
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
.input-field::placeholder {
  color: #94a3b8;
}
.input-field:focus {
  border-color: #8b5cf6;
  box-shadow: 0 0 0 3px rgba(139, 92, 246, 0.12);
}

/* Fix: search icon needs explicit padding override using plain CSS */
.input-search {
  padding-left: 2.5rem;
}
.search-icon {
  left: 0.75rem;
}

/* ── Table card ── */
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
.table-head th {
  color: #7c3aed;
  font-size: 0.7rem;
}

.table-body tr {
  border-bottom: 1px solid rgba(245, 243, 255, 0.8);
}
.table-row:hover {
  background: rgba(245, 243, 255, 0.6);
}

/* ── Badges ── */
.code-badge {
  color: #64748b;
  background: #f1f5f9;
  padding: 0.125rem 0.5rem;
  border-radius: 0.375rem;
}
.loc-badge {
  color: #6d28d9;
  background: #f5f3ff;
  padding: 0.125rem 0.5rem;
  border-radius: 0.5rem;
  border: 1px solid rgba(221, 214, 254, 0.7);
}

/* ── Action buttons ── */
.action-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 0.375rem;
  border-radius: 0.5rem;
  transition: all 0.15s ease;
}

/* ── Primary button ── */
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
  transition: all 0.2s ease;
  background: linear-gradient(135deg, #7c3aed 0%, #6d28d9 100%);
  box-shadow: 0 2px 8px rgba(124, 58, 237, 0.35);
}
.btn-primary:hover:not(:disabled) {
  background: linear-gradient(135deg, #6d28d9 0%, #5b21b6 100%);
  box-shadow: 0 4px 14px rgba(124, 58, 237, 0.45);
  transform: translateY(-1px);
}
.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* ── Secondary button ── */
.btn-secondary {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  font-size: 0.875rem;
  font-weight: 500;
  color: #6d28d9;
  border-radius: 0.75rem;
  background: #f5f3ff;
  border: 1px solid #ddd6fe;
  transition: all 0.15s ease;
}
.btn-secondary:hover {
  background: #ede9fe;
}

/* ── Colored action buttons ── */
.btn-amber {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  font-size: 0.875rem;
  font-weight: 600;
  color: white;
  border-radius: 0.75rem;
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
  box-shadow: 0 2px 8px rgba(245, 158, 11, 0.35);
  transition: all 0.2s ease;
}
.btn-amber:hover:not(:disabled) {
  background: linear-gradient(135deg, #d97706 0%, #b45309 100%);
  transform: translateY(-1px);
}
.btn-amber:disabled { opacity: 0.6; }

.btn-emerald {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  font-size: 0.875rem;
  font-weight: 600;
  color: white;
  border-radius: 0.75rem;
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
  box-shadow: 0 2px 8px rgba(16, 185, 129, 0.35);
  transition: all 0.2s ease;
}
.btn-emerald:hover:not(:disabled) {
  background: linear-gradient(135deg, #059669 0%, #047857 100%);
  transform: translateY(-1px);
}
.btn-emerald:disabled { opacity: 0.6; }

/* ── Form ── */
.form-label {
  display: block;
  font-size: 0.875rem;
  font-weight: 600;
  color: #374151;
  margin-bottom: 0.375rem;
}

/* ── Modal ── */
.modal-backdrop {
  background: rgba(15, 7, 36, 0.65);
  backdrop-filter: blur(8px);
}
.modal-card {
  box-shadow: 0 24px 64px rgba(109, 40, 217, 0.22), 0 8px 20px rgba(0, 0, 0, 0.14);
}
.modal-strip {
  height: 3px;
  background: linear-gradient(90deg, #7c3aed 0%, #06b6d4 100%);
}
.modal-strip-amber {
  height: 3px;
  background: linear-gradient(90deg, #f59e0b 0%, #fbbf24 100%);
}
.modal-strip-emerald {
  height: 3px;
  background: linear-gradient(90deg, #10b981 0%, #06b6d4 100%);
}
.modal-close {
  color: #94a3b8;
}
.modal-close:hover {
  color: #475569;
  background: #f1f5f9;
}

.modal-enter-active,
.modal-leave-active {
  transition: all 0.28s cubic-bezier(0.34, 1.56, 0.64, 1);
}
.modal-enter-from,
.modal-leave-to {
  opacity: 0;
  transform: scale(0.92) translateY(8px);
}
</style>
