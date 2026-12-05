import logo from '../shared/assets/rebloom-completo.svg'
import { useTranslation } from 'react-i18next'
import { Outlet } from 'react-router'
import { IDIOMAS } from '../shared/i18n/config'
import { useConexion, usePendientes } from '../shared/offline/useConexion'
import './app.css'

export function App() {
  const { t, i18n } = useTranslation()
  const enLinea = useConexion()
  const pendientes = usePendientes()

  return (
    <div className="app">
      <header className="app-cabecera">
        <img className="app-logo" src={logo} alt={t('app.nombre')} />
        <span className="app-conexion" data-en-linea={enLinea} role="status">
          {enLinea ? t('conexion.en_linea') : t('conexion.sin_conexion')}
          {pendientes > 0 && ` · ${t('pendientes', { count: pendientes })}`}
        </span>
        <label>
          <span className="visualmente-oculto">{t('idioma.etiqueta')}</span>
          <select
            value={i18n.resolvedLanguage}
            onChange={(e) => void i18n.changeLanguage(e.target.value)}
          >
            {IDIOMAS.map((idioma) => (
              <option key={idioma} value={idioma}>
                {t(`idioma.${idioma}`)}
              </option>
            ))}
          </select>
        </label>
      </header>
      <main className="app-contenido">
        <Outlet />
      </main>
    </div>
  )
}
