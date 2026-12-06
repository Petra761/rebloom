import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { Link, type To } from 'react-router'
import { marcarDireccion, type Direccion } from '../../shared/movimiento/transiciones'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './boton.css'

type Variante = 'principal' | 'secundario' | 'texto'

type Comunes = {
  /** Una sola acción "principal" (naranja) por pantalla. */
  variante?: Variante
  icono?: NombreIcono
  iconoFinal?: NombreIcono
  grande?: boolean
  /** Por defecto ocupa todo el ancho; "auto" se ajusta al texto. */
  ancho?: 'completo' | 'auto'
  children?: ReactNode
}

function clases({ variante = 'secundario', grande, ancho = 'completo' }: Comunes, extra?: string) {
  return [
    'boton',
    `boton-${variante}`,
    grande && 'boton-grande',
    ancho === 'auto' && 'boton-auto',
    extra,
  ]
    .filter(Boolean)
    .join(' ')
}

type BotonProps = Comunes &
  ButtonHTMLAttributes<HTMLButtonElement> & {
    /** Deshabilita el botón y muestra el ícono de sincronizar girando. */
    cargando?: boolean
  }

export function Boton({
  variante,
  icono,
  iconoFinal,
  grande,
  ancho,
  cargando = false,
  className,
  children,
  disabled,
  type = 'button',
  ...resto
}: BotonProps) {
  return (
    <button
      type={type}
      className={clases({ variante, grande, ancho }, className)}
      disabled={disabled || cargando}
      aria-busy={cargando || undefined}
      data-anima-iconos=""
      {...resto}
    >
      {cargando ? (
        <Icono nombre="sincronizar" animacion="continua" />
      ) : (
        icono && <Icono nombre={icono} />
      )}
      {children && <span className="boton-etiqueta">{children}</span>}
      {iconoFinal && <Icono nombre={iconoFinal} />}
    </button>
  )
}

type EnlaceBotonProps = Comunes & {
  a: To
  direccion?: Direccion
  reemplazar?: boolean
  className?: string
}

/** Enlace con aspecto de botón; navega con View Transition en la dirección indicada. */
export function EnlaceBoton({
  a,
  direccion = 'avanzar',
  reemplazar,
  variante,
  icono,
  iconoFinal,
  grande,
  ancho,
  className,
  children,
}: EnlaceBotonProps) {
  return (
    <Link
      to={a}
      replace={reemplazar}
      viewTransition
      onClick={() => marcarDireccion(direccion)}
      className={clases({ variante, grande, ancho }, className)}
      data-anima-iconos=""
    >
      {icono && <Icono nombre={icono} />}
      {children && <span className="boton-etiqueta">{children}</span>}
      {iconoFinal && <Icono nombre={iconoFinal} />}
    </Link>
  )
}

type BotonIconoProps = ButtonHTMLAttributes<HTMLButtonElement> & {
  icono: NombreIcono
  /** Nombre accesible obligatorio: el botón no tiene texto visible. */
  etiqueta: string
}

export function BotonIcono({
  icono,
  etiqueta,
  className,
  type = 'button',
  ...resto
}: BotonIconoProps) {
  return (
    <button
      type={type}
      className={['boton-icono', className].filter(Boolean).join(' ')}
      aria-label={etiqueta}
      data-anima-iconos=""
      {...resto}
    >
      <Icono nombre={icono} />
    </button>
  )
}

type EnlaceIconoProps = {
  a: To
  icono: NombreIcono
  etiqueta: string
  direccion?: Direccion
  className?: string
}

export function EnlaceIcono({
  a,
  icono,
  etiqueta,
  direccion = 'volver',
  className,
}: EnlaceIconoProps) {
  return (
    <Link
      to={a}
      viewTransition
      onClick={() => marcarDireccion(direccion)}
      className={['boton-icono', className].filter(Boolean).join(' ')}
      aria-label={etiqueta}
      data-anima-iconos=""
    >
      <Icono nombre={icono} />
    </Link>
  )
}
