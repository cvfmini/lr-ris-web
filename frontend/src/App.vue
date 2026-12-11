<template>
  <div class="app-root">
    <AppHeader />
    <main class="app-content">
      <router-view />
    </main>
    <footer class="app-footer">
      <div class="footer-container">
        <span>Казанский государственный энергетический университет (КГЭУ) · 2026/2027</span>
        <span>Студент: <strong>Гайнуллин Айназ Азатович</strong> · Группа: <strong>ТРИС-2-23</strong></span>
      </div>
    </footer>
  </div>
</template>

<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
  background-color: #f8fafc;
  color: #1e293b;
  min-height: 100vh;
}

.app-root {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.app-content {
  flex: 1;
}

.app-footer {
  background-color: #0f172a;
  color: #94a3b8;
  font-size: 0.8rem;
  padding: 16px 24px;
  border-top: 1px solid #1e293b;
}

.footer-container {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
}
</style>
