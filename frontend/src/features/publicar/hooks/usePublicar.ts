import { useEffect, useState } from 'react'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useUbicacion } from '../../../shared/ubicacion/useUbicacion'
import { publicarBorrador } from '../api/lotes'
import type { BorradorLote } from '../types'

/**
 * Pide la ubicación al entrar y publica el borrador. Al terminar va a la pantalla
 * de éxito, con "publicado" o "pendiente" (sin red queda en la cola).
 */
export function usePublicar() {
  const navegar = useNavegar()
  const { ubicacion, pedir: pedirUbicacion } = useUbicacion()
  const [publicando, setPublicando] = useState(false)
  const [error, setError] = useState<{ codigo: string; intento: number }>()

  useEffect(() => {
    pedirUbicacion()
  }, [pedirUbicacion])

  async function publicar(borrador: BorradorLote, descripcion: string) {
    if (ubicacion.estado !== 'lista') return
    setPublicando(true)
    const { lat, lng } = ubicacion
    const r = await publicarBorrador(borrador, { lat, lng }, descripcion)
    setPublicando(false)
    if (r.estado === 'error') {
      setError((e) => ({ codigo: r.codigo, intento: (e?.intento ?? 0) + 1 }))
      return
    }
    navegar(`/negocio/publicado?estado=${r.estado}`, 'avanzar', true)
  }

  return {
    ubicacion,
    pedirUbicacion,
    publicando,
    error,
    publicar,
    puedePublicar: ubicacion.estado === 'lista' && !publicando,
  }
}
