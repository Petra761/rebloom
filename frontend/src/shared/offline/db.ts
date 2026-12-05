import Dexie, { type EntityTable } from 'dexie'

/** Un campo de un cuerpo multipart guardado en la cola. */
export type CampoGuardado = { nombre: string; valor: string | Blob; nombreArchivo?: string }

export type EstadoPendiente = 'pendiente' | 'error'

export type Pendiente = {
  /** UUID creado en el cliente; se envía como Idempotency-Key. */
  id: string
  metodo: 'POST' | 'PUT' | 'PATCH' | 'DELETE'
  url: string
  cuerpo: CampoGuardado[]
  creadoEn: number
  intentos: number
  proximoIntento: number
  estado: EstadoPendiente
  /** Código de error del backend (ProblemDetails.codigo) si fue rechazado. */
  error?: string
}

export const db = new Dexie('rebloom') as Dexie & {
  pendientes: EntityTable<Pendiente, 'id'>
}

db.version(1).stores({
  pendientes: 'id, creadoEn, estado',
})
