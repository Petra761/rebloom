import { useState, type ReactNode } from 'react'
import { Icono, type NombreIcono } from '../Icono/Icono'
import { MATERIAL, type Material } from './materiales'
import './chip.css'

type VarianteChip = 'ia' | 'estimado' | 'confirmado' | 'prueba' | 'pendiente-envio' | 'neutro'

type ChipProps = {
  variante?: VarianteChip
  icono?: NombreIcono
  /** continua para lo que está en curso (por ejemplo, "Pendiente de enviar"). */
  animacionIcono?: 'entrar' | 'continua'
  children: ReactNode
  className?: string
}

/** Chip genérico: siempre ícono y texto, nunca solo color. */
export function Chip({
  variante = 'neutro',
  icono,
  animacionIcono,
  children,
  className,
}: ChipProps) {
  return (
    <span className={['chip', `chip-${variante}`, className].filter(Boolean).join(' ')}>
      {icono && <Icono nombre={icono} tamano="sm" animacion={animacionIcono} />}
      <span>{children}</span>
    </span>
  )
}

/**
 * Cuenta los cambios de un valor para remontar el chip y repetir su animación.
 * En el primer render no anima: solo cuando el valor cambia.
 */
function useCambios<T>(valor: T) {
  const [visto, setVisto] = useState(valor)
  const [cambios, setCambios] = useState(0)
  if (visto !== valor) {
    setVisto(valor)
    setCambios(cambios + 1)
  }
  return cambios
}

/** Estados del lote (contrato) más los que solo existen en el teléfono. */
export type EstadoLote =
  | 'borrador'
  | 'publicado'
  | 'pendiente'
  | 'reservado'
  | 'recogido'
  | 'entregado'
  | 'recibido'
  | 'rechazado'
  | 'cerrado'

const ICONO_ESTADO: Record<EstadoLote, NombreIcono> = {
  borrador: 'editar',
  publicado: 'hoja',
  pendiente: 'sincronizar',
  reservado: 'reserva',
  recogido: 'camion',
  entregado: 'ubicacion',
  recibido: 'check',
  rechazado: 'alerta',
  cerrado: 'cerrar',
}

/** Estado de un lote. Al cambiar, el chip rebota y su ícono cuenta qué pasó. */
export function ChipEstado({ estado, children }: { estado: EstadoLote; children: ReactNode }) {
  const cambios = useCambios(estado)
  const clase = estado === 'entregado' ? 'recogido' : estado
  return (
    <span key={cambios} className={`chip e-${clase}`} data-cambio={cambios > 0 || undefined}>
      <Icono
        nombre={ICONO_ESTADO[estado]}
        tamano="sm"
        animacion={cambios > 0 ? 'entrar' : undefined}
      />
      <span>{children}</span>
    </span>
  )
}

/** Material con su color, ícono y nombre. */
export function ChipMaterial({ material, children }: { material: Material; children: ReactNode }) {
  const cambios = useCambios(material)
  const { clase, icono } = MATERIAL[material]
  return (
    <span key={cambios} className={`chip ${clase}`} data-cambio={cambios > 0 || undefined}>
      <Icono nombre={icono} tamano="sm" animacion={cambios > 0 ? 'entrar' : undefined} />
      <span>{children}</span>
    </span>
  )
}
