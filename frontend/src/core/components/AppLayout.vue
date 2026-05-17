<template>
  <div class="app-root flex h-screen overflow-hidden">
    <!-- Overlay mobile -->
    <Transition name="fade">
      <div
        v-if="sidebarOpen"
        class="fixed inset-0 z-20 lg:hidden"
        style="background: rgba(15, 7, 36, 0.6); backdrop-filter: blur(4px);"
        @click="sidebarOpen = false"
      />
    </Transition>

    <!-- Sidebar -->
    <aside
      class="sidebar fixed inset-y-0 left-0 z-30 w-64 flex flex-col transform transition-transform duration-300 ease-in-out lg:relative lg:translate-x-0 lg:shrink-0"
      :class="sidebarOpen ? 'translate-x-0' : '-translate-x-full'"
      aria-label="Navegação principal"
    >
      <!-- Top ambient glow -->
      <div class="sidebar-glow" />

      <!-- Logo -->
      <div class="relative flex items-center gap-3 px-5 py-5 shrink-0">
        <div class="logo-icon w-9 h-9 rounded-xl flex items-center justify-center shrink-0">
          <WrenchScrewdriverIcon class="w-5 h-5 text-white" />
        </div>
        <div class="leading-tight">
          <span class="text-white font-bold text-[15px] block tracking-tight">Nevana Gear</span>
          <span class="sidebar-sub text-xs">Almoxarifado</span>
        </div>
      </div>

      <!-- Divider -->
      <div class="sidebar-divider mx-5 mb-2" />

      <!-- Navigation -->
      <nav class="relative flex-1 overflow-y-auto px-3 py-2 space-y-0.5" role="navigation">
        <RouterLink
          v-for="item in navItems"
          :key="item.name"
          :to="item.to"
          class="nav-link flex items-center gap-3 px-3.5 py-2.5 rounded-xl text-sm font-medium transition-all duration-200 group"
          :class="isActive(item.to) ? 'nav-active' : 'nav-inactive'"
          @click="sidebarOpen = false"
        >
          <component
            :is="item.icon"
            class="w-4 h-4 shrink-0 transition-transform duration-200 group-hover:scale-110"
          />
          {{ item.label }}
          <span v-if="isActive(item.to)" class="ml-auto w-1.5 h-1.5 rounded-full bg-white/70 shrink-0" />
        </RouterLink>
      </nav>

      <!-- User + Footer -->
      <div class="relative px-3 py-4 shrink-0">
        <div class="sidebar-divider mx-2 mb-3" />
        <div class="user-card flex items-center gap-3 rounded-xl px-3 py-2.5">
          <div class="user-avatar w-8 h-8 rounded-full flex items-center justify-center shrink-0 text-xs font-bold text-white">
            {{ userInitials }}
          </div>
          <div class="flex-1 min-w-0">
            <p class="text-white text-sm font-semibold truncate leading-tight">{{ user?.name }}</p>
            <p class="sidebar-sub text-xs truncate leading-tight mt-0.5">{{ user?.username }}</p>
          </div>
          <button
            @click="handleLogout"
            title="Sair do sistema"
            aria-label="Sair do sistema"
            class="logout-btn shrink-0 p-1.5 rounded-lg transition-all duration-150"
          >
            <ArrowRightOnRectangleIcon class="w-4 h-4" />
          </button>
        </div>
        <p class="mt-3 text-center text-xs select-none powered-text">Powered by Nevana</p>
      </div>
    </aside>

    <!-- Main area -->
    <div class="flex-1 flex flex-col min-w-0 overflow-hidden">
      <!-- Mobile header -->
      <header
        class="mobile-header border-b px-4 py-3 flex items-center gap-3 lg:hidden shrink-0"
        aria-label="Barra superior"
      >
        <button
          @click="sidebarOpen = !sidebarOpen"
          class="p-2 rounded-xl transition-colors text-violet-600 hover:bg-violet-50"
          aria-label="Abrir menu"
        >
          <Bars3Icon class="w-5 h-5" />
        </button>
        <div class="flex items-center gap-2">
          <div class="logo-icon w-7 h-7 rounded-lg flex items-center justify-center">
            <WrenchScrewdriverIcon class="w-4 h-4 text-white" />
          </div>
          <span class="font-bold text-slate-900 text-sm">Nevana Gear</span>
        </div>
      </header>

      <!-- Page content -->
      <main class="flex-1 overflow-y-auto" id="main-content" tabindex="-1">
        <RouterView />
      </main>

      <!-- Desktop footer -->
      <footer class="hidden lg:block app-footer border-t py-2.5 text-center text-xs select-none shrink-0">
        Powered by Nevana
      </footer>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  WrenchScrewdriverIcon,
  HomeIcon,
  ArchiveBoxIcon,
  WrenchIcon,
  UsersIcon,
  ChartBarIcon,
  ArrowRightOnRectangleIcon,
  Bars3Icon
} from '@heroicons/vue/24/outline'
import { getUser, clearToken } from '@/core/shared/auth'
import { useConfirm } from '@/core/shared/useConfirm'

const router = useRouter()
const route = useRoute()
const { confirm } = useConfirm()
const user = getUser()
const sidebarOpen = ref(false)

const navItems = [
  { name: 'dashboard', label: 'Dashboard', to: '/dashboard', icon: HomeIcon },
  { name: 'storage-locations', label: 'Almoxarifado', to: '/storage-locations', icon: ArchiveBoxIcon },
  { name: 'tools', label: 'Ferramentas', to: '/tools', icon: WrenchIcon },
  { name: 'collaborators', label: 'Colaboradores', to: '/collaborators', icon: UsersIcon },
  { name: 'reports', label: 'Relatórios', to: '/reports', icon: ChartBarIcon }
]

const userInitials = computed(() => {
  if (!user?.name) return '?'
  return user.name.split(' ').slice(0, 2).map((n: string) => n[0]).join('').toUpperCase()
})

function isActive(to: string): boolean {
  return route.path.startsWith(to)
}

async function handleLogout() {
  const confirmed = await confirm('Encerrar sessão', 'Deseja realmente sair do sistema?', {
    confirmLabel: 'Sair',
    cancelLabel: 'Cancelar'
  })
  if (confirmed) {
    clearToken()
    router.push({ name: 'login' })
  }
}
</script>

<style scoped>
.app-root {
  background: #f7f4ff;
}

/* ── Sidebar ── */
.sidebar {
  background: linear-gradient(175deg, #0e0824 0%, #110930 55%, #0d0720 100%);
  border-right: 1px solid rgba(139, 92, 246, 0.1);
}

.sidebar-glow {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 180px;
  background: radial-gradient(ellipse 130% 60% at 50% -5%, rgba(124, 58, 237, 0.2) 0%, transparent 70%);
  pointer-events: none;
  z-index: 0;
}

.sidebar-sub {
  color: rgba(167, 139, 250, 0.45);
}

.sidebar-divider {
  height: 1px;
  background: linear-gradient(to right, transparent, rgba(139, 92, 246, 0.18), transparent);
}

/* Logo icon */
.logo-icon {
  background: linear-gradient(135deg, #7c3aed 0%, #0891b2 100%);
  box-shadow: 0 4px 14px rgba(124, 58, 237, 0.45), 0 0 0 1px rgba(255, 255, 255, 0.06) inset;
}

/* Nav items */
.nav-active {
  background: linear-gradient(135deg, rgba(124, 58, 237, 0.88) 0%, rgba(91, 33, 182, 0.8) 100%);
  color: white;
  box-shadow: 0 4px 16px rgba(124, 58, 237, 0.32), inset 0 1px 0 rgba(255, 255, 255, 0.08);
}

.nav-inactive {
  color: rgba(167, 139, 250, 0.6);
}
.nav-inactive:hover {
  background: rgba(255, 255, 255, 0.05);
  color: rgba(237, 233, 254, 0.88);
}

/* User card */
.user-card {
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid rgba(139, 92, 246, 0.1);
}

.user-avatar {
  background: linear-gradient(135deg, #7c3aed 0%, #0891b2 100%);
  box-shadow: 0 2px 8px rgba(124, 58, 237, 0.35);
}

.logout-btn {
  color: rgba(139, 92, 246, 0.45);
}
.logout-btn:hover {
  color: #f87171;
  background: rgba(239, 68, 68, 0.1);
}

.powered-text {
  color: rgba(139, 92, 246, 0.22);
}

/* Mobile header */
.mobile-header {
  background: white;
  border-color: rgba(139, 92, 246, 0.08);
}

/* Footer */
.app-footer {
  background: white;
  border-color: rgba(139, 92, 246, 0.08);
  color: rgba(139, 92, 246, 0.35);
}

/* Transitions */
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
