<script setup lang="ts">
import { onMounted, ref, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useNotesStore } from '@/stores/notes'

const route = useRoute()
const router = useRouter()
const store = useNotesStore()

const isNew = computed(() => route.name === 'note-new')
const noteId = computed(() => Number(route.params.id))

const title = ref('')
const content = ref('')
const isEditing = ref(false)
const saving = ref(false)
const error = ref('')

function formatDate(iso: string) {
  return new Date(iso).toLocaleString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: 'numeric',
    minute: '2-digit'
  })
}

onMounted(async () => {
  if (isNew.value) {
    isEditing.value = true
    return
  }
  const note = await store.fetchNote(noteId.value)
  if (note) {
    title.value = note.title
    content.value = note.content || ''
  }
})

async function handleSave() {
  error.value = ''
  if (!title.value.trim()) {
    error.value = 'Title is required.'
    return
  }
  saving.value = true
  try {
    if (isNew.value) {
      const created = await store.createNote(title.value, content.value)
      router.replace(`/notes/${created.id}`)
    } else {
      await store.updateNote(noteId.value, title.value, content.value)
      isEditing.value = false
    }
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Could not save this note.'
  } finally {
    saving.value = false
  }
}

async function handleDelete() {
  if (!confirm('Delete this note? This cannot be undone.')) return
  await store.deleteNote(noteId.value)
  router.push('/')
}

function cancelEdit() {
  if (isNew.value) {
    router.push('/')
    return
  }
  if (store.currentNote) {
    title.value = store.currentNote.title
    content.value = store.currentNote.content || ''
  }
  isEditing.value = false
}
</script>

<template>
  <div class="max-w-2xl mx-auto px-5 py-8">
    <router-link to="/" class="text-sm text-ink/50 hover:text-accent transition-colors">&larr; Back to notes</router-link>

    <div v-if="store.loading && !isNew" class="text-sm text-ink/50 mt-6">Loading note…</div>

    <div v-else class="mt-4">
      <template v-if="isEditing">
        <input
          v-model="title"
          type="text"
          placeholder="Note title"
          maxlength="200"
          class="w-full font-display text-2xl px-0 py-2 border-0 border-b border-ink/15 focus:outline-none focus:border-accent bg-transparent"
        />
        <textarea
          v-model="content"
          placeholder="Write something…"
          rows="14"
          class="w-full mt-4 px-0 py-2 border-0 focus:outline-none bg-transparent resize-y leading-relaxed"
        />

        <p v-if="error" class="text-sm text-red-600 mt-2">{{ error }}</p>

        <div class="flex gap-3 mt-4">
          <button
            @click="handleSave"
            :disabled="saving"
            class="px-4 py-2 rounded-lg bg-accent text-white text-sm font-medium hover:bg-accent/90 transition-colors disabled:opacity-60"
          >
            {{ saving ? 'Saving…' : 'Save note' }}
          </button>
          <button
            @click="cancelEdit"
            class="px-4 py-2 rounded-lg border border-ink/15 text-sm hover:bg-ink/5 transition-colors"
          >
            Cancel
          </button>
        </div>
      </template>

      <template v-else-if="store.currentNote">
        <div class="flex items-start justify-between gap-4">
          <h1 class="font-display text-2xl">{{ store.currentNote.title }}</h1>
          <div class="flex gap-2 shrink-0">
            <button
              @click="isEditing = true"
              class="px-3 py-1.5 rounded-lg border border-ink/15 text-sm hover:bg-ink/5 transition-colors"
            >
              Edit
            </button>
            <button
              @click="handleDelete"
              class="px-3 py-1.5 rounded-lg border border-ink/15 text-sm text-red-600 hover:bg-red-50 transition-colors"
            >
              Delete
            </button>
          </div>
        </div>
        <p class="text-sm text-ink/45 mt-2">
          Created {{ formatDate(store.currentNote.createdAt) }} · Updated {{ formatDate(store.currentNote.updatedAt) }}
        </p>
        <p class="mt-6 leading-relaxed whitespace-pre-wrap" :class="{ 'text-ink/40 italic': !store.currentNote.content }">
          {{ store.currentNote.content || 'No content.' }}
        </p>
      </template>
    </div>
  </div>
</template>
