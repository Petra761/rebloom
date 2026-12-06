import { useEffect, useRef, useState, type ChangeEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Boton, EnlaceBoton, Icono } from '../../../components'
import { useNavegar } from '../../../shared/movimiento/transiciones'
import { guardarBorrador, leerBorrador, nuevoBorrador } from '../hooks/borrador'
import { archivoAJpeg } from '../hooks/imagen'
import { useCamara } from '../hooks/useCamara'
import './publicar.css'

/**
 * Publicar, paso 1 (prototipo "Publicar · foto, dictado o texto").
 * La foto es la acción principal; dictar, escribir y galería son los otros caminos.
 * Funciona sin conexión: la foto queda en el borrador del teléfono.
 */
export function CamaraPage() {
  const { t } = useTranslation('publicar')
  const navegar = useNavegar()
  const { videoRef, estado, iniciar, capturar } = useCamara()
  const archivo = useRef<HTMLInputElement>(null)
  const [destello, setDestello] = useState(0)
  const [ocupado, setOcupado] = useState(false)

  useEffect(() => {
    void iniciar()
  }, [iniciar])

  async function usarFoto(foto: Blob) {
    const deFoto = { foto, fotoId: crypto.randomUUID(), fotoEstado: 'local' as const }
    const actual = await leerBorrador()
    // "Tomar foto del lote" desde la interpretación o el formulario: se suma a lo
    // que ya estaba y se vuelve a esa pantalla para publicar.
    if (actual?.volverA) {
      await guardarBorrador({ ...actual, ...deFoto, volverA: undefined })
      navegar(`/negocio/${actual.volverA}`, 'avanzar', true)
    } else {
      await guardarBorrador(nuevoBorrador(deFoto))
      navegar('/negocio/revisar')
    }
  }

  async function tomarFoto() {
    setOcupado(true)
    setDestello((d) => d + 1)
    try {
      await usarFoto(await capturar())
    } finally {
      setOcupado(false)
    }
  }

  async function elegirDeGaleria(e: ChangeEvent<HTMLInputElement>) {
    const elegido = e.target.files?.[0]
    e.target.value = ''
    if (!elegido) return
    setOcupado(true)
    try {
      await usarFoto(await archivoAJpeg(elegido))
    } finally {
      setOcupado(false)
    }
  }

  const activa = estado.tipo === 'activa'

  return (
    <section className="pagina pagina-movil publicar publicar-camara">
      <h1 className="paso-titulo" tabIndex={-1} data-titulo-pagina="">
        {t('camara.titulo')}
      </h1>

      <div className="visor" data-activa={activa || undefined}>
        <video
          ref={videoRef}
          className="visor-video"
          hidden={!activa}
          aria-label={t('camara.vista_previa')}
          playsInline
          muted
        />
        {destello > 0 && <span key={destello} className="visor-destello" aria-hidden="true" />}
        {activa && <div className="visor-guia" aria-hidden="true" />}
        {estado.tipo === 'error' ? (
          <p className="visor-mensaje" role="alert">
            <Icono nombre="camara" tamano="lg" animacion="entrar" />
            {t(`camara.errores.${estado.error}`)}
          </p>
        ) : !activa ? (
          <p className="visor-mensaje" role="status">
            <Icono nombre="camara" tamano="lg" animacion="continua" />
            {t('camara.activando')}
          </p>
        ) : (
          <p className="visor-consejo">{t('camara.consejo')}</p>
        )}
      </div>

      <button
        type="button"
        className="disparador"
        aria-label={t('camara.disparador')}
        disabled={!activa || ocupado}
        onClick={() => void tomarFoto()}
      />

      <div className="caminos">
        <EnlaceBoton a="/negocio/escribir?dictar=1" icono="microfono" className="camino">
          {t('camara.dictar')}
        </EnlaceBoton>
        <EnlaceBoton a="/negocio/escribir" icono="editar" className="camino">
          {t('camara.escribir')}
        </EnlaceBoton>
        <Boton icono="caja" className="camino" onClick={() => archivo.current?.click()}>
          {t('camara.galeria')}
        </Boton>
        <input
          ref={archivo}
          type="file"
          accept="image/*"
          hidden
          onChange={(e) => void elegirDeGaleria(e)}
        />
      </div>
    </section>
  )
}
