import { useLiveQuery } from 'dexie-react-hooks'
import { useSyncExternalStore } from 'react'
import { db } from './db'

function suscribir(avisar: () => void) {
  window.addEventListener('online', avisar)
  window.addEventListener('offline', avisar)
  return () => {
    window.removeEventListener('online', avisar)
    window.removeEventListener('offline', avisar)
  }
}

/** true si el navegador cree que hay red. */
export function useConexion() {
  return useSyncExternalStore(suscribir, () => navigator.onLine)
}

/** Cantidad de acciones en la cola que aún no se enviaron. */
export function usePendientes() {
  return useLiveQuery(() => db.pendientes.where('estado').equals('pendiente').count(), [], 0)
}
