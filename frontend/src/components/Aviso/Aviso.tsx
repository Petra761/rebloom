import type { ReactNode } from 'react'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './aviso.css'

type TipoAviso = 'info' | 'alerta' | 'error' | 'exito'

const ICONO: Record<TipoAviso, NombreIcono> = {
  info: 'hoja',
  alerta: 'alerta',
  error: 'alerta',
  exito: 'check',
}

type AvisoProps = {
  tipo?: TipoAviso
  icono?: NombreIcono
  titulo?: ReactNode
  children?: ReactNode
}

/** Mensaje dentro de la pantalla. Entra deslizándose; el de error se sacude una vez. */
export function Aviso({ tipo = 'info', icono, titulo, children }: AvisoProps) {
  return (
    <div className={`aviso aviso-${tipo}`} role={tipo === 'error' ? 'alert' : 'status'}>
      <Icono nombre={icono ?? ICONO[tipo]} animacion="entrar" />
      <div>
        {titulo && <b className="aviso-titulo">{titulo}</b>}
        {children}
      </div>
    </div>
  )
}

type BandaProps = {
  tipo: 'sin-conexion' | 'prueba'
  children: ReactNode
}

/** Banda a todo el ancho bajo la barra: sin conexión o datos de prueba. */
export function Banda({ tipo, children }: BandaProps) {
  return (
    <div className={`banda banda-${tipo}`} role="status">
      <Icono nombre={tipo === 'prueba' ? 'prueba' : 'sin-conexion'} animacion="entrar" />
      <span>{children}</span>
    </div>
  )
}
