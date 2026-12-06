import { useTranslation } from 'react-i18next'
import { Navigate, Outlet } from 'react-router'
import { EstadoCentrado } from '../components'
import { rutaInicio, useSesion, type Rol } from '../shared/sesion/sesion'

/** Rutas con sesión: sin sesión va a /entrar; con otro rol, a su propio inicio. */
export function RequiereSesion({ roles }: { roles: Rol[] }) {
  const sesion = useSesion()
  if (!sesion) return <Navigate to="/entrar" replace />
  if (!roles.includes(sesion.usuario.rol))
    return <Navigate to={rutaInicio(sesion.usuario.rol)} replace />
  return <Outlet />
}

/** Entrar y registrarse: con sesión no tienen sentido, se va al inicio del rol. */
export function SoloSinSesion() {
  const sesion = useSesion()
  return sesion ? <Navigate to={rutaInicio(sesion.usuario.rol)} replace /> : <Outlet />
}

/** La raíz lleva al inicio del rol o a entrar. */
export function Inicio() {
  const sesion = useSesion()
  return <Navigate to={sesion ? rutaInicio(sesion.usuario.rol) : '/entrar'} replace />
}

/** Inicio de cada rol mientras su bloque no está construido. */
export function InicioProvisional() {
  const { t } = useTranslation()
  const sesion = useSesion()
  return (
    <section className="pagina pagina-movil">
      <EstadoCentrado
        icono="hoja"
        titulo={t('provisional.titulo', { nombre: sesion?.usuario.nombre ?? '' })}
        esTituloDePagina
      >
        {t('provisional.texto')}
      </EstadoCentrado>
    </section>
  )
}
