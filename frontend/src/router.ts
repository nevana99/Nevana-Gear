import { createRouter, createWebHistory } from 'vue-router'
import { getToken } from '@/core/shared/auth'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: () => import('@/pages/auth/LoginPage.vue'),
      meta: { public: true }
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/pages/auth/RegisterPage.vue'),
      meta: { public: true }
    },
    {
      path: '/forgot-password',
      name: 'forgot-password',
      component: () => import('@/pages/auth/ForgotPasswordPage.vue'),
      meta: { public: true }
    },
    {
      path: '/',
      component: () => import('@/core/components/AppLayout.vue'),
      redirect: '/dashboard',
      children: [
        {
          path: 'dashboard',
          name: 'dashboard',
          component: () => import('@/pages/DashboardPage.vue')
        },
        {
          path: 'storage-locations',
          name: 'storage-locations',
          component: () => import('@/pages/StorageLocationsPage.vue')
        },
        {
          path: 'tools',
          name: 'tools',
          component: () => import('@/pages/ToolsPage.vue')
        },
        {
          path: 'collaborators',
          name: 'collaborators',
          component: () => import('@/pages/CollaboratorsPage.vue')
        },
        {
          path: 'reports',
          name: 'reports',
          component: () => import('@/pages/ReportsPage.vue')
        }
      ]
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/'
    }
  ]
})

router.beforeEach((to) => {
  const token = getToken()
  if (!to.meta.public && !token) return { name: 'login' }
  if (to.meta.public && token) return { name: 'dashboard' }
})
