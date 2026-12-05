/*
 * SPIKE PROVISIONAL: pantalla funcional sin dirección visual aprobada.
 * Se rehace al aprobar el prototipo (docs/guias/diseno-visual.md).
 */
import { useRef, useState, type ChangeEvent } from 'react'
import { useTranslation } from 'react-i18next'
import type { ResultadoEnvio } from '../../../shared/http/cliente'
import { enviarFoto } from '../api/enviarFoto'
import { FotoCapturada } from '../components/FotoCapturada'
import { VistaPrevia } from '../components/VistaPrevia'
import { archivoAJpeg } from '../hooks/imagen'
import { useCamara } from '../hooks/useCamara'
import type { FotoRecibida } from '../types'
import './camara.css'

export function CamaraPage() {
  const { t } = useTranslation('camara')
  const { videoRef, estado, iniciar, detener, capturar } = useCamara()
  const [foto, setFoto] = useState<Blob | null>(null)
  const [enviando, setEnviando] = useState(false)
  const [resultado, setResultado] = useState<ResultadoEnvio<FotoRecibida> | null>(null)
  const archivoRef = useRef<HTMLInputElement>(null)

  const alCapturar = async () => {
    setFoto(await capturar())
    detener()
  }

  const alElegirArchivo = async (e: ChangeEvent<HTMLInputElement>) => {
    const archivo = e.target.files?.[0]
    e.target.value = ''
    if (archivo) setFoto(await archivoAJpeg(archivo))
  }

  const alRepetir = () => {
    setFoto(null)
    setResultado(null)
    void iniciar()
  }

  const alEnviar = async () => {
    if (!foto) return
    setEnviando(true)
    try {
      setResultado(await enviarFoto(foto))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section className="camara" aria-labelledby="camara-titulo">
      <h1 id="camara-titulo">{t('titulo')}</h1>
      <p className="camara-aviso">{t('aviso_provisional')}</p>

      {foto ? (
        <FotoCapturada foto={foto} />
      ) : (
        <VistaPrevia videoRef={videoRef} visible={estado.tipo === 'activa'} />
      )}

      {estado.tipo === 'error' && !foto && (
        <p className="camara-estado" data-tipo="error" role="alert">
          {t(`errores.${estado.error}`)}
        </p>
      )}

      <div className="camara-acciones">
        {!foto && estado.tipo !== 'activa' && (
          <button
            type="button"
            onClick={() => void iniciar()}
            disabled={estado.tipo === 'pidiendo' || estado.tipo === 'error'}
          >
            {t('activar')}
          </button>
        )}
        {!foto && estado.tipo === 'activa' && (
          <button type="button" onClick={() => void alCapturar()}>
            {t('capturar')}
          </button>
        )}
        {!foto && (
          <button type="button" className="secundario" onClick={() => archivoRef.current?.click()}>
            {t('elegir_archivo')}
          </button>
        )}
        {foto && !resultado && (
          <>
            <button type="button" onClick={() => void alEnviar()} disabled={enviando}>
              {enviando ? t('enviando') : t('enviar')}
            </button>
            <button type="button" className="secundario" onClick={alRepetir} disabled={enviando}>
              {t('repetir')}
            </button>
          </>
        )}
        {resultado && (
          <button type="button" onClick={alRepetir}>
            {t('otra_foto')}
          </button>
        )}
      </div>

      <input
        ref={archivoRef}
        type="file"
        accept="image/*"
        capture="environment"
        hidden
        onChange={(e) => void alElegirArchivo(e)}
      />

      {resultado && (
        <p className="camara-estado" data-tipo={resultado.estado} role="status">
          {resultado.estado === 'error'
            ? t('estado.error', { codigo: resultado.codigo })
            : t(`estado.${resultado.estado}`)}
        </p>
      )}
    </section>
  )
}
