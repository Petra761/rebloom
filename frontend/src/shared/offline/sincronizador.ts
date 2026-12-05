import { aFormData, leerCodigoDeError } from '../http/formulario'
import { db } from './db'

const INTERVALO_MS = 10_000
const ESPERA_MAXIMA_MS = 5 * 60_000

let procesando = false

function esperaCreciente(intentos: number) {
  return Math.min(2 ** intentos * 1000, ESPERA_MAXIMA_MS)
}

/**
 * Envía la cola en orden de creación. Ante un fallo de red o 5xx se detiene
 * (para no romper el orden) y reintenta más tarde con espera creciente.
 * Un 4xx marca la acción con error y no se reintenta.
 */
export async function procesarCola() {
  if (procesando || !navigator.onLine) return
  procesando = true
  try {
    const cola = await db.pendientes.where('estado').equals('pendiente').sortBy('creadoEn')
    for (const p of cola) {
      if (p.proximoIntento > Date.now()) return

      let respuesta: Response
      try {
        respuesta = await fetch(p.url, {
          method: p.metodo,
          headers: { 'Idempotency-Key': p.id },
          body: aFormData(p.cuerpo),
        })
      } catch {
        await reprogramar(p.id, p.intentos)
        return
      }

      if (respuesta.ok) {
        await db.pendientes.delete(p.id)
      } else if (respuesta.status >= 500) {
        await reprogramar(p.id, p.intentos)
        return
      } else {
        await db.pendientes.update(p.id, {
          estado: 'error',
          error: await leerCodigoDeError(respuesta),
        })
      }
    }
  } finally {
    procesando = false
  }
}

async function reprogramar(id: string, intentos: number) {
  await db.pendientes.update(id, {
    intentos: intentos + 1,
    proximoIntento: Date.now() + esperaCreciente(intentos + 1),
  })
}

/** Arranca el sincronizador: al abrir, al volver la red y cada cierto tiempo. */
export function iniciarSincronizador() {
  void procesarCola()
  window.addEventListener('online', () => void procesarCola())
  window.setInterval(() => void procesarCola(), INTERVALO_MS)
}
