<template>
  <div class="page-container">
    <div class="page-header">
      <div>
        <h2 class="page-title">Реестр заявок на поверку и ТО КИПиА</h2>
        <p class="page-desc">Казанская ТЭЦ-1 · Служба измерений, наладки и испытаний</p>
      </div>
      <router-link v-if="auth.isDispatcher.value" to="/new" class="btn btn-primary">
        ➕ Подать новую заявку
      </router-link>
    </div>

    <!-- Фильтры реестра -->
    <div class="filters-card">
      <div class="filter-group">
        <label for="filter-status">Статус заявки:</label>
        <select id="filter-status" v-model="filters.status" @change="loadRequests">
          <option value="">Все статусы</option>
          <option value="New">Новые</option>
          <option value="InProgress">В работе</option>
          <option value="Closed">Закрытые</option>
          <option value="Cancelled">Отмененные</option>
        </select>
      </div>

      <div class="filter-group">
        <label for="filter-workshop">Производственный цех:</label>
        <select id="filter-workshop" v-model="filters.workshopId" @change="loadRequests">
          <option value="">Все цеха ТЭЦ</option>
          <option v-for="ws in workshops" :key="ws.id" :value="ws.id">
            {{ ws.name }}
          </option>
        </select>
      </div>

      <button @click="resetFilters" class="btn btn-secondary">Сбросить фильтры</button>
    </div>

    <!-- Состояния экрана: Loading / Error / Empty / Data -->
    <div v-if="loading" class="state-box loading-box">
      <div class="spinner"></div>
      <p>Загрузка реестра заявок...</p>
    </div>

    <div v-else-if="error" class="state-box error-box">
      <h3>⚠ Ошибка загрузки</h3>
      <p>{{ error }}</p>
      <button @click="loadRequests" class="btn btn-primary">Повторить попытку</button>
    </div>

    <div v-else-if="requests.length === 0" class="state-box empty-box">
      <p class="empty-icon">📂</p>
      <h3>Заявок не найдено</h3>
      <p>По выбранным критериям фильтрации записей нет.</p>
    </div>

    <div v-else>
      <RequestTable 
        :requests="requests" 
        :engineers="engineers" 
        @assign="handleAssign"
        @status-change="handleStatusChange"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { api } from '../api/client.js'
import { auth } from '../auth/session.js'
import RequestTable from '../components/RequestTable.vue'

const requests = ref([])
const workshops = ref([])
const engineers = ref([])
const loading = ref(true)
const error = ref(null)

const filters = ref({
  status: '',
  workshopId: ''
})

async function loadInitialData() {
  try {
    const [ws, eng] = await Promise.all([
      api.getWorkshops(),
      auth.isAuthenticated.value ? api.getEngineers() : Promise.resolve([])
    ])
    workshops.value = ws
    engineers.value = eng
  } catch (err) {
    console.error('Ошибка загрузки справочников:', err)
  }
}

async function loadRequests() {
  loading.value = true
  error.value = null
  try {
    requests.value = await api.getRequests(filters.value)
  } catch (err) {
    error.value = err.message
  } finally {
    loading.value = false
  }
}

function resetFilters() {
  filters.value.status = ''
  filters.value.workshopId = ''
  loadRequests()
}

async function handleAssign(requestId, assigneeUserId) {
  try {
    await api.assignRequest(requestId, assigneeUserId)
    await loadRequests()
  } catch (err) {
    alert(`Ошибка назначения: ${err.message}`)
  }
}

async function handleStatusChange(requestId, newStatus) {
  try {
    await api.updateStatus(requestId, newStatus)
    await loadRequests()
  } catch (err) {
    alert(`Ошибка обновления статуса: ${err.message}`)
  }
}

onMounted(async () => {
  await loadInitialData()
  await loadRequests()
})
</script>

<style scoped>
.page-container {
  max-width: 1200px;
  margin: 24px auto;
  padding: 0 20px;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}
.page-title {
  margin: 0;
  font-size: 1.5rem;
  color: #0f172a;
}
.page-desc {
  margin: 4px 0 0 0;
  font-size: 0.9rem;
  color: #64748b;
}
.filters-card {
  display: flex;
  gap: 16px;
  align-items: flex-end;
  background: white;
  padding: 16px 20px;
  border-radius: 8px;
  margin-bottom: 20px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.06);
}
.filter-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.filter-group label {
  font-size: 0.8rem;
  font-weight: 600;
  color: #475569;
}
.filter-group select {
  padding: 8px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.9rem;
  background: #f8fafc;
}
.btn {
  padding: 8px 16px;
  border-radius: 6px;
  border: none;
  font-weight: 500;
  cursor: pointer;
  text-decoration: none;
  display: inline-flex;
  align-items: center;
  gap: 6px;
  transition: all 0.15s;
}
.btn-primary { background: #0284c7; color: white; }
.btn-primary:hover { background: #0369a1; }
.btn-secondary { background: #e2e8f0; color: #334155; }
.btn-secondary:hover { background: #cbd5e1; }

.state-box {
  background: white;
  border-radius: 8px;
  padding: 40px;
  text-align: center;
  box-shadow: 0 1px 3px rgba(0,0,0,0.06);
}
.spinner {
  border: 4px solid #f3f3f3;
  border-top: 4px solid #0284c7;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  animation: spin 1s linear infinite;
  margin: 0 auto 12px;
}
@keyframes spin { 0% { transform: rotate(0deg); } 100% { transform: rotate(360deg); } }
.empty-icon { font-size: 48px; margin: 0; }
.error-box { border-left: 4px solid #ef4444; }
</style>
