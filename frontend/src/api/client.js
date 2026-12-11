// Модуль работы с REST API
import { auth } from '../auth/session.js'

const BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

// Проверка параметра ?api=mock для демонстрации ЛР6
const isMockMode = new URLSearchParams(window.location.search).get('api') === 'mock'

// Локальное mock-хранилище на случай ?api=mock
let mockRequests = [
  {
    id: 1,
    number: 101,
    title: 'Манометр питательного узла МП-4У (поз. М-101)',
    description: 'Плановая периодическая поверка на грузопоршневом манометре МП-60.',
    workshopId: 1,
    workshopName: 'Котельный цех №1',
    status: 'New',
    createdByUserId: 1,
    createdByFullName: 'Сабиров И.А. (Диспетчер КТЦ-1)',
    assigneeUserId: null,
    assigneeFullName: null,
    createdAt: new Date(Date.now() - 3600000 * 24).toISOString(),
    updatedAt: new Date(Date.now() - 3600000 * 24).toISOString()
  },
  {
    id: 2,
    number: 102,
    title: 'Датчик разности давлений Метран-150 (поз. ДР-204)',
    description: 'Внеплановая калибровка расходомера пара турбины ТГ-1.',
    workshopId: 2,
    workshopName: 'Турбинный цех №1',
    status: 'InProgress',
    createdByUserId: 1,
    createdByFullName: 'Сабиров И.А. (Диспетчер КТЦ-1)',
    assigneeUserId: 2,
    assigneeFullName: 'Гайнуллин А.А. (Инженер-метролог)',
    createdAt: new Date(Date.now() - 3600000 * 12).toISOString(),
    updatedAt: new Date(Date.now() - 3600000 * 2).toISOString()
  }
]

async function request(endpoint, options = {}) {
  const url = `${BASE_URL}${endpoint}`
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {})
  }

  if (auth.token) {
    headers['Authorization'] = `Bearer ${auth.token}`
  }

  const res = await fetch(url, { ...options, headers })

  if (res.status === 401) {
    auth.logout()
    throw new Error('401: Сеанс истек или требуется авторизация.')
  }

  if (!res.ok) {
    let errText = `Ошибка сервера (HTTP ${res.status})`
    try {
      const body = await res.json()
      if (body.detail) errText = body.detail
      else if (body.title) errText = body.title
    } catch {
      errText = await res.text() || errText
    }
    throw new Error(errText)
  }

  if (res.status === 204) return null
  return await res.json()
}

export const api = {
  async login(username, password) {
    if (isMockMode) {
      const mockUser = { id: 1, username, fullName: 'Демо Диспетчер (Mock)', role: 'Dispatcher' }
      auth.login('mock-jwt-token-12345', mockUser)
      return { token: 'mock-jwt-token-12345', user: mockUser }
    }
    const data = await request('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ username, password })
    })
    auth.login(data.token, data.user)
    return data
  },

  async getWorkshops() {
    if (isMockMode) {
      return [
        { id: 1, code: 'KTC-1', name: 'Котельный цех №1', building: 'Главный корпус, котельное отделение' },
        { id: 2, code: 'TTC-1', name: 'Турбинный цех №1', building: 'Главный корпус, турбинное отделение' },
        { id: 3, code: 'ETC-1', name: 'Электротехнический цех', building: 'ОРУ-110/220 кВ' },
        { id: 4, code: 'XTC-1', name: 'Химический цех (ХВО)', building: 'Корпус водоподготовки' }
      ]
    }
    return await request('/api/workshops')
  },

  async getEngineers() {
    if (isMockMode) {
      return [
        { id: 2, username: 'metrologist1', fullName: 'Гайнуллин А.А. (Инженер-метролог)', role: 'Engineer' },
        { id: 3, username: 'metrologist2', fullName: 'Фаттахов Р.М. (Мастер КИПиА)', role: 'Engineer' }
      ]
    }
    return await request('/api/auth/engineers')
  },

  async getRequests(filters = {}) {
    if (isMockMode) {
      let result = [...mockRequests]
      if (filters.status) result = result.filter(r => r.status === filters.status)
      if (filters.workshopId) result = result.filter(r => r.workshopId === Number(filters.workshopId))
      return result
    }

    const params = new URLSearchParams()
    if (filters.status) params.append('status', filters.status)
    if (filters.workshopId) params.append('workshopId', filters.workshopId)

    const query = params.toString() ? `?${params.toString()}` : ''
    return await request(`/api/instrument-requests${query}`)
  },

  async getRequestById(id) {
    if (isMockMode) {
      const found = mockRequests.find(r => r.id === Number(id))
      if (!found) throw new Error('Заявка не найдена в Mock')
      return found
    }
    return await request(`/api/instrument-requests/${id}`)
  },

  async createRequest(payload) {
    if (isMockMode) {
      const nextId = mockRequests.length + 1
      const created = {
        id: nextId,
        number: 100 + nextId,
        title: payload.title,
        description: payload.description,
        workshopId: payload.workshopId,
        workshopName: payload.workshopId === 1 ? 'Котельный цех №1' : 'Турбинный цех №1',
        status: 'New',
        createdByUserId: auth.user?.id || 1,
        createdByFullName: auth.user?.fullName || 'Диспетчер (Mock)',
        assigneeUserId: null,
        assigneeFullName: null,
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString()
      }
      mockRequests.unshift(created)
      return created
    }
    return await request('/api/instrument-requests', {
      method: 'POST',
      body: JSON.stringify(payload)
    })
  },

  async assignRequest(id, assigneeUserId) {
    if (isMockMode) {
      const r = mockRequests.find(x => x.id === Number(id))
      if (r) {
        r.assigneeUserId = assigneeUserId
        r.assigneeFullName = assigneeUserId === 2 ? 'Гайнуллин А.А. (Инженер-метролог)' : 'Фаттахов Р.М.'
      }
      return r
    }
    return await request(`/api/instrument-requests/${id}/assignee`, {
      method: 'PATCH',
      body: JSON.stringify({ assigneeUserId })
    })
  },

  async updateStatus(id, newStatus) {
    if (isMockMode) {
      const r = mockRequests.find(x => x.id === Number(id))
      if (r) r.status = newStatus
      return r
    }
    return await request(`/api/instrument-requests/${id}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ newStatus })
    })
  }
}
