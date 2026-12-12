const STORAGE_KEY = 'films-user'

export const getSession = () => {
  try {
    return JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null')
  } catch {
    return null
  }
}

export const saveSession = (session) => localStorage.setItem(STORAGE_KEY, JSON.stringify(session))

export const clearSession = () => localStorage.removeItem(STORAGE_KEY)

export function rolesFromToken(token) {
  const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
  const payload = JSON.parse(atob(base64))
  const role = payload.role
  return Array.isArray(role) ? role : role ? [role] : []
}

export const canManage = (session) => (session?.roles ?? []).some((r) => r === 'Manager' || r === 'Admin')

export const isAdmin = (session) => (session?.roles ?? []).includes('Admin')
