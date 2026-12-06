import { useId } from 'react'
import { useTranslation } from 'react-i18next'
import { Boton, Icono } from '../../../components'
import type { EstadoUbicacion } from '../../../shared/ubicacion/useUbicacion'

type Props = {
  ubicacion: EstadoUbicacion
  onPedir: () => void
  /** Mensaje ya traducido (por ejemplo, falta la ubicación al enviar). */
  error?: string
}

/**
 * Punto del centro con la ubicación del teléfono.
 * Provisional hasta el bloque del mapa, donde se elige tocando el mapa.
 */
export function CampoUbicacion({ ubicacion, onPedir, error }: Props) {
  const { t, i18n } = useTranslation('auth')
  const id = useId()
  const coordenada = new Intl.NumberFormat(i18n.resolvedLanguage, {
    minimumFractionDigits: 4,
    maximumFractionDigits: 4,
  })
  const mensajeError = ubicacion.estado === 'error' ? t(`ubicacion.${ubicacion.motivo}`) : error

  return (
    <div
      className="campo campo-ubicacion"
      role="group"
      aria-labelledby={`${id}-etiqueta`}
      data-error={mensajeError ? '' : undefined}
    >
      <span className="campo-etiqueta" id={`${id}-etiqueta`}>
        {t('ubicacion.etiqueta')}
      </span>

      {ubicacion.estado === 'lista' ? (
        <div className="ubicacion-lista" role="status">
          <span className="ubicacion-pin" data-anima-iconos="">
            <Icono nombre="ubicacion" animacion="entrar" />
          </span>
          <span className="ubicacion-texto">
            <b>{t('ubicacion.lista')}</b>
            <span className="ubicacion-coordenadas">
              {coordenada.format(ubicacion.lat)}, {coordenada.format(ubicacion.lng)}
            </span>
          </span>
          <Boton variante="texto" ancho="auto" onClick={onPedir}>
            {t('ubicacion.otra_vez')}
          </Boton>
        </div>
      ) : (
        <Boton
          variante="secundario"
          icono="ubicacion"
          cargando={ubicacion.estado === 'buscando'}
          onClick={onPedir}
          aria-describedby={`${id}-ayuda`}
        >
          {ubicacion.estado === 'buscando' ? t('ubicacion.buscando') : t('ubicacion.usar')}
        </Boton>
      )}

      <span id={`${id}-ayuda`} className="campo-ayuda">
        {t('ubicacion.ayuda')}
      </span>
      {mensajeError && (
        <span className="campo-error" role="alert">
          <Icono nombre="alerta" tamano="sm" animacion="entrar" />
          {mensajeError}
        </span>
      )}
    </div>
  )
}
