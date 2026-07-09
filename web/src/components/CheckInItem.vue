<script setup lang="ts">
import type { CheckIn } from '@/api/types'
import { formatDateTime } from '@/lib/date'

defineProps<{ checkIn: CheckIn }>()
</script>

<template>
  <li class="check-in">
    <div class="check-in__row">
      <span class="check-in__progress-label">{{ checkIn.progressPercent }}%</span>
      <time class="check-in__time">{{ formatDateTime(checkIn.createdOn) }}</time>
    </div>
    <div class="check-in__bar">
      <div class="check-in__bar-fill" :style="{ width: `${checkIn.progressPercent}%` }" />
    </div>
    <p class="check-in__note">{{ checkIn.note }}</p>
  </li>
</template>

<style scoped>
.check-in {
  position: relative;
  padding: 12px 0 12px 24px;
  border-bottom: 1px solid var(--color-border);
}
.check-in:last-child {
  border-bottom: none;
}

/* Timeline dot marking this entry. */
.check-in::before {
  content: '';
  position: absolute;
  left: 2px;
  top: 18px;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--color-primary);
  z-index: 1;
}

/* Connector line down to the next entry's dot. */
.check-in::after {
  content: '';
  position: absolute;
  left: 5px;
  top: 22px;
  bottom: -12px;
  width: 2px;
  background: var(--color-border);
}
.check-in:last-child::after {
  display: none;
}

.check-in__row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 6px;
}

.check-in__progress-label {
  font-weight: 700;
  font-size: 13px;
  color: var(--color-primary);
}

.check-in__time {
  font-size: 12px;
  color: var(--color-text-faint);
}

.check-in__bar {
  height: 8px;
  border-radius: var(--radius-full);
  background: var(--color-border);
  overflow: hidden;
  margin-bottom: 8px;
}

.check-in__bar-fill {
  height: 100%;
  background: var(--color-primary);
  border-radius: var(--radius-full);
  transition: width 0.2s ease;
}

@media (prefers-reduced-motion: reduce) {
  .check-in__bar-fill {
    transition: none;
  }
}

.check-in__note {
  font-size: 14px;
  color: var(--color-text);
}
</style>
