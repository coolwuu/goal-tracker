<script setup lang="ts">
withDefaults(defineProps<{ icon?: string; title: string; hint?: string; dense?: boolean }>(), {
  icon: '○',
  dense: false,
})
</script>

<template>
  <div class="state-block" :class="{ 'state-block--dense': dense }">
    <div v-if="!dense" class="state-block__icon" aria-hidden="true">{{ icon }}</div>
    <p><strong>{{ title }}</strong></p>
    <p v-if="hint">{{ hint }}</p>
    <slot />
  </div>
</template>
