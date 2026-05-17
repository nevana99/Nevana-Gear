<template>
  <RouterView />
  <AppToast />
  <AppConfirmDialog />
</template>

<script setup lang="ts">
import AppToast from '@/core/components/AppToast.vue'
import AppConfirmDialog from '@/core/components/AppConfirmDialog.vue'
</script>
