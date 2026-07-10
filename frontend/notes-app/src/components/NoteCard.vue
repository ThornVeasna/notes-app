<script setup lang="ts">
import type { NoteSummary } from '@/types'

defineProps<{ note: NoteSummary }>()
const emit = defineEmits<{ delete: [id: number] }>()

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' })
}
</script>

<template>
  <div
    class="group border border-ink/10 rounded-xl p-4 bg-white hover:border-accent/40 hover:shadow-sm transition-all flex items-start justify-between gap-3"
  >
    <router-link :to="`/notes/${note.id}`" class="flex-1 min-w-0">
      <h3 class="font-medium truncate">{{ note.title }}</h3>
      <p class="text-sm text-ink/50 mt-1">Created {{ formatDate(note.createdAt) }}</p>
    </router-link>
    <button
      @click.prevent="emit('delete', note.id)"
      class="opacity-0 group-hover:opacity-100 text-sm text-ink/40 hover:text-red-600 transition-all px-2 py-1"
      aria-label="Delete note"
      title="Delete note"
    >
      Delete
    </button>
  </div>
</template>
