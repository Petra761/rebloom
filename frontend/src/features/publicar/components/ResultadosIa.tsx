import { useTranslation } from 'react-i18next'
import { Aviso, Boton, EnlaceBoton, Esqueleto, EstadoCentrado, Icono } from '../../../components'
import type { BorradorLote } from '../types'
import { FotoLote } from './FotoLote'
import { PantallaPaso } from './PantallaPaso'

type Comunes = { borrador: BorradorLote; volverA: string }

/** Revisando la foto o el texto: esqueleto mientras la IA responde. */
export function Clasificando({ borrador, volverA, texto }: Comunes & { texto: string }) {
  const { t } = useTranslation('publicar')
  return (
    <PantallaPaso
      volverA={volverA}
      titulo={t('revisar.tu_material')}
      pie={
        <EnlaceBoton a="/negocio/manual" icono="editar">
          {t('revisar.llenar_a_mano')}
        </EnlaceBoton>
      }
    >
      {borrador.foto && <FotoLote foto={borrador.foto} tamano="grande" />}
      <p className="linea revisando" role="status">
        <Icono nombre="sincronizar" animacion="continua" />
        <b>{texto}</b>
      </p>
      <div className="tarjeta revisando-esqueleto" aria-hidden="true">
        <Esqueleto ancho="60%" alto="22px" />
        <Esqueleto alto="16px" />
        <Esqueleto ancho="80%" alto="16px" />
      </div>
      <p className="suave">{t('revisar.tarda')}</p>
    </PantallaPaso>
  )
}

/** NEED_NEW_PHOTO: la foto no deja ver el material. */
export function FotoInsuficiente({ borrador, volverA }: Comunes) {
  const { t } = useTranslation('publicar')
  return (
    <PantallaPaso
      volverA={volverA}
      titulo={t('revisar.tu_material')}
      pie={
        <>
          <EnlaceBoton a="/negocio" variante="principal" icono="camara" direccion="volver">
            {t('revisar.tomar_otra')}
          </EnlaceBoton>
          <EnlaceBoton a="/negocio/manual">{t('revisar.llenar_a_mano')}</EnlaceBoton>
        </>
      }
    >
      {borrador.foto && <FotoLote foto={borrador.foto} tamano="grande" borrosa />}
      <Aviso tipo="alerta" icono="camara" titulo={t('revisar.insuficiente_titulo')}>
        {t('revisar.insuficiente_texto')}
      </Aviso>
    </PantallaPaso>
  )
}

/** UNRECOGNIZED: la IA no sabe qué material es; el negocio lo elige. */
export function NoReconoce({ borrador, volverA }: Comunes) {
  const { t } = useTranslation('publicar')
  return (
    <PantallaPaso
      volverA={volverA}
      titulo={t('revisar.tu_material')}
      pie={
        <>
          <EnlaceBoton a="/negocio/manual" variante="principal">
            {t('revisar.elegir_material')}
          </EnlaceBoton>
          <EnlaceBoton a="/negocio" icono="camara" direccion="volver">
            {t('revisar.otra_foto')}
          </EnlaceBoton>
        </>
      }
    >
      {borrador.foto && <FotoLote foto={borrador.foto} />}
      <span className="chip m-desconocido chip-alto">
        <Icono nombre="alerta" tamano="sm" animacion="entrar" />
        <span>{t('revisar.no_identificado')}</span>
      </span>
      <Aviso tipo="info" icono="ia" titulo={t('revisar.no_reconoce_titulo')}>
        {t('revisar.no_reconoce_texto')}
      </Aviso>
    </PantallaPaso>
  )
}

/** 503 ia_no_disponible (o sin respuesta): se publica igual con el formulario manual. */
export function IaNoDisponible({
  borrador,
  volverA,
  onReintentar,
}: Comunes & { onReintentar: () => void }) {
  const { t } = useTranslation('publicar')
  return (
    <PantallaPaso
      volverA={volverA}
      titulo={t('revisar.tu_material')}
      pie={
        <>
          <EnlaceBoton a="/negocio/manual" variante="principal" icono="editar">
            {t('revisar.llenar_a_mano')}
          </EnlaceBoton>
          <Boton icono="sincronizar" onClick={onReintentar}>
            {t('revisar.intentar_de_nuevo')}
          </Boton>
        </>
      }
    >
      <EstadoCentrado icono="ia" tono="alerta" titulo={t('revisar.no_disponible_titulo')}>
        {borrador.foto
          ? t('revisar.no_disponible_texto')
          : t('revisar.no_disponible_texto_sin_foto')}
      </EstadoCentrado>
    </PantallaPaso>
  )
}
