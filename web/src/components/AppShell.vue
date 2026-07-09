<script setup lang="ts">
import ErrorBanner from './ErrorBanner.vue'
</script>

<template>
  <div class="app-shell">
    <a class="skip-link" href="#main-content">Skip to content</a>
    <div class="app-shell__accent" aria-hidden="true"></div>
    <header class="app-bar">
      <div class="app-bar__inner">
        <RouterLink to="/" class="app-bar__brand">
          <span class="app-bar__logo" aria-hidden="true">◎</span>
          <span class="app-bar__brand-text">Goal Tracker</span>
        </RouterLink>
        <nav class="app-bar__nav">
          <RouterLink to="/" class="app-bar__nav-link">Overview</RouterLink>
          <RouterLink :to="{ name: 'teams' }" class="app-bar__nav-link">Teams</RouterLink>
        </nav>
      </div>
    </header>
    <main id="main-content" tabindex="-1">
      <RouterView />
    </main>
    <ErrorBanner />
  </div>
</template>

<style scoped>
.skip-link {
  position: absolute;
  top: -48px;
  left: 8px;
  z-index: 1000;
  background: var(--color-primary);
  color: #fff;
  padding: 10px 16px;
  border-radius: var(--radius-sm);
  transition: top 0.15s ease;
}
.skip-link:focus {
  top: 8px;
  text-decoration: none;
}
@media (prefers-reduced-motion: reduce) {
  .skip-link {
    transition: none;
  }
}

.app-shell__accent {
  height: 3px;
  background: linear-gradient(90deg, var(--color-primary), #7c3aed);
}

main:focus-visible {
  outline: 2px solid var(--color-focus-ring);
  outline-offset: -2px;
}

.app-bar {
  background: var(--color-surface);
  border-bottom: 1px solid var(--color-border);
}

.app-bar__inner {
  max-width: 960px;
  margin: 0 auto;
  padding: 14px 24px;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.app-bar__brand {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 700;
  font-size: 16px;
  color: var(--color-text);
}
.app-bar__brand:hover {
  text-decoration: none;
  color: var(--color-primary);
}

.app-bar__logo {
  display: inline-flex;
  color: var(--color-primary);
  font-size: 18px;
}

.app-bar__nav {
  display: flex;
  gap: 4px;
}

.app-bar__nav-link {
  position: relative;
  padding: 6px 12px;
  border-radius: var(--radius-sm);
  font-size: 14px;
  font-weight: var(--font-weight-semibold);
  color: var(--color-text-muted);
  text-decoration: none;
}
.app-bar__nav-link:hover {
  background: var(--color-primary-bg);
  color: var(--color-primary);
  text-decoration: none;
}
.app-bar__nav-link.router-link-exact-active {
  background: var(--color-primary-bg);
  color: var(--color-primary);
}
.app-bar__nav-link.router-link-exact-active::after {
  content: '';
  position: absolute;
  left: 8px;
  right: 8px;
  bottom: 0;
  height: 2px;
  border-radius: 1px;
  background: var(--color-primary);
}

@media (max-width: 380px) {
  .app-bar__brand-text {
    display: none;
  }
}
</style>
