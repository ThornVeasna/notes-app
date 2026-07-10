<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useNotesStore } from '@/stores/notes'
import NoteCard from '@/components/NoteCard.vue'
import type { SortField } from '@/types'

const store = useNotesStore()
const searchInput = ref(store.search)
let debounceHandle: ReturnType<typeof setTimeout> | undefined

onMounted(() => {
  store.fetchNotes()
})

function onSearchInput() {
  clearTimeout(debounceHandle)
  debounceHandle = setTimeout(() => {
    store.setSearch(searchInput.value)
    store.fetchNotes()
  }, 300)
}

function onSortChange(event: Event) {
  const value = (event.target as HTMLSelectElement).value as SortField
  store.setSort(value, store.descending)
  store.fetchNotes()
}

function toggleDirection() {
  store.setSort(store.sortBy, !store.descending)
  store.fetchNotes()
}

async function handleDelete(id: number) {
  if (!confirm('Delete this note? This cannot be undone.')) return
  await store.deleteNote(id)
}
</script>

<template>
  <div class="max-w-3xl mx-auto px-5 py-8">
    <div class="flex items-center justify-between mb-6">
      <h1 class="font-display text-2xl">Your notes</h1>
      <router-link
        to="/notes/new"
        class="px-4 py-2 rounded-lg bg-accent text-white text-sm font-medium hover:bg-accent/90 transition-colors"
      >
        + New note
      </router-link>
    </div>

    <div class="flex flex-col sm:flex-row gap-3 mb-6">
      <input
        v-model="searchInput"
        @input="onSearchInput"
        type="search"
        placeholder="Search notes…"
        class="flex-1 px-3.5 py-2.5 rounded-lg border border-ink/15 bg-white focus:outline-none focus:ring-2 focus:ring-accent/40 focus:border-accent"
      />
      <div class="flex gap-2">
        <select
          :value="store.sortBy"
          @change="onSortChange"
          class="px-3 py-2.5 rounded-lg border border-ink/15 bg-white text-sm focus:outline-none focus:ring-2 focus:ring-accent/40"
        >
          <option value="UpdatedAt">Last updated</option>
          <option value="CreatedAt">Date created</option>
          <option value="Title">Title</option>
        </select>
        <button
          @click="toggleDirection"
          class="px-3 py-2.5 rounded-lg border border-ink/15 bg-white text-sm hover:bg-ink/5 transition-colors"
          :title="store.descending ? 'Descending' : 'Ascending'"
        >
          {{ store.descending ? '↓' : '↑' }}
        </button>
      </div>
    </div>

    <p v-if="store.error" class="text-sm text-red-600 mb-4">{{ store.error }}</p>

    <div v-if="store.loading" class="text-sm text-ink/50">Loading notes…</div>

    <div v-else-if="store.notes.length === 0" class="text-center py-16 border border-dashed border-ink/15 rounded-xl">
      <p class="text-ink/60">
        {{ store.search ? 'No notes match your search.' : "You don't have any notes yet." }}
      </p>
      <router-link
        v-if="!store.search"
        to="/notes/new"
        class="inline-block mt-3 text-accent font-medium hover:underline"
      >
        Create your first note
      </router-link>
    </div>

    <div v-else class="grid gap-3">
      <NoteCard v-for="note in store.notes" :key="note.id" :note="note" @delete="handleDelete" />
    </div>
  </div>
</template>
