<script setup lang="ts">
withDefaults(defineProps<{ label?: string }>(), { label: 'Loading…' })
</script>

<template>
  <div class="state-block">
    <div class="spinner" />
    <p>{{ label }}</p>
  </div>
</template>
