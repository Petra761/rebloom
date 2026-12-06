import { useCallback } from 'react'
import { flushSync } from 'react-dom'
import { useNavigate, type To } from 'react-router'

/** Hacia dónde va el usuario: decide qué animación usa el cambio de pantalla. */
export type Direccion = 'avanzar' | 'volver' | 'lado'

/** Marca la dirección en <html>; movimiento.css la lee durante la View Transition. */
export function marcarDireccion(direccion: Direccion) {
  document.documentElement.dataset.direccion = direccion
}

/**
 * Navega con View Transition y dirección. En navegadores sin la API,
 * react-router cambia la pantalla sin animación.
 */
export function useNavegar() {
  const navigate = useNavigate()
  return useCallback(
    (destino: To, direccion: Direccion = 'avanzar', reemplazar = false) => {
      marcarDireccion(direccion)
      void navigate(destino, { viewTransition: true, replace: reemplazar })
    },
    [navigate],
  )
}

/**
 * Cambia el estado dentro de una pantalla con View Transition (por ejemplo,
 * expandir una tarjeta). Sin la API, aplica el cambio de inmediato.
 */
export function transicionar(cambio: () => void, direccion: Direccion = 'lado') {
  if (!document.startViewTransition) {
    cambio()
    return
  }
  marcarDireccion(direccion)
  document.startViewTransition(() => flushSync(cambio))
}
