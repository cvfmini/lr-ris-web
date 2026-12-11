// Управление состоянием авторизации и токеном JWT в sessionStorage
import { reactive, computed } from 'vue'

const TOKEN_KEY = 'tatenergo_kip_token'
const USER_KEY = 'tatenergo_kip_user'

const state = reactive({
  token: sessionStorage.getItem(TOKEN_KEY) || null,
  user: JSON.parse(sessionStorage.getItem(USER_KEY) || 'null')
})

export const auth = {
  get token() {
    return state.token
  },
  get user() {
    return state.user
  },
  isAuthenticated: computed(() => !!state.token),
  isDispatcher: computed(() => state.user?.role === 'Dispatcher' || state.user?.role === 'Admin'),
  isEngineer: computed(() => state.user?.role === 'Engineer'),
  isSupervisor: computed(() => state.user?.role === 'Supervisor'),
  isAdmin: computed(() => state.user?.role === 'Admin'),

  login(token, user) {
    state.token = token
    state.user = user
    sessionStorage.setItem(TOKEN_KEY, token)
    sessionStorage.setItem(USER_KEY, JSON.stringify(user))
  },

  logout() {
    state.token = null
    state.user = null
    sessionStorage.removeItem(TOKEN_KEY)
    sessionStorage.removeItem(USER_KEY)
  }
}
