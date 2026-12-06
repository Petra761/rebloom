import type {
  BorradorLote,
  Contaminacion,
  CrearLoteDto,
  Envase,
  Limpieza,
  MaterialElegible,
  Unidad,
} from '../types'

/** Envase del formulario → unidad del contrato. */
export const UNIDAD_DE_ENVASE: Record<Envase, Unidad> = {
  bolsa_grande: 'BAG',
  bolsa_chica: 'BAG',
  bolsa_yute: 'BAG',
  caja: 'BOX',
  saco: 'SACK',
}

/** "¿Está limpio?" → contaminación del contrato. */
export const CONTAMINACION_DE_LIMPIEZA: Record<Limpieza, Contaminacion> = {
  limpio: 'NONE',
  algo_sucio: 'POSSIBLE',
  sucio: 'VISIBLE',
}

export function limpiezaDe(contaminacion: Contaminacion | undefined): Limpieza | undefined {
  if (!contaminacion) return undefined
  return (Object.keys(CONTAMINACION_DE_LIMPIEZA) as Limpieza[]).find(
    (l) => CONTAMINACION_DE_LIMPIEZA[l] === contaminacion,
  )
}

/**
 * Tipos de cada material (lista provisional del prototipo: el contrato aún no
 * tiene un campo para el tipo, así que viaja dentro de la descripción).
 */
export const TIPOS_DE_MATERIAL: Partial<Record<MaterialElegible, string[]>> = {
  PET: ['agua', 'soda', 'aceite', 'otro'],
  CARDBOARD: ['cajas', 'plano', 'otro'],
}

/** Unidad que se propone según el material (el cartón suele ir en cajas). */
export function unidadPorDefecto(material: MaterialElegible | undefined): Unidad {
  return material === 'CARDBOARD' ? 'BOX' : 'BAG'
}

/** Material que se publica: lo que eligió el negocio o, si no tocó nada, lo que sugirió la IA. */
export function materialDe(b: BorradorLote): MaterialElegible {
  if (b.material) return b.material
  const sugerido = b.clasificacion?.resultado === 'OK' ? b.clasificacion.material : undefined
  return sugerido === 'PET' || sugerido === 'CARDBOARD' || sugerido === 'MIXED'
    ? sugerido
    : 'UNKNOWN'
}

export function contaminacionDe(b: BorradorLote): Contaminacion {
  return b.contaminacion ?? b.clasificacion?.contaminacion ?? 'NONE'
}

/** Arma el CrearLoteDto del contrato a partir del borrador. */
export function crearLoteDto(
  b: BorradorLote & { fotoId: string },
  ubicacion: { lat: number; lng: number },
  descripcion: string,
): CrearLoteDto {
  return {
    id: b.id,
    fotoId: b.fotoId,
    // Se envía aunque el negocio haya corregido: así se mide cuántas veces se corrigió la IA.
    clasificacionId: b.clasificacion?.id ?? null,
    material: materialDe(b),
    contaminacion: contaminacionDe(b),
    descripcion: descripcion.trim(),
    cantidad: b.cantidad,
    kgDeclarados: null,
    ubicacion,
  }
}
