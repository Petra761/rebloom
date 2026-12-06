import { useCallback } from 'react'
import { useTranslation } from 'react-i18next'

type Props = {
  foto: Blob
  /** grande: mientras la IA revisa; normal: resultados; mini: al confirmar. */
  tamano?: 'grande' | 'normal' | 'mini'
  /** Foto insuficiente: se ve borrosa, como la ve la IA. */
  borrosa?: boolean
}

/** Foto del lote guardada en el teléfono. */
export function FotoLote({ foto, tamano = 'normal', borrosa }: Props) {
  const { t } = useTranslation('publicar')
  // La dirección temporal de la foto vive lo mismo que la imagen: se libera al desmontarla.
  const mostrar = useCallback(
    (img: HTMLImageElement | null) => {
      if (!img) return
      const url = URL.createObjectURL(foto)
      img.src = url
      return () => URL.revokeObjectURL(url)
    },
    [foto],
  )

  return (
    <div className={`foto-lote foto-lote-${tamano}`} data-borrosa={borrosa || undefined}>
      <img ref={mostrar} alt={t('camara.foto_alt')} />
    </div>
  )
}
