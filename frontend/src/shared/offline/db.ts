import Dexie, { type EntityTable } from 'dexie'

/** Un campo de un cuerpo multipart guardado en la cola. */
export type CampoGuardado = { nombre: string; valor: string | Blob; nombreArchivo?: string }

/** Cuerpo de una acción en la cola: multipart (fotos) o JSON (todo lo demás). */
export type CuerpoGuardado =
  { tipo: 'multipart'; campos: CampoGuardado[] } | { tipo: 'json'; datos: unknown }

export type EstadoPendiente = 'pendiente' | 'error'

export type Pendiente = {
  /** UUID creado en el cliente; se envía como Idempotency-Key. */
  id: string
  metodo: 'POST' | 'PUT' | 'PATCH' | 'DELETE'
  /** Ruta de la API (/api/...), sin la URL base. */
  ruta: string
  cuerpo: CuerpoGuardado
  creadoEn: number
  intentos: number
  proximoIntento: number
  estado: EstadoPendiente
  /** Código de error del backend (ProblemDetails.codigo) si fue rechazado. */
  error?: string
}

/** Última copia de una lectura (GET), para mostrarla sin conexión. */
export type Lectura = {
  ruta: string
  datos: unknown
  /** Cuándo se recibió del servidor (ms desde epoch). */
  guardadoEn: number
}

/**
 * Borrador de una feature (por ejemplo, el lote que aún no se publica).
 * Cada feature define la forma de `datos`; aquí solo se guarda.
 */
export type Borrador = {
  /** Qué borrador es (por ejemplo, "lote"). Hay uno por tipo. */
  tipo: string
  datos: unknown
  actualizadoEn: number
}

export const db = new Dexie('rebloom') as Dexie & {
  pendientes: EntityTable<Pendiente, 'id'>
  lecturas: EntityTable<Lectura, 'ruta'>
  borradores: EntityTable<Borrador, 'tipo'>
}

db.version(1).stores({
  pendientes: 'id, creadoEn, estado',
})

// v2: copias de lecturas y cuerpos JSON en la cola.
// Las acciones guardadas con la v1 eran multipart con la URL completa.
db.version(2)
  .stores({
    pendientes: 'id, creadoEn, estado',
    lecturas: 'ruta',
  })
  .upgrade((tx) =>
    tx
      .table('pendientes')
      .toCollection()
      .modify((p: Record<string, unknown>) => {
        if (Array.isArray(p.cuerpo)) p.cuerpo = { tipo: 'multipart', campos: p.cuerpo }
        if (typeof p.url === 'string') {
          p.ruta = new URL(p.url).pathname
          delete p.url
        }
      }),
  )

// v3: borradores locales (lote sin publicar, con su foto).
db.version(3).stores({
  pendientes: 'id, creadoEn, estado',
  lecturas: 'ruta',
  borradores: 'tipo',
})

/** Borra todo lo guardado en el teléfono (al cerrar sesión o cambiar de usuario). */
export async function borrarDatosLocales() {
  await Promise.all([db.pendientes.clear(), db.lecturas.clear(), db.borradores.clear()])
}
