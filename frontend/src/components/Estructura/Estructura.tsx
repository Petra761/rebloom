import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { NavLink, type To } from 'react-router'
import { IDIOMAS } from '../../shared/i18n/config'
import { marcarDireccion } from '../../shared/movimiento/transiciones'
import { useConexion, usePendientes } from '../../shared/offline/useConexion'
import { EnlaceIcono } from '../Boton/Boton'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './estructura.css'

type BarraAppProps = {
  /** Logo o botón de volver. */
  inicio?: ReactNode
  titulo?: ReactNode
  fin?: ReactNode
}

/** Barra superior fija. No se desliza al cambiar de pantalla: solo cambia su contenido. */
export function BarraApp({ inicio, titulo, fin }: BarraAppProps) {
  return (
    <header className="barra-app">
      {inicio}
      {titulo ? <span className="barra-app-titulo">{titulo}</span> : <span className="espacio" />}
      {fin && <div className="barra-app-fin">{fin}</div>}
    </header>
  )
}

/** Botón de volver de la barra: la pantalla anterior entra desde la izquierda. */
export function BotonVolver({ a }: { a: To }) {
  const { t } = useTranslation()
  return (
    <EnlaceIcono a={a} icono="flecha" etiqueta={t('navegacion.atras')} className="boton-volver" />
  )
}

export type ItemNavegacion = {
  a: To
  icono: NombreIcono
  etiqueta: ReactNode
  /** Solo marca activa la ruta exacta (para la ruta raíz de una sección). */
  exacta?: boolean
}

function Items({ items }: { items: ItemNavegacion[] }) {
  return items.map((item, i) => (
    <NavLink
      key={i}
      to={item.a}
      end={item.exacta}
      viewTransition
      onClick={() => marcarDireccion('lado')}
      className="nav-item"
      data-anima-iconos=""
    >
      <Icono nombre={item.icono} />
      <span>{item.etiqueta}</span>
    </NavLink>
  ))
}

/** Pestañas del rol, abajo en el celular. La marca activa se desliza a su lugar. */
export function NavInferior({ items, etiqueta }: { items: ItemNavegacion[]; etiqueta: string }) {
  return (
    <nav className="nav-inferior" aria-label={etiqueta}>
      <Items items={items} />
    </nav>
  )
}

/** Mismas secciones en una columna lateral (escritorio: centro de acopio). */
export function NavLateral({ items, etiqueta }: { items: ItemNavegacion[]; etiqueta: string }) {
  return (
    <nav className="nav-lateral" aria-label={etiqueta}>
      <Items items={items} />
    </nav>
  )
}

/** Punto de conexión y envíos pendientes. Mientras hay red y pendientes, el ícono gira. */
export function EstadoRed() {
  const { t } = useTranslation()
  const enLinea = useConexion()
  const pendientes = usePendientes()

  return (
    <span className="estado-red" data-en-linea={enLinea} role="status">
      <span className="estado-red-punto" aria-hidden="true" />
      <span>{enLinea ? t('conexion.en_linea') : t('conexion.sin_conexion')}</span>
      {pendientes > 0 && (
        <span className="estado-red-pendientes">
          <Icono
            nombre={enLinea ? 'sincronizar' : 'reloj'}
            tamano="sm"
            animacion={enLinea ? 'continua' : undefined}
          />
          {t('pendientes', { count: pendientes })}
        </span>
      )}
    </span>
  )
}

/** ES / EN con una marca que se desliza entre las dos opciones. */
export function SelectorIdioma() {
  const { t, i18n } = useTranslation()
  const actual = i18n.resolvedLanguage ?? 'es'
  return (
    <div
      className="selector-idioma"
      role="group"
      aria-label={t('idioma.etiqueta')}
      data-elegido={IDIOMAS.indexOf(actual as (typeof IDIOMAS)[number])}
    >
      <span className="selector-idioma-marca" aria-hidden="true" />
      {IDIOMAS.map((idioma) => (
        <button
          key={idioma}
          type="button"
          lang={idioma}
          aria-pressed={actual === idioma}
          aria-label={t(`idioma.${idioma}`)}
          onClick={() => void i18n.changeLanguage(idioma)}
        >
          {idioma.toUpperCase()}
        </button>
      ))}
    </div>
  )
}

type PaginaProps = {
  titulo: ReactNode
  /** Texto bajo el título. */
  bajada?: ReactNode
  /** Acción al lado del título (escritorio). */
  accion?: ReactNode
  children: ReactNode
  /** Acciones fijas al pie (la principal va aquí en el celular). */
  pie?: ReactNode
  ancho?: 'movil' | 'escritorio'
}

/**
 * Contenido de una pantalla. El título recibe el foco al navegar
 * (useFocoAlNavegar) y el contenido entra escalonado.
 */
export function Pagina({ titulo, bajada, accion, children, pie, ancho = 'movil' }: PaginaProps) {
  return (
    <section className={`pagina pagina-${ancho}`}>
      <div className="pagina-cabecera">
        <div>
          <h1 className="pagina-titulo" tabIndex={-1} data-titulo-pagina="">
            {titulo}
          </h1>
          {bajada && <p className="pagina-bajada">{bajada}</p>}
        </div>
        {accion}
      </div>
      <div className="pagina-contenido">{children}</div>
      {pie && <div className="pagina-pie">{pie}</div>}
    </section>
  )
}
