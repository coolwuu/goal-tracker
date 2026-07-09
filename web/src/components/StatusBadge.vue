<script setup lang="ts">
import type { GoalStatus } from '@/api/types'
import { GOAL_STATUS_BADGE, GOAL_STATUS_ICON, GOAL_STATUS_LABEL } from '@/lib/goalStatus'

const props = withDefaults(defineProps<{ status: GoalStatus; size?: 'sm' | 'lg' }>(), {
  size: 'sm',
})
</script>

<template>
  <span class="badge" :class="[`badge--${GOAL_STATUS_BADGE[props.status]}`, size === 'lg' ? 'badge--lg' : '']">
    <span class="badge__icon" aria-hidden="true">{{ GOAL_STATUS_ICON[props.status] }}</span>
    {{ GOAL_STATUS_LABEL[props.status] }}
  </span>
</template>
