import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Boton, Icono, Logo, Pagina } from '../../components'
import { ICONOS, type NombreIcono } from '../../components/Icono/iconos'

const NOMBRES = Object.keys(ICONOS) as NombreIcono[]
const CONTINUAS: NombreIcono[] = ['sincronizar', 'reloj', 'microfono', 'ia']

export function IconosPage() {
  const { t } = useTranslation('vitrina')
  const [ronda, setRonda] = useState(0)
  const [rondaLogo, setRondaLogo] = useState(0)

  return (
    <Pagina titulo={t('titulo')} bajada={t('bajada')}>
      <section className="vitrina-seccion">
        <div className="vitrina-cabecera">
          <h2>{t('nav.iconos')}</h2>
          <Boton variante="secundario" ancho="auto" icono="ia" onClick={() => setRonda(ronda + 1)}>
            {t('iconos.repetir')}
          </Boton>
        </div>
        <p className="vitrina-ayuda">{t('iconos.ayuda')}</p>
        <div className="vitrina-iconos">
          {NOMBRES.map((nombre) => (
            <button key={nombre} type="button" className="vitrina-icono" data-anima-iconos="">
              <Icono
                key={ronda}
                nombre={nombre}
                tamano="lg"
                animacion={ronda > 0 ? 'entrar' : undefined}
              />
              <code>{nombre}</code>
            </button>
          ))}
        </div>
      </section>

      <section className="vitrina-seccion">
        <h2>{t('iconos.continuas')}</h2>
        <p className="vitrina-ayuda">{t('iconos.continuas_ayuda')}</p>
        <div className="vitrina-iconos">
          {CONTINUAS.map((nombre) => (
            <div key={nombre} className="vitrina-icono">
              <Icono nombre={nombre} tamano="lg" animacion="continua" />
              <code>{nombre}</code>
            </div>
          ))}
        </div>
      </section>

      <section className="vitrina-seccion">
        <div className="vitrina-cabecera">
          <h2>{t('iconos.logo')}</h2>
          <Boton
            variante="secundario"
            ancho="auto"
            icono="hoja"
            onClick={() => setRondaLogo(rondaLogo + 1)}
          >
            {t('iconos.repetir_logo')}
          </Boton>
        </div>
        <div className="vitrina-logos">
          <Logo
            key={`c${rondaLogo}`}
            etiqueta={t('app.nombre', { ns: 'common' })}
            animado
            className="vitrina-logo-grande"
          />
          <Logo
            key={`i${rondaLogo}`}
            etiqueta={t('app.nombre', { ns: 'common' })}
            variante="icono"
            animado
            className="vitrina-logo-grande"
          />
        </div>
      </section>
    </Pagina>
  )
}
