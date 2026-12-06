import type { CSSProperties, ReactNode } from 'react'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './estados.css'

type EsqueletoProps = {
  ancho?: string
  alto?: string
  forma?: 'linea' | 'bloque' | 'circulo'
}

/** Bloque gris que brilla mientras carga (quieto si se pide reducir movimiento). */
export function Esqueleto({ ancho = '100%', alto = '1em', forma = 'linea' }: EsqueletoProps) {
  return (
    <span
      className={`esqueleto esqueleto-${forma}`}
      style={{ inlineSize: ancho, blockSize: alto } as CSSProperties}
      aria-hidden="true"
    />
  )
}

/** Tarjeta de lote mientras carga. */
export function TarjetaEsqueleto() {
  return (
    <div className="tarjeta tarjeta-esqueleto" aria-hidden="true">
      <Esqueleto forma="bloque" ancho="88px" alto="88px" />
      <div className="tarjeta-esqueleto-datos">
        <Esqueleto ancho="70%" alto="18px" />
        <Esqueleto ancho="50%" alto="14px" />
        <Esqueleto ancho="35%" alto="14px" />
      </div>
    </div>
  )
}

type EstadoCentradoProps = {
  icono: NombreIcono
  tono?: 'exito' | 'alerta' | 'neutro'
  titulo: ReactNode
  /** Si es el título de la pantalla, recibe el foco al navegar. */
  esTituloDePagina?: boolean
  children?: ReactNode
  acciones?: ReactNode
}

/** Vacío, éxito o error a pantalla completa: el medallón surge y su ícono cuenta qué pasó. */
export function EstadoCentrado({
  icono,
  tono = 'exito',
  titulo,
  esTituloDePagina,
  children,
  acciones,
}: EstadoCentradoProps) {
  const Titulo = esTituloDePagina ? 'h1' : 'h2'
  return (
    <div className="estado-centrado">
      <div className={`medallon medallon-${tono}`}>
        <Icono nombre={icono} tamano="xl" animacion="entrar" />
      </div>
      <Titulo
        className="estado-centrado-titulo"
        tabIndex={esTituloDePagina ? -1 : undefined}
        data-titulo-pagina={esTituloDePagina ? '' : undefined}
      >
        {titulo}
      </Titulo>
      {children && <div className="estado-centrado-texto">{children}</div>}
      {acciones && <div className="estado-centrado-acciones">{acciones}</div>}
    </div>
  )
}
