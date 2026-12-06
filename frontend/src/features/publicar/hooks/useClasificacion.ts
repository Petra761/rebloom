import { useCallback, useEffect, useRef, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { useConexion } from '../../../shared/offline/useConexion'
import { clasificar, subirFotoSiFalta } from '../api/lotes'
import { unidadPorDefecto } from '../api/equivalencias'
import type { BorradorLote, MaterialElegible } from '../types'
import { actualizarBorrador } from './borrador'

export type FaseClasificacion =
  | { fase: 'esperando' }
  | { fase: 'cargando' }
  | { fase: 'lista' }
  | { fase: 'error'; codigo: string }

/**
 * Pide la clasificación del borrador (por su foto o por su texto) una sola vez
 * y la guarda en el borrador. Sin red no la pide: la pantalla pasa al formulario manual.
 */
export function useClasificacion(borrador: BorradorLote | null | undefined, por: 'foto' | 'texto') {
  const { i18n } = useTranslation()
  const enLinea = useConexion()
  const [estado, setEstado] = useState<FaseClasificacion>({ fase: 'esperando' })
  const intentado = useRef(false)

  const ejecutar = useCallback(
    async (b: BorradorLote) => {
      intentado.current = true
      setEstado({ fase: 'cargando' })
      const idioma = i18n.resolvedLanguage === 'en' ? 'en' : 'es'

      let fotoId: string | undefined
      if (por === 'foto') {
        const subida = await subirFotoSiFalta(b)
        if ('codigo' in subida) return setEstado({ fase: 'error', codigo: subida.codigo })
        // La foto quedó en la cola: la IA no la puede ver todavía.
        if (subida.borrador.fotoEstado === 'en_cola')
          return setEstado({ fase: 'error', codigo: 'ia_no_disponible' })
        fotoId = b.fotoId
      }

      const r = await clasificar(
        por === 'foto' ? { fotoId, idioma } : { descripcion: b.descripcion, idioma },
      )
      if (r.estado === 'error') return setEstado({ fase: 'error', codigo: r.codigo })

      const material = r.clasificacion.material as MaterialElegible
      await actualizarBorrador({
        clasificacion: r.clasificacion,
        cantidad: { ...b.cantidad, unidad: unidadPorDefecto(material) },
      })
      setEstado({ fase: 'lista' })
    },
    [i18n.resolvedLanguage, por],
  )

  useEffect(() => {
    if (!borrador || borrador.clasificacion || intentado.current || !enLinea) return
    void ejecutar(borrador)
  }, [borrador, ejecutar, enLinea])

  const reintentar = useCallback(() => {
    if (borrador) void ejecutar(borrador)
  }, [borrador, ejecutar])

  const fase: FaseClasificacion = borrador?.clasificacion ? { fase: 'lista' } : estado
  return { ...fase, reintentar }
}
