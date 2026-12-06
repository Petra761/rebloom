import { useCallback, useEffect, useRef, useState } from 'react'
import { aJpeg } from './imagen'

export type ErrorCamara = 'permiso' | 'sin_camara' | 'no_soportada' | 'desconocido'

export type EstadoCamara =
  | { tipo: 'inactiva' }
  | { tipo: 'pidiendo' }
  | { tipo: 'activa' }
  | { tipo: 'error'; error: ErrorCamara }

function traducirError(e: unknown): ErrorCamara {
  if (e instanceof DOMException) {
    if (e.name === 'NotAllowedError' || e.name === 'SecurityError') return 'permiso'
    if (e.name === 'NotFoundError' || e.name === 'OverconstrainedError') return 'sin_camara'
  }
  return 'desconocido'
}

// En contexto no seguro (http fuera de localhost) mediaDevices no existe.
function camaraSoportada() {
  return typeof navigator.mediaDevices?.getUserMedia === 'function'
}

export function useCamara() {
  const videoRef = useRef<HTMLVideoElement>(null)
  const flujoRef = useRef<MediaStream | null>(null)
  // Cada inicio o cierre cambia el turno: un flujo que llega tarde (por ejemplo,
  // tras salir de la pantalla) se apaga en vez de quedar con la cámara encendida.
  const turno = useRef(0)
  const [estado, setEstado] = useState<EstadoCamara>(() =>
    camaraSoportada() ? { tipo: 'inactiva' } : { tipo: 'error', error: 'no_soportada' },
  )

  const detener = useCallback(() => {
    turno.current++
    flujoRef.current?.getTracks().forEach((pista) => pista.stop())
    flujoRef.current = null
    if (videoRef.current) videoRef.current.srcObject = null
    setEstado((actual) => (actual.tipo === 'activa' ? { tipo: 'inactiva' } : actual))
  }, [])

  const iniciar = useCallback(async () => {
    if (!camaraSoportada()) {
      setEstado({ tipo: 'error', error: 'no_soportada' })
      return
    }
    const miTurno = ++turno.current
    setEstado({ tipo: 'pidiendo' })
    try {
      const flujo = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: { ideal: 'environment' } },
        audio: false,
      })
      if (miTurno !== turno.current) {
        flujo.getTracks().forEach((pista) => pista.stop())
        return
      }
      flujoRef.current?.getTracks().forEach((pista) => pista.stop())
      flujoRef.current = flujo
      if (videoRef.current) {
        videoRef.current.srcObject = flujo
        await videoRef.current.play()
      }
      setEstado({ tipo: 'activa' })
    } catch (e) {
      if (miTurno !== turno.current) return
      setEstado({ tipo: 'error', error: traducirError(e) })
    }
  }, [])

  /** Toma el cuadro actual del video como JPEG. */
  const capturar = useCallback(async () => {
    const video = videoRef.current
    if (!video || !video.videoWidth) throw new Error('La cámara no está activa')
    return aJpeg(video, video.videoWidth, video.videoHeight)
  }, [])

  // Libera la cámara al salir de la pantalla.
  useEffect(() => detener, [detener])

  return { videoRef, estado, iniciar, detener, capturar }
}
