import { useEffect, useId, useRef, type ReactNode } from 'react'
import { Icono, type NombreIcono } from '../Icono/Icono'
import './dialogo.css'

type Props = {
  abierto: boolean
  icono?: NombreIcono
  titulo: ReactNode
  children?: ReactNode
  /** Acción segura (recibe el foco): cerrar sin hacer nada. */
  textoCancelar: ReactNode
  /** Acción que se confirma. */
  textoConfirmar: ReactNode
  /** Se llama al cerrarse: true si se confirmó; false con Cancelar, Esc o tocando fuera. */
  onCerrar: (confirmado: boolean) => void
}

/**
 * Confirmación con <dialog> nativo en modo modal: el navegador bloquea la página,
 * contiene el foco, cierra con Esc o el gesto de volver y devuelve el foco al botón.
 */
export function DialogoConfirmacion({
  abierto,
  icono = 'alerta',
  titulo,
  children,
  textoCancelar,
  textoConfirmar,
  onCerrar,
}: Props) {
  const ref = useRef<HTMLDialogElement>(null)
  const id = useId()
  const alCerrar = useRef(onCerrar)
  useEffect(() => {
    alCerrar.current = onCerrar
  })

  useEffect(() => {
    const dialogo = ref.current
    if (!dialogo) return
    if (abierto && !dialogo.open) dialogo.showModal()
    if (!abierto && dialogo.open) dialogo.close()
  }, [abierto])

  useEffect(() => {
    const dialogo = ref.current
    if (!dialogo) return
    const cerrar = () => {
      const confirmado = dialogo.returnValue === 'confirmar'
      dialogo.returnValue = ''
      alCerrar.current(confirmado)
    }
    dialogo.addEventListener('close', cerrar)
    return () => dialogo.removeEventListener('close', cerrar)
  }, [])

  return (
    <dialog
      ref={ref}
      className="dialogo"
      aria-labelledby={`${id}-titulo`}
      {...({ closedby: 'any' } as object)}
    >
      <div className="dialogo-icono">
        <Icono nombre={icono} tamano="lg" animacion={abierto ? 'entrar' : undefined} />
      </div>
      <h1 id={`${id}-titulo`} className="dialogo-titulo">
        {titulo}
      </h1>
      {children && <div className="dialogo-texto">{children}</div>}
      <form method="dialog" className="dialogo-acciones">
        <button className="boton boton-principal" value="cancelar" autoFocus>
          <span className="boton-etiqueta">{textoCancelar}</span>
        </button>
        <button className="boton boton-texto" value="confirmar">
          <span className="boton-etiqueta">{textoConfirmar}</span>
        </button>
      </form>
    </dialog>
  )
}
