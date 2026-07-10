import { defineStore } from 'pinia'
import api from '@/services/api'
import type { Note, NoteSummary, SortField } from '@/types'

interface NotesState {
  notes: NoteSummary[]
  currentNote: Note | null
  search: string
  sortBy: SortField
  descending: boolean
  loading: boolean
  error: string | null
}

export const useNotesStore = defineStore('notes', {
  state: (): NotesState => ({
    notes: [],
    currentNote: null,
    search: '',
    sortBy: 'UpdatedAt',
    descending: true,
    loading: false,
    error: null
  }),

  actions: {
    async fetchNotes() {
      this.loading = true
      this.error = null
      try {
        const { data } = await api.get<NoteSummary[]>('/notes', {
          params: {
            search: this.search || undefined,
            sortBy: this.sortBy,
            descending: this.descending
          }
        })
        this.notes = data
      } catch (e) {
        this.error = 'Could not load notes. Please try again.'
      } finally {
        this.loading = false
      }
    },

    async fetchNote(id: number) {
      this.loading = true
      this.error = null
      try {
        const { data } = await api.get<Note>(`/notes/${id}`)
        this.currentNote = data
        return data
      } catch (e) {
        this.error = 'Could not load this note.'
        return null
      } finally {
        this.loading = false
      }
    },

    async createNote(title: string, content: string) {
      const { data } = await api.post<Note>('/notes', { title, content })
      await this.fetchNotes()
      return data
    },

    async updateNote(id: number, title: string, content: string) {
      const { data } = await api.put<Note>(`/notes/${id}`, { title, content })
      this.currentNote = data
      await this.fetchNotes()
      return data
    },

    async deleteNote(id: number) {
      await api.delete(`/notes/${id}`)
      this.notes = this.notes.filter((n) => n.id !== id)
    },

    setSearch(value: string) {
      this.search = value
    },

    setSort(field: SortField, descending: boolean) {
      this.sortBy = field
      this.descending = descending
    }
  }
})
