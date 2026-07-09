<script setup lang="ts">
import { watch } from 'vue'
import { useErrorToast } from '@/composables/useErrorToast'

const { problem, clearError } = useErrorToast()

let timer: ReturnType<typeof setTimeout> | undefined

watch(problem, (value) => {
  clearTimeout(timer)
  if (value) {
    timer = setTimeout(clearError, 7000)
  }
})
</script>

<template>
  <Transition name="fade">
    <div v-if="problem" class="error-banner" role="alert">
      <div class="error-banner__header">
        <p class="error-banner__title">{{ problem.title }}</p>
        <button class="error-banner__close" aria-label="Dismiss" @click="clearError">✕</button>
      </div>
      <p v-if="problem.detail" class="error-banner__detail">{{ problem.detail }}</p>
      <ul v-if="problem.errors" class="error-banner__errors">
        <li v-for="(messages, field) in problem.errors" :key="field">
          <strong>{{ field }}:</strong> {{ messages.join(', ') }}
        </li>
      </ul>
    </div>
  </Transition>
</template>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.15s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
