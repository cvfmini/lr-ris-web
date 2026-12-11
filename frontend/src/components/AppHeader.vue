<template>
  <header class="app-header">
    <div class="header-container">
      <div class="brand">
        <span class="logo-icon">⚡</span>
        <div>
          <h1 class="brand-title">КИПиА · Казанская ТЭЦ-1</h1>
          <p class="brand-subtitle">Управление поверкой и обслуживанием средств измерений</p>
        </div>
      </div>

      <nav class="nav-links">
        <router-link to="/" class="nav-btn">📋 Реестр заявок</router-link>
        <router-link v-if="auth.isDispatcher.value" to="/new" class="nav-btn primary">➕ Новая заявка</router-link>
      </nav>

      <div class="user-block">
        <template v-if="auth.isAuthenticated.value">
          <div class="user-info">
            <span class="user-name">{{ auth.user?.fullName }}</span>
            <span class="role-badge" :class="auth.user?.role?.toLowerCase()">{{ roleLabel }}</span>
          </div>
          <button @click="handleLogout" class="logout-btn">Выйти</button>
        </template>
        <template v-else>
          <router-link to="/login" class="login-btn">Вход в систему</router-link>
        </template>
      </div>
    </div>
  </header>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { auth } from '../auth/session.js'

const router = useRouter()

const roleLabel = computed(() => {
  switch (auth.user?.role) {
    case 'Dispatcher': return 'Диспетчер цеха'
    case 'Engineer': return 'Инженер-метролог'
    case 'Supervisor': return 'Главный метролог'
    case 'Admin': return 'Администратор'
    default: return 'Сотрудник'
  }
})

function handleLogout() {
  auth.logout()
  router.push('/login')
}
</script>

<style scoped>
.app-header {
  background-color: #1e293b;
  color: #f8fafc;
  padding: 12px 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.15);
}
.header-container {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
}
.brand {
  display: flex;
  align-items: center;
  gap: 12px;
}
.logo-icon {
  font-size: 28px;
}
.brand-title {
  margin: 0;
  font-size: 1.15rem;
  font-weight: 700;
  color: #38bdf8;
}
.brand-subtitle {
  margin: 0;
  font-size: 0.75rem;
  color: #94a3b8;
}
.nav-links {
  display: flex;
  gap: 12px;
}
.nav-btn {
  text-decoration: none;
  color: #e2e8f0;
  padding: 8px 14px;
  border-radius: 6px;
  font-size: 0.9rem;
  font-weight: 500;
  transition: background-color 0.15s;
}
.nav-btn:hover {
  background-color: #334155;
}
.nav-btn.primary {
  background-color: #0284c7;
  color: #ffffff;
}
.nav-btn.primary:hover {
  background-color: #0369a1;
}
.user-block {
  display: flex;
  align-items: center;
  gap: 16px;
}
.user-info {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.user-name {
  font-size: 0.85rem;
  font-weight: 600;
}
.role-badge {
  font-size: 0.7rem;
  padding: 2px 8px;
  border-radius: 10px;
  margin-top: 2px;
  font-weight: bold;
}
.role-badge.dispatcher { background-color: #0284c7; color: white; }
.role-badge.engineer { background-color: #10b981; color: white; }
.role-badge.supervisor { background-color: #8b5cf6; color: white; }
.role-badge.admin { background-color: #ef4444; color: white; }

.logout-btn, .login-btn {
  background-color: transparent;
  color: #cbd5e1;
  border: 1px solid #475569;
  padding: 6px 12px;
  border-radius: 6px;
  cursor: pointer;
  text-decoration: none;
  font-size: 0.85rem;
  transition: all 0.15s;
}
.logout-btn:hover, .login-btn:hover {
  background-color: #e2e8f0;
  color: #0f172a;
}
</style>
