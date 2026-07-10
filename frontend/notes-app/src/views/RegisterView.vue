<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const username = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const error = ref('')
const loading = ref(false)

const auth = useAuthStore()
const router = useRouter()

async function handleSubmit() {
  error.value = ''

  if (password.value !== confirmPassword.value) {
    error.value = 'Passwords do not match.'
    return
  }

  loading.value = true
  try {
    await auth.register(username.value, email.value, password.value)
    router.push('/')
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Could not create your account. Please try again.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="min-h-screen flex items-center justify-center px-5">
    <div class="w-full max-w-sm">
      <h1 class="font-display text-3xl mb-1">Create an account</h1>
      <p class="text-ink/60 mb-8">Start keeping your notes in one place.</p>

      <form @submit.prevent="handleSubmit" class="space-y-4">
        <div>
          <label class="block text-sm font-medium mb-1.5" for="username">Username</label>
          <input
            id="username"
            v-model="username"
            type="text"
            required
            maxlength="50"
            autocomplete="username"
            class="w-full px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
          />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1.5" for="email">Email</label>
          <input
            id="email"
            v-model="email"
            type="email"
            required
            autocomplete="email"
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
            minlength="6"
            autocomplete="new-password"
            class="w-full px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
          />
          <p class="text-xs text-ink/50 mt-1">At least 6 characters.</p>
        </div>
        <div>
          <label class="block text-sm font-medium mb-1.5" for="confirmPassword">Confirm password</label>
          <input
            id="confirmPassword"
            v-model="confirmPassword"
            type="password"
            required
            minlength="6"
            autocomplete="new-password"
            class="w-full px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
          />
        </div>

        <p v-if="error" class="text-sm text-red-600">{{ error }}</p>

        <button
          type="submit"
          :disabled="loading"
          class="w-full py-2.5 rounded-lg bg-accent text-white font-medium hover:bg-accent/90 transition-colors disabled:opacity-60"
        >
          {{ loading ? 'Creating account…' : 'Create account' }}
        </button>
      </form>

      <p class="text-sm text-ink/60 mt-6">
        Already have an account?
        <router-link to="/login" class="text-accent font-medium hover:underline">Sign in</router-link>
      </p>
    </div>
  </div>
</template>
