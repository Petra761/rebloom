import { useId, useState, type InputHTMLAttributes, type ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './formulario.css'

type CampoTextoProps = InputHTMLAttributes<HTMLInputElement> & {
  etiqueta: ReactNode
  ayuda?: ReactNode
  /** Mensaje ya traducido. Si existe, el campo se marca y se sacude una vez. */
  error?: ReactNode
  /** Marca el campo sin mensaje propio (el mensaje está en un aviso de la pantalla). */
  invalido?: boolean
}

export function CampoTexto({
  etiqueta,
  ayuda,
  error,
  invalido,
  id,
  className,
  ...resto
}: CampoTextoProps) {
  const propio = useId()
  const idCampo = id ?? propio
  const idAyuda = `${idCampo}-ayuda`
  const idError = `${idCampo}-error`
  const descritoPor = [ayuda && idAyuda, error && idError].filter(Boolean).join(' ') || undefined
  const marcado = Boolean(error) || invalido

  return (
    <div
      className={['campo', className].filter(Boolean).join(' ')}
      data-error={marcado ? '' : undefined}
    >
      <label className="campo-etiqueta" htmlFor={idCampo}>
        {etiqueta}
      </label>
      <input
        id={idCampo}
        className="entrada"
        aria-invalid={marcado || undefined}
        aria-describedby={descritoPor}
        {...resto}
      />
      {ayuda && (
        <span id={idAyuda} className="campo-ayuda">
          {ayuda}
        </span>
      )}
      {error && (
        <span id={idError} className="campo-error">
          <Icono nombre="alerta" tamano="sm" animacion="entrar" />
          {error}
        </span>
      )}
    </div>
  )
}

export type OpcionDeGrupo<T extends string> = {
  valor: T
  etiqueta: ReactNode
  descripcion?: ReactNode
  icono?: NombreIcono
  /** Borde punteado: opciones de duda ("No sé"). */
  punteada?: boolean
}

type GrupoOpcionesProps<T extends string> = {
  leyenda: ReactNode
  nombre: string
  opciones: OpcionDeGrupo<T>[]
  valor: T | undefined
  onCambiar: (valor: T) => void
  /** fichas: píldoras que se acomodan; cuadricula: 2 columnas; tres: 3 columnas; lista: una por fila. */
  disposicion?: 'fichas' | 'cuadricula' | 'tres' | 'lista'
}

/** Opciones con radios nativos (teclado y lector de pantalla funcionan solos). */
export function GrupoOpciones<T extends string>({
  leyenda,
  nombre,
  opciones,
  valor,
  onCambiar,
  disposicion = 'cuadricula',
}: GrupoOpcionesProps<T>) {
  return (
    <fieldset className="grupo-opciones">
      <legend className="campo-etiqueta">{leyenda}</legend>
      <div className={`opciones opciones-${disposicion}`}>
        {opciones.map((o) => (
          <label
            key={o.valor}
            className="opcion"
            data-punteada={o.punteada || undefined}
            data-anima-iconos=""
          >
            <input
              type="radio"
              name={nombre}
              value={o.valor}
              checked={valor === o.valor}
              onChange={() => onCambiar(o.valor)}
            />
            {o.icono && (
              <Icono nombre={o.icono} tamano={disposicion === 'cuadricula' ? 'lg' : 'md'} />
            )}
            <span className="opcion-texto">
              {o.etiqueta}
              {o.descripcion && <span className="opcion-descripcion">{o.descripcion}</span>}
            </span>
          </label>
        ))}
      </div>
    </fieldset>
  )
}

type ContadorProps = {
  etiqueta: ReactNode
  valor: number
  onCambiar: (valor: number) => void
  min?: number
  max?: number
}

/** Número con − y +. La cifra rueda hacia arriba o abajo según el cambio. */
export function Contador({ etiqueta, valor, onCambiar, min = 0, max = 999 }: ContadorProps) {
  const { t } = useTranslation()
  const id = useId()
  const [visto, setVisto] = useState(valor)
  const [sentido, setSentido] = useState<'sube' | 'baja' | undefined>()
  if (visto !== valor) {
    setSentido(valor > visto ? 'sube' : 'baja')
    setVisto(valor)
  }

  return (
    <div className="campo">
      <span className="campo-etiqueta" id={id}>
        {etiqueta}
      </span>
      <div className="contador" role="group" aria-labelledby={id}>
        <button
          type="button"
          aria-label={t('contador.restar')}
          disabled={valor <= min}
          onClick={() => onCambiar(Math.max(min, valor - 1))}
        >
          −
        </button>
        <output className="contador-ventana" aria-live="polite">
          <span key={valor} className="contador-cifra" data-sentido={sentido}>
            {valor}
          </span>
        </output>
        <button
          type="button"
          aria-label={t('contador.sumar')}
          disabled={valor >= max}
          onClick={() => onCambiar(Math.min(max, valor + 1))}
        >
          +
        </button>
      </div>
    </div>
  )
}
