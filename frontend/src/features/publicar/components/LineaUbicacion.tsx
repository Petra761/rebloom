import { useTranslation } from 'react-i18next'
import { Boton, Icono } from '../../../components'
import type { EstadoUbicacion } from '../../../shared/ubicacion/useUbicacion'

type Props = { ubicacion: EstadoUbicacion; onReintentar: () => void }

/** Dónde se ubica el lote: se pide sola al entrar; si falla, se puede reintentar. */
export function LineaUbicacion({ ubicacion, onReintentar }: Props) {
  const { t } = useTranslation('publicar')

  if (ubicacion.estado === 'error')
    return (
      <div className="linea-ubicacion" data-error="" role="alert">
        <Icono nombre="ubicacion" tamano="sm" animacion="entrar" />
        <span>
          {t(`ubicacion.${ubicacion.motivo}`)} {t('ubicacion.falta')}
          <Boton variante="texto" ancho="auto" onClick={onReintentar}>
            {t('ubicacion.reintentar')}
          </Boton>
        </span>
      </div>
    )

  const lista = ubicacion.estado === 'lista'
  return (
    <p className="linea-ubicacion" role="status">
      <Icono
        nombre="ubicacion"
        tamano="sm"
        animacion={lista ? 'entrar' : 'continua'}
        key={String(lista)}
      />
      <span>{lista ? t('ubicacion.aproximada') : t('ubicacion.buscando')}</span>
    </p>
  )
}
