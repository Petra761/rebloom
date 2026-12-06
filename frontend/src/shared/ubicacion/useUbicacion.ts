import { useCallback, useState } from 'react'

export type EstadoUbicacion =
  | { estado: 'inicial' }
  | { estado: 'buscando' }
  | { estado: 'lista'; lat: number; lng: number }
  | { estado: 'error'; motivo: 'denegada' | 'no_disponible' | 'no_soportada' }

/**
 * Ubicación del teléfono con la geolocalización del navegador (centro de acopio, lote).
 * En el registro del centro es provisional: en el bloque del mapa se elige tocando el mapa.
 */
export function useUbicacion() {
  const [ubicacion, setUbicacion] = useState<EstadoUbicacion>({ estado: 'inicial' })

  const pedir = useCallback(() => {
    if (!('geolocation' in navigator)) {
      setUbicacion({ estado: 'error', motivo: 'no_soportada' })
      return
    }
    setUbicacion({ estado: 'buscando' })
    navigator.geolocation.getCurrentPosition(
      ({ coords }) =>
        setUbicacion({ estado: 'lista', lat: coords.latitude, lng: coords.longitude }),
      (e) =>
        setUbicacion({
          estado: 'error',
          motivo: e.code === e.PERMISSION_DENIED ? 'denegada' : 'no_disponible',
        }),
      { enableHighAccuracy: true, timeout: 15_000, maximumAge: 60_000 },
    )
  }, [])

  return { ubicacion, pedir }
}
