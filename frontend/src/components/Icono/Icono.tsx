import { ICONOS, type NombreIcono } from './iconos'
import './icono.css'

type Props = {
  nombre: NombreIcono
  tamano?: 'sm' | 'md' | 'lg' | 'xl'
  /**
   * entrar: se anima una vez al aparecer (remontarlo con otra key lo repite).
   * continua: se repite mientras dure algo (sincronizando, escuchando, cuenta regresiva).
   * Sin valor: solo se anima al pasar el puntero o presionar el control que lo contiene.
   */
  animacion?: 'entrar' | 'continua'
  /** Texto para lectores de pantalla. Sin él, el ícono es decorativo. */
  etiqueta?: string
  className?: string
}

export function Icono({ nombre, tamano = 'md', animacion, etiqueta, className }: Props) {
  return (
    <svg
      viewBox="0 0 24 24"
      className={['icono', `icono-${nombre}`, `icono-${tamano}`, className]
        .filter(Boolean)
        .join(' ')}
      data-animacion={animacion}
      role={etiqueta ? 'img' : undefined}
      aria-label={etiqueta}
      aria-hidden={etiqueta ? undefined : true}
      focusable="false"
    >
      {ICONOS[nombre]}
    </svg>
  )
}

export type { NombreIcono }
