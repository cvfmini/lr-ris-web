<template>
  <div class="table-container">
    <table class="requests-table">
      <thead>
        <tr>
          <th>№</th>
          <th>Прибор / Позиция</th>
          <th>Цех</th>
          <th>Статус</th>
          <th>Заявитель</th>
          <th>Ответственный метролог</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="req in requests" :key="req.id" :class="'row-' + req.status.toLowerCase()">
          <td class="req-number">№{{ req.number }}</td>
          <td class="req-title-cell">
            <div class="req-title">{{ req.title }}</div>
            <div class="req-desc">{{ req.description }}</div>
          </td>
          <td>
            <span class="workshop-tag">{{ req.workshopName }}</span>
          </td>
          <td>
            <span class="status-badge" :class="'status-' + req.status.toLowerCase()">
              {{ formatStatus(req.status) }}
            </span>
          </td>
          <td class="req-creator">{{ req.createdByFullName }}</td>
          <td>
            <div v-if="req.status === 'New' && canAssign" class="assign-form">
              <select v-model="selectedAssignees[req.id]" class="assign-select">
                <option :value="null">-- Выберите метролога --</option>
                <option v-for="eng in engineers" :key="eng.id" :value="eng.id">
                  {{ eng.fullName }}
                </option>
              </select>
              <button 
                @click="onAssign(req.id)" 
                :disabled="!selectedAssignees[req.id]" 
                class="btn btn-sm btn-assign"
              >
                Назначить
              </button>
            </div>
            <div v-else>
              <span v-if="req.assigneeFullName" class="assignee-name">
                🔧 {{ req.assigneeFullName }}
              </span>
              <span v-else class="text-muted">Не назначен</span>
            </div>
          </td>
          <td class="actions-cell">
            <!-- Инженер: Взять в работу -->
            <button 
              v-if="req.status === 'New' && canStart(req)" 
              @click="$emit('status-change', req.id, 'InProgress')" 
              class="btn btn-sm btn-work"
            >
              Взять в работу
            </button>

            <!-- Инженер: Завершить поверку -->
            <button 
              v-if="req.status === 'InProgress' && canClose(req)" 
              @click="$emit('status-change', req.id, 'Closed')" 
              class="btn btn-sm btn-close"
            >
              Завершить
            </button>

            <!-- Диспетчер / Админ: Отменить -->
            <button 
              v-if="(req.status === 'New' || req.status === 'InProgress') && canCancel" 
              @click="$emit('status-change', req.id, 'Cancelled')" 
              class="btn btn-sm btn-cancel"
            >
              Отменить
            </button>

            <span v-if="req.status === 'Closed'" class="text-success">✔ Поверка завершена</span>
            <span v-if="req.status === 'Cancelled'" class="text-danger">✖ Заявка отозвана</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { auth } from '../auth/session.js'

const props = defineProps({
  requests: {
    type: Array,
    required: true
  },
  engineers: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['assign', 'status-change'])
const selectedAssignees = ref({})

const canAssign = auth.isDispatcher
const canCancel = auth.isDispatcher

function canStart(req) {
  if (auth.isAdmin.value) return true
  return auth.isEngineer.value && req.assigneeUserId === auth.user?.id
}

function canClose(req) {
  if (auth.isAdmin.value) return true
  return auth.isEngineer.value && req.assigneeUserId === auth.user?.id
}

function onAssign(reqId) {
  const engId = selectedAssignees.value[reqId]
  if (engId) {
    emit('assign', reqId, engId)
  }
}

function formatStatus(status) {
  switch (status) {
    case 'New': return 'Новая'
    case 'InProgress': return 'В работе'
    case 'Closed': return 'Закрыта'
    case 'Cancelled': return 'Отменена'
    default: return status
  }
}
</script>

<style scoped>
.table-container {
  overflow-x: auto;
  background: white;
  border-radius: 8px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.1);
}
.requests-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 0.9rem;
}
.requests-table th {
  background-color: #f1f5f9;
  color: #334155;
  padding: 12px 14px;
  font-weight: 600;
  border-bottom: 2px solid #e2e8f0;
}
.requests-table td {
  padding: 12px 14px;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}
.req-number {
  font-weight: 700;
  color: #0284c7;
}
.req-title-cell {
  max-width: 280px;
}
.req-title {
  font-weight: 600;
  color: #0f172a;
}
.req-desc {
  font-size: 0.8rem;
  color: #64748b;
  margin-top: 4px;
  line-height: 1.3;
}
.workshop-tag {
  display: inline-block;
  background-color: #f1f5f9;
  color: #475569;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 0.8rem;
}
.status-badge {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-weight: 600;
  font-size: 0.75rem;
}
.status-new { background-color: #e0f2fe; color: #0369a1; }
.status-inprogress { background-color: #fef3c7; color: #b45309; }
.status-closed { background-color: #dcfce7; color: #15803d; }
.status-cancelled { background-color: #fee2e2; color: #b91c1c; }

.assign-form {
  display: flex;
  gap: 6px;
  align-items: center;
}
.assign-select {
  padding: 4px 8px;
  font-size: 0.8rem;
  border: 1px solid #cbd5e1;
  border-radius: 4px;
  max-width: 170px;
}
.btn {
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: 500;
  transition: all 0.15s;
}
.btn-sm {
  padding: 5px 10px;
  font-size: 0.8rem;
}
.btn-assign { background-color: #0284c7; color: white; }
.btn-assign:hover:not(:disabled) { background-color: #0369a1; }
.btn-assign:disabled { opacity: 0.5; cursor: not-allowed; }

.btn-work { background-color: #f59e0b; color: white; margin-right: 6px; }
.btn-work:hover { background-color: #d97706; }

.btn-close { background-color: #10b981; color: white; margin-right: 6px; }
.btn-close:hover { background-color: #059669; }

.btn-cancel { background-color: #ef4444; color: white; }
.btn-cancel:hover { background-color: #dc2626; }

.text-muted { color: #94a3b8; font-style: italic; }
.text-success { color: #16a34a; font-weight: 600; font-size: 0.8rem; }
.text-danger { color: #dc2626; font-weight: 600; font-size: 0.8rem; }
.actions-cell {
  white-space: nowrap;
}
</style>
