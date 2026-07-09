<script setup lang="ts">
import type { RouteLocationRaw } from 'vue-router'

defineProps<{
  items: Array<{ label: string; to?: RouteLocationRaw }>
}>()
</script>

<template>
  <nav class="breadcrumbs" aria-label="Breadcrumb">
    <template v-for="(item, index) in items" :key="index">
      <RouterLink v-if="item.to" :to="item.to">{{ item.label }}</RouterLink>
      <span v-else>{{ item.label }}</span>
      <span v-if="index < items.length - 1" class="sep">/</span>
    </template>
  </nav>
</template>
