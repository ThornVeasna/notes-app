<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const usernameOrEmail = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()

async function handleSubmit() {
  error.value = ''
  loading.value = true
  try {
    await auth.login(usernameOrEmail.value, password.value)
    const redirect = (route.query.redirect as string) || '/'
    router.push(redirect)
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Could not sign in. Check your details and try again.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="min-h-screen flex items-center justify-center px-5">
    <div class="w-full max-w-sm">
      <h1 class="font-display text-3xl mb-1">Welcome back</h1>
      <p class="text-ink/60 mb-8">Sign in to see your notes.</p>

      <form @submit.prevent="handleSubmit" class="space-y-4">
        <div>
          <label class="block text-sm font-medium mb-1.5" for="usernameOrEmail">Username or email</label>
          <input
            id="usernameOrEmail"
            v-model="usernameOrEmail"
            type="text"
            required
            autocomplete="username"
            class="w-full px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
          />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1.5" for="password">Password</label>
          <input
            id="password"
            v-model="password"
            type="password"
            required
            autocomplete="current-password"
            class="w-full px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
          />
        </div>

        <p v-if="error" class="text-sm text-red-600">{{ error }}</p>

        <button
          type="submit"
          :disabled="loading"
          class="w-full py-2.5 rounded-lg bg-accent text-white font-medium hover:bg-accent/90 transition-colors disabled:opacity-60"
        >
          {{ loading ? 'Signing in…' : 'Sign in' }}
        </button>
      </form>

      <p class="text-sm text-ink/60 mt-6">
        Don't have an account?
        <router-link to="/register" class="text-accent font-medium hover:underline">Create one</router-link>
      </p>
    </div>
  </div>
</template>
