import type { CSSProperties, HTMLAttributes, ReactNode } from 'react'
import './tarjeta.css'

type Props = HTMLAttributes<HTMLElement> & {
  elemento?: 'div' | 'article' | 'li' | 'section'
  /** Se levanta al pasar el puntero y se hunde al presionar (tarjetas que abren algo). */
  interactiva?: boolean
  /** Borde bosque: la opción elegida en una lista de tarjetas. */
  elegida?: boolean
  /** Posición en una lista: escalona la entrada de las tarjetas. */
  indice?: number
  children: ReactNode
}

export function Tarjeta({
  elemento: Elemento = 'div',
  interactiva,
  elegida,
  indice,
  className,
  style,
  children,
  ...resto
}: Props) {
  const estilo = indice === undefined ? style : ({ ...style, '--i': indice } as CSSProperties)
  return (
    <Elemento
      className={[
        'tarjeta',
        interactiva && 'tarjeta-interactiva',
        elegida && 'tarjeta-elegida',
        indice !== undefined && 'mv-entrar',
        className,
      ]
        .filter(Boolean)
        .join(' ')}
      style={estilo}
      {...resto}
    >
      {children}
    </Elemento>
  )
}
