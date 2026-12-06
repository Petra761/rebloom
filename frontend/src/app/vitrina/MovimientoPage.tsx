import { useTranslation } from 'react-i18next'
import { Aviso, BotonVolver, EnlaceBoton, EstadoCentrado, Pagina } from '../../components'

export function MovimientoPage() {
  const { t } = useTranslation('vitrina')
  return (
    <Pagina titulo={t('nav.movimiento')}>
      <p>{t('movimiento.ayuda')}</p>
      <EnlaceBoton a="/vitrina/detalle" variante="principal" iconoFinal="flecha">
        {t('movimiento.avanzar')}
      </EnlaceBoton>
      <Aviso tipo="info" icono="reloj">
        {t('movimiento.reducir')}
      </Aviso>
    </Pagina>
  )
}

export function DetallePage() {
  const { t } = useTranslation('vitrina')
  return (
    <div className="vitrina-detalle">
      <BotonVolver a="/vitrina/movimiento" />
      <EstadoCentrado icono="camion" titulo={t('movimiento.detalle_titulo')} esTituloDePagina>
        {t('movimiento.detalle_texto')}
      </EstadoCentrado>
      <EnlaceBoton a="/vitrina/movimiento" direccion="volver" variante="secundario">
        {t('movimiento.volver')}
      </EnlaceBoton>
    </div>
  )
}
