import { codigoDe, EVENTO_COLA, mandar } from '../http/cliente'
import { obtenerToken } from '../sesion/sesion'
import { db } from './db'

const INTERVALO_MS = 10_000
const ESPERA_MAXIMA_MS = 5 * 60_000

let procesando = false

function esperaCreciente(intentos: number) {
  return Math.min(2 ** intentos * 1000, ESPERA_MAXIMA_MS)
}

/**
 * Envía la cola en orden de creación (la foto antes que su lote). Ante un fallo
 * de red o 5xx se detiene para no romper el orden y reintenta más tarde con
 * espera creciente. Un 4xx marca la acción con error y no se reintenta.
 * Sin sesión (o si el token venció) espera: la cola se conserva.
 */
export async function procesarCola() {
  if (procesando || !navigator.onLine || !obtenerToken()) return
  procesando = true
  try {
    const cola = await db.pendientes.where('estado').equals('pendiente').sortBy('creadoEn')
    for (const p of cola) {
      if (p.proximoIntento > Date.now()) return

      const r = await mandar(p.metodo, p.ruta, p.cuerpo, p.id)
      if (r === 'red' || r.status >= 500) {
        await db.pendientes.update(p.id, {
          intentos: p.intentos + 1,
          proximoIntento: Date.now() + esperaCreciente(p.intentos + 1),
        })
        return
      }
      // Venció el token: se detiene hasta que el usuario vuelva a entrar.
      if (r.status === 401) return

      if (r.status >= 200 && r.status < 300) await db.pendientes.delete(p.id)
      else await db.pendientes.update(p.id, { estado: 'error', error: codigoDe(r) })
    }
  } finally {
    procesando = false
  }
}

/** Arranca el sincronizador: al abrir, al volver la red y cada cierto tiempo. */
export function iniciarSincronizador() {
  void procesarCola()
  window.addEventListener('online', () => void procesarCola())
  window.addEventListener(EVENTO_COLA, () => void procesarCola())
  window.setInterval(() => void procesarCola(), INTERVALO_MS)
}
