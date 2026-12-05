import { db, type CampoGuardado, type Pendiente } from '../offline/db'
import { aFormData, leerCodigoDeError } from './formulario'

const API_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

export type ResultadoEnvio<T> =
  | { estado: 'enviado'; id: string; datos: T }
  | { estado: 'pendiente'; id: string }
  | { estado: 'simulado'; id: string }
  | { estado: 'error'; id: string; codigo: string }

type Peticion = {
  metodo: Pendiente['metodo']
  ruta: string
  cuerpo: CampoGuardado[]
  /** UUID de la acción; si no se da, se crea uno. Se usa como Idempotency-Key. */
  id?: string
}

/**
 * Envía una escritura multipart. Siempre lleva Idempotency-Key.
 * - Sin VITE_API_URL: no llama a nada y responde "simulado".
 * - Sin red, fallo de red o 5xx: la guarda en la cola y responde "pendiente".
 * - 4xx: responde "error" con el código del backend.
 */
export async function enviar<T>({
  metodo,
  ruta,
  cuerpo,
  id = crypto.randomUUID(),
}: Peticion): Promise<ResultadoEnvio<T>> {
  if (!API_URL) return { estado: 'simulado', id }

  const url = `${API_URL}${ruta}`
  const encolar = async (): Promise<ResultadoEnvio<T>> => {
    const ahora = Date.now()
    await db.pendientes.put({
      id,
      metodo,
      url,
      cuerpo,
      creadoEn: ahora,
      intentos: 0,
      proximoIntento: ahora,
      estado: 'pendiente',
    })
    return { estado: 'pendiente', id }
  }

  if (!navigator.onLine) return encolar()

  let respuesta: Response
  try {
    respuesta = await fetch(url, {
      method: metodo,
      headers: { 'Idempotency-Key': id },
      body: aFormData(cuerpo),
    })
  } catch {
    return encolar()
  }

  if (respuesta.ok) {
    const datos = (await respuesta.json().catch(() => null)) as T
    return { estado: 'enviado', id, datos }
  }
  if (respuesta.status >= 500) return encolar()
  return { estado: 'error', id, codigo: await leerCodigoDeError(respuesta) }
}
