import { useTranslation } from 'react-i18next'
import { Outlet, useLocation } from 'react-router'
import { NavInferior, type ItemNavegacion } from '../components'

// Las pestañas solo se ven en las pantallas de inicio de cada sección, no a mitad de un flujo.
const RUTAS_CON_PESTANAS = ['/negocio', '/negocio/lotes', '/negocio/precios']

/** Secciones del negocio generador con su navegación inferior. */
export function NegocioLayout() {
  const { t } = useTranslation('publicar')
  const { pathname } = useLocation()
  const conPestanas = RUTAS_CON_PESTANAS.includes(pathname.replace(/\/$/, ''))
  const items: ItemNavegacion[] = [
    { a: '/negocio', icono: 'camara', etiqueta: t('nav.publicar'), exacta: true },
    { a: '/negocio/lotes', icono: 'caja', etiqueta: t('nav.mis_lotes') },
    { a: '/negocio/precios', icono: 'dinero', etiqueta: t('nav.precios') },
  ]
  return (
    <>
      <div className="seccion-contenido">
        <Outlet />
      </div>
      {conPestanas && <NavInferior items={items} etiqueta={t('nav.etiqueta')} />}
    </>
  )
}
