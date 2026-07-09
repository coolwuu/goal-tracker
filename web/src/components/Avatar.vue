<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{ name: string; seed: string; size?: number }>(), {
  size: 32,
})

const initials = computed(() => {
  const parts = props.name.trim().split(/\s+/).filter(Boolean)
  if (parts.length === 0) return '?'
  if (parts.length === 1) return parts[0]!.charAt(0).toUpperCase()
  return (parts[0]!.charAt(0) + parts[parts.length - 1]!.charAt(0)).toUpperCase()
})

// Deterministic hash of the seed (member id/name) → one of 6 avatar colors.
// Decorative only — never used to convey goal status.
const colorVar = computed(() => {
  let hash = 0
  for (let i = 0; i < props.seed.length; i++) {
    hash = (hash * 31 + props.seed.charCodeAt(i)) >>> 0
  }
  const index = (hash % 6) + 1
  return `var(--avatar-${index})`
})
</script>

<template>
  <span
    class="avatar"
    aria-hidden="true"
    :style="{
      width: `${size}px`,
      height: `${size}px`,
      fontSize: `${Math.round(size * 0.4)}px`,
      backgroundColor: colorVar,
    }"
  >
    {{ initials }}
  </span>
</template>

<style scoped>
.avatar {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  border-radius: 50%;
  color: #fff;
  font-weight: var(--font-weight-semibold);
  user-select: none;
}
</style>
