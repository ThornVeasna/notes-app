import { defineStore } from 'pinia'
import api from '@/services/api'
import type { AuthResponse, User } from '@/types'

interface AuthState {
  user: User | null
  token: string | null
}

export const useAuthStore = defineStore('auth', {
  state: (): AuthState => ({
    user: JSON.parse(localStorage.getItem('notes_user') || 'null'),
    token: localStorage.getItem('notes_token')
  }),

  getters: {
    isAuthenticated: (state) => !!state.token
  },

  actions: {
    persist(response: AuthResponse) {
      this.user = response.user
      this.token = response.token
      localStorage.setItem('notes_token', response.token)
      localStorage.setItem('notes_user', JSON.stringify(response.user))
    },

    async login(usernameOrEmail: string, password: string) {
      const { data } = await api.post<AuthResponse>('/auth/login', { usernameOrEmail, password })
      this.persist(data)
    },

    async register(username: string, email: string, password: string) {
      const { data } = await api.post<AuthResponse>('/auth/register', { username, email, password })
      this.persist(data)
    },

    logout() {
      this.user = null
      this.token = null
      localStorage.removeItem('notes_token')
      localStorage.removeItem('notes_user')
    }
  }
})
