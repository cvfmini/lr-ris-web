<template>
  <div class="form-container">
    <div class="form-card">
      <div class="card-header">
        <router-link to="/" class="back-link">← Вернуться к реестру</router-link>
        <h2 class="form-title">Регистрация заявки на поверку прибора КИПиА</h2>
        <p class="form-subtitle">Заполните поля формы для передачи прибора в Службу измерений и испытаний</p>
      </div>

      <form @submit.prevent="handleSubmit" class="request-form">
        <div v-if="serverError" class="alert alert-danger">
          {{ serverError }}
        </div>

        <!-- 1. Позиция / Наименование прибора -->
        <div class="form-group">
          <label for="title">
            Позиция и наименование средства измерения (СИ) <span class="required">*</span>
          </label>
          <input
            id="title"
            v-model="form.title"
            type="text"
            placeholder="Например: Манометр МП-4У поз. М-104 (питательный узел)"
            :class="{ 'input-error': errors.title }"
          />
          <span v-if="errors.title" class="field-error">{{ errors.title }}</span>
          <span class="field-hint">От 5 до 120 символов</span>
        </div>

        <!-- 2. Справочник: Производственный цех -->
        <div class="form-group">
          <label for="workshop">
            Технологический цех / участок ТЭЦ <span class="required">*</span>
          </label>
          <select
            id="workshop"
            v-model.number="form.workshopId"
            :class="{ 'input-error': errors.workshopId }"
          >
            <option :value="0">-- Выберите производственный цех --</option>
            <option v-for="ws in workshops" :key="ws.id" :value="ws.id">
              {{ ws.name }} ({{ ws.code }})
            </option>
          </select>
          <span v-if="errors.workshopId" class="field-error">{{ errors.workshopId }}</span>
        </div>

        <!-- 3. Описание поверки -->
        <div class="form-group">
          <label for="desc">
            Технические характеристики и описание дефекта / поверки <span class="required">*</span>
          </label>
          <textarea
            id="desc"
            v-model="form.description"
            rows="4"
            placeholder="Укажите тип поверки (периодическая/внеплановая), метрологический диапазон, класс точности, причину снятия прибора..."
            :class="{ 'input-error': errors.description }"
          ></textarea>
          <span v-if="errors.description" class="field-error">{{ errors.description }}</span>
          <span class="field-hint">Не менее 10 символов</span>
        </div>

        <div class="form-actions">
          <button type="button" @click="$router.push('/')" class="btn btn-secondary">
            Отмена
          </button>
          <button type="submit" :disabled="submitting" class="btn btn-primary">
            {{ submitting ? 'Регистрация...' : 'Подать заявку' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { api } from '../api/client.js'

const router = useRouter()
const workshops = ref([])
const submitting = ref(false)
const serverError = ref(null)

const form = ref({
  title: '',
  workshopId: 0,
  description: ''
})

const errors = ref({
  title: '',
  workshopId: '',
  description: ''
})

onMounted(async () => {
  try {
    workshops.value = await api.getWorkshops()
  } catch (err) {
    serverError.value = `Ошибка загрузки цехов: ${err.message}`
  }
})

function validate() {
  let valid = true
  errors.value = { title: '', workshopId: '', description: '' }

  const trimmedTitle = form.value.title.trim()
  if (!trimmedTitle) {
    errors.value.title = 'Обязательное поле для заполнения.'
    valid = false
  } else if (trimmedTitle.length < 5 || trimmedTitle.length > 120) {
    errors.value.title = 'Длина наименования должна быть от 5 до 120 символов.'
    valid = false
  }

  if (!form.value.workshopId || form.value.workshopId <= 0) {
    errors.value.workshopId = 'Выберите цех из выпадающего списка.'
    valid = false
  }

  const trimmedDesc = form.value.description.trim()
  if (!trimmedDesc) {
    errors.value.description = 'Описание обязательно к заполнению.'
    valid = false
  } else if (trimmedDesc.length < 10) {
    errors.value.description = 'Описание должно содержать не менее 10 символов.'
    valid = false
  }

  return valid
}

async function handleSubmit() {
  serverError.value = null
  if (!validate()) return

  submitting.value = true
  try {
    await api.createRequest({
      title: form.value.title.trim(),
      workshopId: form.value.workshopId,
      description: form.value.description.trim()
    })
    router.push('/')
  } catch (err) {
    serverError.value = err.message
  } finally {
    submitting.value = false
  }
}
</script>

<style scoped>
.form-container {
  max-width: 680px;
  margin: 36px auto;
  padding: 0 20px;
}
.form-card {
  background: white;
  border-radius: 8px;
  padding: 32px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.08);
}
.card-header {
  margin-bottom: 24px;
}
.back-link {
  color: #0284c7;
  text-decoration: none;
  font-size: 0.85rem;
  font-weight: 500;
  display: inline-block;
  margin-bottom: 12px;
}
.back-link:hover { text-decoration: underline; }
.form-title {
  margin: 0;
  font-size: 1.4rem;
  color: #0f172a;
}
.form-subtitle {
  margin: 6px 0 0 0;
  font-size: 0.85rem;
  color: #64748b;
}
.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 20px;
}
.form-group label {
  font-size: 0.85rem;
  font-weight: 600;
  color: #334155;
  margin-bottom: 6px;
}
.required { color: #ef4444; }
.form-group input, .form-group select, .form-group textarea {
  padding: 10px 14px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
  font-family: inherit;
  background-color: #f8fafc;
}
.form-group input:focus, .form-group select:focus, .form-group textarea:focus {
  outline: none;
  border-color: #0284c7;
  background-color: white;
}
.input-error {
  border-color: #ef4444 !important;
  background-color: #fff5f5 !important;
}
.field-error {
  color: #ef4444;
  font-size: 0.8rem;
  margin-top: 4px;
}
.field-hint {
  color: #94a3b8;
  font-size: 0.75rem;
  margin-top: 4px;
}
.alert {
  padding: 12px 16px;
  border-radius: 6px;
  font-size: 0.9rem;
  margin-bottom: 20px;
}
.alert-danger { background-color: #fee2e2; color: #b91c1c; border-left: 4px solid #ef4444; }
.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 24px;
}
.btn {
  padding: 10px 20px;
  border-radius: 6px;
  border: none;
  font-weight: 600;
  cursor: pointer;
  font-size: 0.95rem;
}
.btn-primary { background: #0284c7; color: white; }
.btn-primary:hover:not(:disabled) { background: #0369a1; }
.btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }
.btn-secondary { background: #e2e8f0; color: #334155; }
.btn-secondary:hover { background: #cbd5e1; }
</style>
