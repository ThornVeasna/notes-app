export interface User {
  id: number
  username: string
  email: string
}

export interface AuthResponse {
  token: string
  expiresAt: string
  user: User
}

export interface NoteSummary {
  id: number
  title: string
  createdAt: string
  updatedAt: string
}

export interface Note extends NoteSummary {
  content: string | null
}

export type SortField = 'Title' | 'CreatedAt' | 'UpdatedAt'
