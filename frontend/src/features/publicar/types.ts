import type { Material } from '../../components'

/** Códigos fijos del contrato. */
export type Contaminacion = 'NONE' | 'POSSIBLE' | 'VISIBLE'
export type Unidad = 'KG' | 'BAG' | 'BOX' | 'SACK'
export type ResultadoIa = 'OK' | 'NEED_NEW_PHOTO' | 'UNRECOGNIZED'

/** ClasificacionDto del contrato. Lo redacta la IA: se muestra marcado y se puede corregir. */
export type Clasificacion = {
  id: string
  fotoId: string | null
  resultado: ResultadoIa
  material: Material
  contaminacion: Contaminacion
  estadoVisual: string
  confianza: number | null
  observaciones: string[]
  recomendacion: string
  modelo: string
}

export type Cantidad = { valor: number; unidad: Unidad }

/** CrearLoteDto del contrato. */
export type CrearLoteDto = {
  id: string
  /** Obligatorio: la foto se sube antes (POST /api/lotes/fotos). */
  fotoId: string
  clasificacionId: string | null
  material: Material
  contaminacion: Contaminacion
  descripcion: string
  cantidad: Cantidad
  kgDeclarados: number | null
  ubicacion: { lat: number; lng: number }
}

/** Respuesta 201 de POST /api/lotes/fotos. */
export type FotoRecibida = { id: string; recibidaEn: string }

/** TranscripcionDto: respuesta 200 de POST /api/ia/transcripciones. */
export type Transcripcion = { texto: string; idioma: 'es' | 'en'; modelo: string }

/** Lo que se ve de la respuesta 201 de POST /api/lotes. */
export type LoteCreado = { id: string; estado: string }

/** Envases del formulario manual (lista provisional, ver el prototipo). */
export type Envase = 'bolsa_grande' | 'bolsa_chica' | 'bolsa_yute' | 'caja' | 'saco'

/** Respuesta "¿Está limpio?" del formulario manual. */
export type Limpieza = 'limpio' | 'algo_sucio' | 'sucio'

/** Material en el formulario manual: los del contrato que el negocio puede elegir. */
export type MaterialElegible = 'PET' | 'CARDBOARD' | 'MIXED' | 'UNKNOWN'

/**
 * Lote que se está armando, guardado en el teléfono (funciona sin conexión).
 * Sobrevive a recargas: si se cierra la app, se retoma donde quedó.
 */
export type BorradorLote = {
  /** UUID del lote, creado en el teléfono (Idempotency-Key del POST /api/lotes). */
  id: string
  foto?: Blob
  /** UUID de la foto (Idempotency-Key e idCliente del POST /api/lotes/fotos). */
  fotoId?: string
  /** local: solo en el teléfono; en_cola: esperando red; enviada: ya está en el servidor. */
  fotoEstado?: 'local' | 'en_cola' | 'enviada'
  /** Texto dictado o escrito por el negocio. */
  descripcion?: string
  clasificacion?: Clasificacion
  material?: MaterialElegible
  contaminacion?: Contaminacion
  tipo?: string
  envase?: Envase
  cantidad: Cantidad
  /** Tras "Agregar foto" desde la interpretación o el formulario, se vuelve ahí. */
  volverA?: 'interpretacion' | 'manual'
}
