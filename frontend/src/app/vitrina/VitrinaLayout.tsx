import { useTranslation } from 'react-i18next'
import { Outlet } from 'react-router'
import { NavInferior, type ItemNavegacion } from '../../components'
import { i18n } from '../../shared/i18n/config'
import en from './i18n/en.json'
import es from './i18n/es.json'
import './vitrina.css'

// Solo se carga en desarrollo (ruta perezosa): registra aquí sus textos.
i18n.addResourceBundle('es', 'vitrina', es, true, true)
i18n.addResourceBundle('en', 'vitrina', en, true, true)

/** Vitrina de componentes y animaciones. Solo en modo desarrollo. */
export function VitrinaLayout() {
  const { t } = useTranslation('vitrina')
  const items: ItemNavegacion[] = [
    { a: '/vitrina', icono: 'ia', etiqueta: t('nav.iconos'), exacta: true },
    { a: '/vitrina/componentes', icono: 'caja', etiqueta: t('nav.componentes') },
    { a: '/vitrina/movimiento', icono: 'flecha', etiqueta: t('nav.movimiento') },
  ]
  return (
    <div className="vitrina">
      <div className="vitrina-contenido">
        <Outlet />
      </div>
      <NavInferior items={items} etiqueta={t('nav.etiqueta')} />
    </div>
  )
}
