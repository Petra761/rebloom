import { useEffect, useRef } from 'react'
import { useLocation } from 'react-router'

/**
 * Las View Transitions no mueven el foco. Al cambiar de pantalla, lo pasa al
 * título de la nueva (h1 con data-titulo-pagina) para que teclado y lector de
 * pantalla no queden en un elemento que ya no existe. No actúa en la carga inicial.
 */
export function useFocoAlNavegar() {
  const { pathname } = useLocation()
  const primera = useRef(true)

  useEffect(() => {
    if (primera.current) {
      primera.current = false
      return
    }
    const id = requestAnimationFrame(() => {
      document.querySelector<HTMLElement>('[data-titulo-pagina]')?.focus({ preventScroll: true })
    })
    return () => cancelAnimationFrame(id)
  }, [pathname])
}
