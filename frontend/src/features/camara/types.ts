export type ErrorCamara = 'permiso' | 'sin_camara' | 'no_soportada' | 'desconocido'

export type EstadoCamara =
  | { tipo: 'inactiva' }
  | { tipo: 'pidiendo' }
  | { tipo: 'activa' }
  | { tipo: 'error'; error: ErrorCamara }

/** Respuesta 201 de POST /api/lotes/fotos (ver docs/arquitectura/contrato.md). */
export type FotoRecibida = {
  id: string
  recibidaEn: string
}
