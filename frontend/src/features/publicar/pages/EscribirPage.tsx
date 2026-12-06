import { useId, useState, type FormEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { useSearchParams } from 'react-router'
import { Aviso, Boton, Icono } from '../../../components'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { useConexion } from '../../../shared/offline/useConexion'
import { PantallaPaso } from '../components/PantallaPaso'
import { guardarBorrador, nuevoBorrador } from '../hooks/borrador'
import { useDictado } from '../hooks/useDictado'
import './publicar.css'

/**
 * Dictar o escribir (prototipo "Dictar o escribir"). Se graba la voz y la IA del
 * backend la pasa a texto, que el negocio puede corregir. Sin conexión el
 * micrófono se deshabilita y se sigue al formulario manual.
 */
export function EscribirPage() {
  const { t, i18n } = useTranslation('publicar')
  const navegar = useNavegar()
  const enLinea = useConexion()
  const [parametros] = useSearchParams()
  const id = useId()
  const [texto, setTexto] = useState('')
  const idioma = i18n.resolvedLanguage === 'en' ? 'en' : 'es'
  // Lo dictado se suma a lo que ya estaba escrito.
  const dictado = useDictado(idioma, (dicho) =>
    setTexto((previo) => (previo.trim() ? `${previo.trim()} ${dicho}` : dicho)),
  )
  const grabando = dictado.escuchando || dictado.ocupado

  async function alEnviar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    if (grabando) return
    const descripcion = texto.trim()
    if (!descripcion) return
    await guardarBorrador(nuevoBorrador({ descripcion }))
    navegar(enLinea ? '/negocio/interpretacion' : '/negocio/manual')
  }

  return (
    <PantallaPaso
      volverA="/negocio"
      titulo={t('escribir.titulo')}
      onEnviar={(e) => void alEnviar(e)}
      pie={
        <Boton
          type="submit"
          variante="secundario"
          icono={enLinea ? 'ia' : 'editar'}
          disabled={!texto.trim() || grabando}
        >
          {enLinea ? t('escribir.interpretar') : t('revisar.llenar_a_mano')}
        </Boton>
      }
    >
      <p className="suave" id={`${id}-ayuda`}>
        {t('escribir.ayuda')}
      </p>
      {!enLinea && (
        <Aviso tipo="alerta" icono="sin-conexion">
          {t('escribir.sin_conexion')}
        </Aviso>
      )}

      <label className="visualmente-oculto" htmlFor={`${id}-texto`}>
        {t('escribir.etiqueta')}
      </label>
      <textarea
        id={`${id}-texto`}
        className="area-texto"
        rows={4}
        value={texto}
        placeholder={t('escribir.ejemplo')}
        aria-describedby={`${id}-ayuda`}
        data-escuchando={dictado.escuchando || undefined}
        aria-busy={dictado.transcribiendo || undefined}
        onChange={(e) => setTexto(e.target.value)}
      />

      {dictado.soportado && (
        <div className="dictado">
          <div className="dictado-estado" role="status">
            {dictado.escuchando && (
              <span className="chip chip-pendiente-envio">
                <Icono nombre="microfono" tamano="sm" animacion="continua" />
                <span>{t('escribir.escuchando')}</span>
              </span>
            )}
            {dictado.transcribiendo && (
              <span className="chip chip-ia">
                <Icono nombre="ia" tamano="sm" animacion="continua" />
                <span>{t('escribir.transcribiendo')}</span>
              </span>
            )}
          </div>
          <button
            type="button"
            className="microfono"
            data-escuchando={dictado.escuchando || undefined}
            aria-pressed={dictado.escuchando}
            aria-label={dictado.escuchando ? t('escribir.detener') : t('escribir.dictar')}
            disabled={!enLinea || dictado.ocupado}
            autoFocus={parametros.has('dictar')}
            onClick={() => (dictado.escuchando ? dictado.detener() : void dictado.iniciar())}
          >
            <Icono nombre="microfono" tamano="xl" />
          </button>
          {dictado.error && (
            <p className="campo-error" role="alert">
              <Icono nombre="alerta" tamano="sm" animacion="entrar" />
              {t(`escribir.errores.${dictado.error}`)}
            </p>
          )}
          <p className="suave dictado-nota">{t('escribir.puedes_corregir')}</p>
        </div>
      )}
    </PantallaPaso>
  )
}
