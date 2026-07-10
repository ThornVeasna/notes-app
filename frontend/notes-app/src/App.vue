<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()

const isAuthenticated = computed(() => auth.isAuthenticated)

function handleLogout() {
  auth.logout()
  router.push({ name: 'login' })
}
</script>

<template>
  <div class="min-h-screen flex flex-col">
    <header v-if="isAuthenticated" class="border-b border-ink/10 bg-paper/80 backdrop-blur sticky top-0 z-10">
      <div class="max-w-3xl mx-auto px-5 py-4 flex items-center justify-between">
        <router-link to="/" class="font-display text-xl tracking-tight">Notes</router-link>
        <div class="flex items-center gap-4 text-sm">
          <span class="text-ink/60">{{ auth.user?.username }}</span>
          <button
            @click="handleLogout"
            class="px-3 py-1.5 rounded-md border border-ink/15 hover:bg-ink/5 transition-colors"
          >
            Log out
          </button>
        </div>
      </div>
    </header>

    <main class="flex-1">
      <router-view />
    </main>
  </div>
</template>
