import { createRouter, createWebHistory } from 'vue-router'
import RequestList from './pages/RequestList.vue'
import RequestNew from './pages/RequestNew.vue'
import Login from './pages/Login.vue'
import { auth } from './auth/session.js'

const routes = [
  {
    path: '/',
    name: 'RequestList',
    component: RequestList
  },
  {
    path: '/new',
    name: 'RequestNew',
    component: RequestNew,
    meta: { requiresAuth: true, requiresDispatcher: true }
  },
  {
    path: '/login',
    name: 'Login',
    component: Login
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/'
  }
]

export const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  if (to.meta.requiresAuth && !auth.isAuthenticated.value) {
    next({ path: '/login', query: { redirect: to.fullPath } })
  } else {
    next()
  }
})
