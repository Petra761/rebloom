import { useTranslation } from 'react-i18next'
import { Navigate } from 'react-router'
import { Aviso, Boton, ChipMaterial, EnlaceBoton, Icono } from '../../../components'
import { claveDeError } from '../../../shared/http/errores'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useConexion } from '../../../shared/offline/useConexion'
import { ChipContaminacion, ChipIa } from '../components/Chips'
import { FotoLote } from '../components/FotoLote'
import { LineaUbicacion } from '../components/LineaUbicacion'
import { PantallaPaso } from '../components/PantallaPaso'
import { Clasificando, IaNoDisponible, NoReconoce } from '../components/ResultadosIa'
import { SelectorCantidad } from '../components/SelectorCantidad'
import { actualizarBorrador, useBorrador } from '../hooks/borrador'
import { useClasificacion } from '../hooks/useClasificacion'
import { usePublicar } from '../hooks/usePublicar'
import type { BorradorLote, Clasificacion } from '../types'
import './publicar.css'

/** Lo que la IA entendió del texto, pendiente de confirmar (prototipo "Interpretación"). */
export function InterpretacionPage() {
  const { t } = useTranslation('publicar')
  const borrador = useBorrador()
  const enLinea = useConexion()
  const ia = useClasificacion(borrador, 'texto')

  if (borrador === undefined) return null
  if (!borrador?.descripcion) return <Navigate to="/negocio/escribir" replace />
  if (!borrador.clasificacion && !enLinea) return <Navigate to="/negocio/manual" replace />

  const volverA = '/negocio/escribir'
  if (ia.fase === 'error')
    return <IaNoDisponible borrador={borrador} volverA={volverA} onReintentar={ia.reintentar} />
  if (!borrador.clasificacion)
    return (
      <Clasificando borrador={borrador} volverA={volverA} texto={t('interpretacion.cargando')} />
    )
  if (borrador.clasificacion.resultado !== 'OK')
    return <NoReconoce borrador={borrador} volverA={volverA} />
  return <Interpretacion borrador={borrador} clasificacion={borrador.clasificacion} />
}

function Interpretacion({
  borrador,
  clasificacion,
}: {
  borrador: BorradorLote
  clasificacion: Clasificacion
}) {
  const { t } = useTranslation('publicar')
  const navegar = useNavegar()
  const envio = usePublicar()

  async function agregarFoto() {
    await actualizarBorrador({ volverA: 'interpretacion' })
    navegar('/negocio', 'volver')
  }

  return (
    <PantallaPaso
      volverA="/negocio/escribir"
      titulo={t('interpretacion.titulo')}
      onEnviar={(e) => {
        e.preventDefault()
        if (!borrador.foto) void agregarFoto()
        else void envio.publicar(borrador, borrador.descripcion ?? '')
      }}
      pie={
        // El contrato exige una foto del lote: sin ella, el paso que sigue es tomarla.
        borrador.foto ? (
          <Boton
            type="submit"
            variante="principal"
            disabled={!envio.puedePublicar}
            cargando={envio.publicando}
          >
            {t('interpretacion.si_publicar')}
          </Boton>
        ) : (
          <Boton type="submit" variante="principal" icono="camara">
            {t('foto_requerida.tomar')}
          </Boton>
        )
      }
    >
      {envio.error && (
        <Aviso key={envio.error.intento} tipo="error">
          {t(claveDeError(envio.error.codigo), { ns: 'common' })}
        </Aviso>
      )}
      <blockquote className="texto-usuario">“{borrador.descripcion}”</blockquote>
      {borrador.foto && <FotoLote foto={borrador.foto} tamano="mini" />}

      <div className="sugerencia">
        <div className="linea separada">
          <ChipIa>{t('interpretacion.ia')}</ChipIa>
          <span className="chip e-pendiente">
            <Icono nombre="reloj" tamano="sm" />
            <span>{t('interpretacion.sin_confirmar')}</span>
          </span>
        </div>
        <div className="dato">
          <span className="dato-etiqueta">{t('interpretacion.material')}</span>
          <ChipMaterial material={clasificacion.material}>
            {t(`materiales.${clasificacion.material}`)}
          </ChipMaterial>
        </div>
        {clasificacion.estadoVisual && (
          <div className="dato">
            <span className="dato-etiqueta">{t('interpretacion.estado')}</span>
            <b>{clasificacion.estadoVisual}</b>
          </div>
        )}
        <div className="dato">
          <span className="dato-etiqueta">{t('interpretacion.limpieza')}</span>
          <ChipContaminacion valor={clasificacion.contaminacion} />
        </div>
        <EnlaceBoton
          a="/negocio/manual"
          variante="texto"
          icono="editar"
          ancho="auto"
          className="corregir"
        >
          {t('interpretacion.corregir_algo')}
        </EnlaceBoton>
      </div>

      <SelectorCantidad
        cantidad={borrador.cantidad}
        onCambiar={(cantidad) => void actualizarBorrador({ cantidad })}
      />
      <LineaUbicacion ubicacion={envio.ubicacion} onReintentar={envio.pedirUbicacion} />
      {!borrador.foto && (
        <Aviso tipo="info" icono="camara">
          {t('foto_requerida.texto')}
        </Aviso>
      )}
    </PantallaPaso>
  )
}
