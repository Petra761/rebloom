import { useLiveQuery } from 'dexie-react-hooks'
import { db } from '../../../shared/offline/db'
import type { BorradorLote } from '../types'

const TIPO = 'lote'

/** Borrador vacío con un id de lote nuevo. */
export function nuevoBorrador(parcial: Partial<BorradorLote> = {}): BorradorLote {
  return { id: crypto.randomUUID(), cantidad: { valor: 1, unidad: 'BAG' }, ...parcial }
}

export async function leerBorrador(): Promise<BorradorLote | undefined> {
  return (await db.borradores.get(TIPO))?.datos as BorradorLote | undefined
}

export async function guardarBorrador(borrador: BorradorLote) {
  await db.borradores.put({ tipo: TIPO, datos: borrador, actualizadoEn: Date.now() })
}

/** Cambia parte del borrador actual (si no hay, empieza uno). */
export async function actualizarBorrador(cambios: Partial<BorradorLote>) {
  const actual = (await leerBorrador()) ?? nuevoBorrador()
  const nuevo = { ...actual, ...cambios }
  await guardarBorrador(nuevo)
  return nuevo
}

export async function descartarBorrador() {
  await db.borradores.delete(TIPO)
}

/**
 * Borrador actual, en vivo. undefined mientras carga; null si no hay.
 */
export function useBorrador(): BorradorLote | null | undefined {
  return useLiveQuery(async () => (await leerBorrador()) ?? null, [])
}
