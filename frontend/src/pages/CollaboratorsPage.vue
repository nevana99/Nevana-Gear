<template>
  <div class="p-6 lg:p-8">
    <!-- Header -->
    <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
      <div>
        <h1 class="page-title text-2xl font-bold">Colaboradores</h1>
        <p class="mt-1 text-sm text-slate-400">Pessoas autorizadas a retirar ferramentas</p>
      </div>
      <button @click="openCreateModal" class="btn-primary">
        <PlusIcon class="w-4 h-4" />
        Novo Colaborador
      </button>
    </div>

    <!-- Stats bar -->
    <div class="stats-bar flex items-center gap-6 mb-5 p-4 rounded-2xl text-sm">
      <div class="flex items-center gap-2">
        <span class="w-2 h-2 rounded-full bg-emerald-500" />
        <span class="text-slate-500">Ativos: <strong class="text-slate-800 font-bold">{{ activeCount }}</strong></span>
      </div>
      <div class="flex items-center gap-2">
        <span class="w-2 h-2 rounded-full bg-slate-400" />
        <span class="text-slate-500">Inativos: <strong class="text-slate-800 font-bold">{{ inactiveCount }}</strong></span>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="table-card overflow-hidden">
      <div class="p-4 space-y-3">
        <div v-for="i in 5" :key="i" class="h-16 bg-violet-50/60 rounded-xl animate-pulse" />
      </div>
    </div>

    <!-- Empty -->
    <div v-else-if="!collaborators.length" class="table-card">
      <EmptyState :icon="UsersIcon" title="Nenhum colaborador cadastrado" description="Adicione colaboradores para controlar quem pode retirar ferramentas.">
        <button @click="openCreateModal" class="btn-primary mt-4">
          <PlusIcon class="w-4 h-4" />
          Novo Colaborador
        </button>
      </EmptyState>
    </div>

    <!-- Table -->
    <div v-else class="table-card overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full text-sm">
          <thead>
            <tr class="table-head border-b">
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Nome</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden sm:table-cell">Cargo</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide hidden md:table-cell">Setor</th>
              <th class="text-left px-5 py-4 text-xs font-bold uppercase tracking-wide">Status</th>
              <th class="px-5 py-4" />
            </tr>
          </thead>
          <tbody>
            <tr v-for="c in collaborators" :key="c.id" class="table-row transition-colors border-b last:border-0">
              <td class="px-5 py-4">
                <div class="flex items-center gap-3">
                  <div class="collab-avatar w-9 h-9 rounded-full flex items-center justify-center shrink-0">
                    <span class="text-xs font-bold text-white">{{ initials(c.fullName) }}</span>
                  </div>
                  <span class="font-semibold text-slate-800">{{ c.fullName }}</span>
                </div>
              </td>
              <td class="px-5 py-4 text-slate-500 hidden sm:table-cell">{{ c.role }}</td>
              <td class="px-5 py-4 text-slate-500 hidden md:table-cell">{{ c.department }}</td>
              <td class="px-5 py-4">
                <StatusBadge type="collaborator" :status="c.status" />
              </td>
              <td class="px-5 py-4">
                <div class="flex items-center justify-end gap-1">
                  <button
                    @click="openEditModal(c)"
                    class="action-btn text-slate-400 hover:text-violet-600 hover:bg-violet-50"
                    title="Editar"
                  >
                    <PencilIcon class="w-4 h-4" />
                  </button>
                  <button
                    @click="handleDelete(c)"
                    class="action-btn text-slate-400 hover:text-red-500 hover:bg-red-50"
                    title="Excluir"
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

    <!-- Modal -->
    <Teleport to="body">
      <Transition name="modal">
        <div v-if="modal.open" class="modal-backdrop fixed inset-0 z-50 flex items-center justify-center p-4">
          <div class="absolute inset-0" @click="closeModal" />
          <div class="modal-card relative bg-white rounded-2xl w-full max-w-md overflow-hidden">
            <div class="modal-strip" />
            <div class="p-6">
              <div class="flex items-center justify-between mb-5">
                <h2 class="text-base font-bold text-slate-900">
                  {{ modal.editing ? 'Editar Colaborador' : 'Novo Colaborador' }}
                </h2>
                <button @click="closeModal" class="modal-close p-1.5 rounded-lg transition-colors">
                  <XMarkIcon class="w-5 h-5" />
                </button>
              </div>

              <form @submit.prevent="handleSubmit" class="space-y-4" novalidate>
                <div>
                  <label class="form-label">Nome Completo <span class="text-rose-500">*</span></label>
                  <input v-model="form.fullName" type="text" placeholder="João da Silva" required class="input-field" />
                </div>
                <div class="grid grid-cols-2 gap-4">
                  <div>
                    <label class="form-label">Cargo <span class="text-rose-500">*</span></label>
                    <input v-model="form.role" type="text" placeholder="Técnico" required class="input-field" />
                  </div>
                  <div>
                    <label class="form-label">Setor <span class="text-rose-500">*</span></label>
                    <input v-model="form.department" type="text" placeholder="Manutenção" required class="input-field" />
                  </div>
                </div>
                <div v-if="modal.editing">
                  <label class="form-label">Status</label>
                  <div class="relative">
                    <select v-model="form.status" class="input-field appearance-none pr-10">
                      <option :value="1">Ativo</option>
                      <option :value="2">Inativo</option>
                    </select>
                    <ChevronDownIcon class="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-violet-400 pointer-events-none" />
                  </div>
                </div>
                <div class="flex gap-3 pt-2">
                  <button type="button" @click="closeModal" class="flex-1 btn-secondary">Cancelar</button>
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
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { PlusIcon, PencilIcon, TrashIcon, XMarkIcon, UsersIcon, ChevronDownIcon } from '@heroicons/vue/24/outline'
import AppSpinner from '@/core/components/AppSpinner.vue'
import EmptyState from '@/core/components/EmptyState.vue'
import StatusBadge from '@/core/components/StatusBadge.vue'
import { collaboratorService } from '@/core/services/collaborator.service'
import type { CollaboratorResponse } from '@/core/models/collaborator'
import { CollaboratorStatus } from '@/core/models/collaborator'
import { useToast } from '@/core/shared/useToast'
import { useConfirm } from '@/core/shared/useConfirm'
import { extractApiError } from '@/core/shared/formatters'

const { success, error } = useToast()
const { confirm } = useConfirm()

const loading = ref(true)
const saving = ref(false)
const collaborators = ref<CollaboratorResponse[]>([])

const activeCount = computed(() => collaborators.value.filter(c => c.status === CollaboratorStatus.Active).length)
const inactiveCount = computed(() => collaborators.value.filter(c => c.status === CollaboratorStatus.Inactive).length)

const modal = reactive({ open: false, editing: false, editId: 0 })
const form = reactive({ fullName: '', role: '', department: '', status: CollaboratorStatus.Active })

function initials(name: string): string {
  return name.split(' ').slice(0, 2).map(n => n[0]).join('').toUpperCase()
}

async function load() {
  loading.value = true
  try {
    collaborators.value = await collaboratorService.getAll()
  } catch (err) {
    error(extractApiError(err, 'Erro ao carregar colaboradores.'))
  } finally {
    loading.value = false
  }
}

function openCreateModal() {
  Object.assign(form, { fullName: '', role: '', department: '', status: CollaboratorStatus.Active })
  Object.assign(modal, { open: true, editing: false, editId: 0 })
}

function openEditModal(c: CollaboratorResponse) {
  Object.assign(form, { fullName: c.fullName, role: c.role, department: c.department, status: c.status })
  Object.assign(modal, { open: true, editing: true, editId: c.id })
}

function closeModal() { modal.open = false }

async function handleSubmit() {
  if (!form.fullName.trim() || !form.role.trim() || !form.department.trim()) {
    error('Preencha todos os campos obrigatórios.')
    return
  }
  saving.value = true
  try {
    if (modal.editing) {
      await collaboratorService.update(modal.editId, {
        fullName: form.fullName.trim(),
        role: form.role.trim(),
        department: form.department.trim(),
        status: form.status
      })
      success('Colaborador atualizado!')
    } else {
      await collaboratorService.create({
        fullName: form.fullName.trim(),
        role: form.role.trim(),
        department: form.department.trim()
      })
      success('Colaborador cadastrado!')
    }
    closeModal()
    await load()
  } catch (err) {
    error(extractApiError(err))
  } finally {
    saving.value = false
  }
}

async function handleDelete(c: CollaboratorResponse) {
  const confirmed = await confirm(
    'Excluir colaborador',
    `Deseja excluir o colaborador "${c.fullName}"?`,
    { confirmLabel: 'Excluir', cancelLabel: 'Cancelar' }
  )
  if (!confirmed) return
  try {
    await collaboratorService.remove(c.id)
    success('Colaborador excluído.')
    await load()
  } catch (err) {
    error(extractApiError(err))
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

.stats-bar {
  background: white;
  border: 1px solid rgba(221, 214, 254, 0.65);
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.06);
}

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

.collab-avatar {
  background: linear-gradient(135deg, #7c3aed 0%, #0891b2 100%);
  box-shadow: 0 2px 6px rgba(124, 58, 237, 0.25);
}

.action-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 0.375rem;
  border-radius: 0.5rem;
  transition: all 0.15s ease;
}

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

.form-label {
  display: block;
  font-size: 0.875rem;
  font-weight: 600;
  color: #374151;
  margin-bottom: 0.375rem;
}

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
  box-shadow: 0 4px 14px rgba(124, 58, 237, 0.45);
  transform: translateY(-1px);
}
.btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }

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
.btn-secondary:hover { background: #ede9fe; }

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
