import type { NombreIcono } from '../Icono/iconos'

/** Materiales del contrato. */
export type Material = 'PET' | 'CARDBOARD' | 'MIXED' | 'CONTAMINATED' | 'UNKNOWN'

/** Clase de color e ícono de cada material (siempre juntos, nunca solo color). */
export const MATERIAL: Record<Material, { clase: string; icono: NombreIcono }> = {
  PET: { clase: 'm-pet', icono: 'botella' },
  CARDBOARD: { clase: 'm-carton', icono: 'carton' },
  MIXED: { clase: 'm-mezclado', icono: 'bolsa' },
  CONTAMINATED: { clase: 'm-contaminado', icono: 'alerta' },
  UNKNOWN: { clase: 'm-desconocido', icono: 'alerta' },
}

export const ICONO_MATERIAL = Object.fromEntries(
  Object.entries(MATERIAL).map(([m, v]) => [m, v.icono]),
) as Record<Material, NombreIcono>
