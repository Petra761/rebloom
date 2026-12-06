import { useEffect } from 'react'
import { useTranslation } from 'react-i18next'
import { Navigate, useSearchParams } from 'react-router'
import { EnlaceBoton, EstadoCentrado, Icono } from '../../../components'
import { descartarBorrador } from '../hooks/borrador'
import './publicar.css'

/** Publicado con éxito, o guardado para enviarse al volver la red. */
export function PublicadoPage() {
  const { t } = useTranslation('publicar')
  const [parametros] = useSearchParams()
  const estado = parametros.get('estado')
  // El lote ya se envió o quedó en la cola (con su propia copia): el borrador sobra.
  useEffect(() => {
    void descartarBorrador()
  }, [])
  if (estado !== 'publicado' && estado !== 'pendiente') return <Navigate to="/negocio" replace />
  const pendiente = estado === 'pendiente'

  return (
    <section className="pagina pagina-movil publicar publicado">
      <EstadoCentrado
        icono={pendiente ? 'reloj' : 'check'}
        tono={pendiente ? 'alerta' : 'exito'}
        titulo={pendiente ? t('publicado.titulo_pendiente') : t('publicado.titulo')}
        esTituloDePagina
      >
        <p>{pendiente ? t('publicado.texto_pendiente') : t('publicado.texto')}</p>
        {pendiente ? (
          <span className="chip chip-pendiente-envio">
            <Icono nombre="reloj" tamano="sm" />
            <span>{t('publicado.chip_pendiente')}</span>
          </span>
        ) : (
          <span className="chip e-publicado">
            <Icono nombre="hoja" tamano="sm" animacion="entrar" />
            <span>{t('publicado.chip')}</span>
          </span>
        )}
      </EstadoCentrado>
      <div className="pagina-pie">
        <EnlaceBoton a="/negocio/lotes" variante="principal" direccion="lado">
          {t('publicado.ver_lote')}
        </EnlaceBoton>
        <EnlaceBoton a="/negocio" icono="camara" direccion="volver">
          {t('publicado.publicar_otro')}
        </EnlaceBoton>
      </div>
    </section>
  )
}
