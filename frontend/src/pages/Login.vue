<template>
  <div class="login-container">
    <div class="login-card">
      <div class="login-header">
        <span class="login-icon">🔐</span>
        <h2 class="login-title">Вход в систему КИПиА</h2>
        <p class="login-subtitle">Авторизация персонала Казанской ТЭЦ-1</p>
      </div>

      <div v-if="error" class="alert alert-danger">
        {{ error }}
      </div>

      <form @submit.prevent="handleLogin" class="login-form">
        <div class="form-group">
          <label for="username">Имя пользователя (логин)</label>
          <input
            id="username"
            v-model="username"
            type="text"
            autocomplete="username"
            placeholder="dispatcher1 или metrologist1"
            required
          />
        </div>

        <div class="form-group">
          <label for="password">Пароль</label>
          <input
            id="password"
            v-model="password"
            type="password"
            autocomplete="current-password"
            placeholder="••••••••••••"
            required
          />
        </div>

        <button type="submit" :disabled="loading" class="btn btn-primary submit-btn">
          {{ loading ? 'Проверка...' : 'Войти в систему' }}
        </button>
      </form>

      <!-- Быстрый выбор учетных записей для удобства проверки преподавателем -->
      <div class="demo-accounts">
        <p class="demo-title">Тестовые учетные записи (для проверки):</p>
        <div class="demo-buttons">
          <button @click="fillCreds('dispatcher1', 'Kip2026!Disp')" class="demo-btn">
            Диспетчер цеха
          </button>
          <button @click="fillCreds('metrologist1', 'Kip2026!Metro1')" class="demo-btn">
            Инженер-метролог
          </button>
          <button @click="fillCreds('supervisor', 'Kip2026!Super')" class="demo-btn">
            Главный метролог
          </button>
          <button @click="fillCreds('admin', 'Kip2026!Admin')" class="demo-btn">
            Администратор
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { api } from '../api/client.js'

const router = useRouter()
const username = ref('dispatcher1')
const password = ref('Kip2026!Disp')
const loading = ref(false)
const error = ref(null)

function fillCreds(u, p) {
  username.value = u
  password.value = p
  error.value = null
}

async function handleLogin() {
  loading.value = true
  error.value = null
  try {
    await api.login(username.value.trim(), password.value)
    router.push('/')
  } catch (err) {
    error.value = err.message
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-container {
  max-width: 440px;
  margin: 60px auto;
  padding: 0 20px;
}
.login-card {
  background: white;
  border-radius: 8px;
  padding: 32px;
  box-shadow: 0 4px 16px rgba(0,0,0,0.08);
}
.login-header {
  text-align: center;
  margin-bottom: 24px;
}
.login-icon {
  font-size: 40px;
  display: block;
  margin-bottom: 8px;
}
.login-title {
  margin: 0;
  font-size: 1.3rem;
  color: #0f172a;
}
.login-subtitle {
  margin: 4px 0 0 0;
  font-size: 0.85rem;
  color: #64748b;
}
.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 18px;
}
.form-group label {
  font-size: 0.85rem;
  font-weight: 600;
  color: #334155;
  margin-bottom: 6px;
}
.form-group input {
  padding: 10px 14px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
  background-color: #f8fafc;
}
.form-group input:focus {
  outline: none;
  border-color: #0284c7;
  background-color: white;
}
.submit-btn {
  width: 100%;
  padding: 12px;
  font-size: 1rem;
  font-weight: 600;
  background-color: #0284c7;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  margin-top: 6px;
}
.submit-btn:hover:not(:disabled) { background-color: #0369a1; }
.submit-btn:disabled { opacity: 0.6; cursor: not-allowed; }

.alert {
  padding: 12px;
  border-radius: 6px;
  font-size: 0.85rem;
  margin-bottom: 16px;
}
.alert-danger { background-color: #fee2e2; color: #b91c1c; border-left: 4px solid #ef4444; }

.demo-accounts {
  margin-top: 24px;
  padding-top: 20px;
  border-top: 1px solid #e2e8f0;
}
.demo-title {
  font-size: 0.75rem;
  color: #64748b;
  margin: 0 0 10px 0;
  text-align: center;
  text-transform: uppercase;
  font-weight: 600;
  letter-spacing: 0.5px;
}
.demo-buttons {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 8px;
}
.demo-btn {
  background-color: #f1f5f9;
  border: 1px solid #cbd5e1;
  padding: 6px 10px;
  border-radius: 4px;
  font-size: 0.75rem;
  color: #334155;
  cursor: pointer;
  transition: all 0.15s;
}
.demo-btn:hover {
  background-color: #e2e8f0;
  border-color: #94a3b8;
}
</style>
