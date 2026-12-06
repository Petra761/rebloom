import type { FormEvent, ReactNode } from 'react'
import type { To } from 'react-router'
import { BotonVolver } from '../../../components'

type Props = {
  volverA: To
  titulo: ReactNode
  children: ReactNode
  /** Acciones al pie (la principal primero). */
  pie?: ReactNode
  /** Si se da, la pantalla es un formulario y el pie envía. */
  onEnviar?: (e: FormEvent<HTMLFormElement>) => void
}

/** Pantalla de un paso de publicar: volver y título arriba, acciones fijas al pie. */
export function PantallaPaso({ volverA, titulo, children, pie, onEnviar }: Props) {
  const contenido = (
    <>
      <div className="paso-cabecera">
        <BotonVolver a={volverA} />
        <h1 className="paso-titulo" tabIndex={-1} data-titulo-pagina="">
          {titulo}
        </h1>
      </div>
      <div className="pagina-contenido">{children}</div>
      {pie && <div className="pagina-pie">{pie}</div>}
    </>
  )
  return onEnviar ? (
    <form className="pagina pagina-movil publicar" onSubmit={onEnviar}>
      {contenido}
    </form>
  ) : (
    <section className="pagina pagina-movil publicar">{contenido}</section>
  )
}
