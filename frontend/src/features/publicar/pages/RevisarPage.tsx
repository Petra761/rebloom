import { useTranslation } from 'react-i18next'
import { Navigate } from 'react-router'
import { Aviso, Boton, ChipMaterial, EnlaceBoton } from '../../../components'
import { claveDeError } from '../../../shared/http/errores'
import { useConexion } from '../../../shared/offline/useConexion'
import { ChipContaminacion, ChipIa } from '../components/Chips'
import { FotoLote } from '../components/FotoLote'
import { LineaUbicacion } from '../components/LineaUbicacion'
import { PantallaPaso } from '../components/PantallaPaso'
import {
  Clasificando,
  FotoInsuficiente,
  IaNoDisponible,
  NoReconoce,
} from '../components/ResultadosIa'
import { SelectorCantidad } from '../components/SelectorCantidad'
import { actualizarBorrador, useBorrador } from '../hooks/borrador'
import { useClasificacion } from '../hooks/useClasificacion'
import { usePublicar } from '../hooks/usePublicar'
import type { BorradorLote, Clasificacion } from '../types'
import './publicar.css'

/**
 * La IA revisa la foto y el negocio confirma (prototipos "Clasificando",
 * "Sugerencia de la IA", "Foto insuficiente", "No reconoce" e "IA no disponible").
 */
export function RevisarPage() {
  const { t } = useTranslation('publicar')
  const borrador = useBorrador()
  const enLinea = useConexion()
  const ia = useClasificacion(borrador, 'foto')

  if (borrador === undefined) return null
  if (!borrador?.foto) return <Navigate to="/negocio" replace />
  // Sin conexión y sin sugerencia: se llena a mano (la foto ya quedó guardada).
  if (!borrador.clasificacion && !enLinea) return <Navigate to="/negocio/manual" replace />

  const volverA = '/negocio'
  if (ia.fase === 'error')
    return <IaNoDisponible borrador={borrador} volverA={volverA} onReintentar={ia.reintentar} />
  if (!borrador.clasificacion)
    return <Clasificando borrador={borrador} volverA={volverA} texto={t('revisar.revisando')} />

  const { resultado } = borrador.clasificacion
  if (resultado === 'NEED_NEW_PHOTO')
    return <FotoInsuficiente borrador={borrador} volverA={volverA} />
  if (resultado === 'UNRECOGNIZED') return <NoReconoce borrador={borrador} volverA={volverA} />
  return <Sugerencia borrador={borrador} clasificacion={borrador.clasificacion} />
}

/** Sugerencia de la IA: chip lima, confianza en texto y "Corregir" siempre visible. */
function Sugerencia({
  borrador,
  clasificacion,
}: {
  borrador: BorradorLote
  clasificacion: Clasificacion
}) {
  const { t, i18n } = useTranslation('publicar')
  const envio = usePublicar()
  const porcentaje = new Intl.NumberFormat(i18n.resolvedLanguage, { style: 'percent' })
  const resumen = [clasificacion.estadoVisual, clasificacion.recomendacion]
    .filter(Boolean)
    .join('. ')

  return (
    <PantallaPaso
      volverA="/negocio"
      titulo={t('revisar.titulo')}
      onEnviar={(e) => {
        e.preventDefault()
        const { valor, unidad } = borrador.cantidad
        const cuanto = t(`cantidad_descripcion.${unidad}`, { count: valor })
        void envio.publicar(
          borrador,
          [cuanto, clasificacion.estadoVisual].filter(Boolean).join(' · '),
        )
      }}
      pie={
        <Boton
          type="submit"
          variante="principal"
          disabled={!envio.puedePublicar}
          cargando={envio.publicando}
        >
          {t('publicar')}
        </Boton>
      }
    >
      {envio.error && (
        <Aviso key={envio.error.intento} tipo="error">
          {t(claveDeError(envio.error.codigo), { ns: 'common' })}
        </Aviso>
      )}
      {borrador.foto && <FotoLote foto={borrador.foto} tamano="mini" />}

      <div className="sugerencia">
        <div className="linea separada">
          <ChipIa>{t('revisar.ia_sugiere')}</ChipIa>
          <EnlaceBoton
            a="/negocio/manual"
            variante="texto"
            icono="editar"
            ancho="auto"
            className="corregir"
          >
            {t('revisar.corregir')}
          </EnlaceBoton>
        </div>
        <div className="linea">
          <ChipMaterial material={clasificacion.material}>
            {t(`materiales.${clasificacion.material}`)}
          </ChipMaterial>
          <ChipContaminacion valor={clasificacion.contaminacion} />
        </div>
        {clasificacion.confianza !== null && (
          <div className="dato">
            <span className="dato-etiqueta">{t('revisar.confianza')}</span>
            <span className="confianza" aria-hidden="true">
              <span style={{ inlineSize: `${Math.round(clasificacion.confianza * 100)}%` }} />
            </span>
            <b>{porcentaje.format(clasificacion.confianza)}</b>
          </div>
        )}
        {resumen && <p className="suave">{resumen}.</p>}
      </div>

      <SelectorCantidad
        cantidad={borrador.cantidad}
        onCambiar={(cantidad) => void actualizarBorrador({ cantidad })}
      />
      <LineaUbicacion ubicacion={envio.ubicacion} onReintentar={envio.pedirUbicacion} />
    </PantallaPaso>
  )
}
