import { useCallback, useEffect, useRef, useState } from 'react'
import { transcribir } from '../api/lotes'

/*
 * Dictado: graba con MediaRecorder y el backend pasa el audio a texto
 * (POST /api/ia/transcripciones). El audio no se guarda en ningún lado.
 * Necesita red; sin ella la pantalla deshabilita el micrófono y queda el texto.
 */

/** Tope de cada grabación: muy por debajo de los 10 MB que acepta el backend. */
const MAX_SEGUNDOS = 60

/** Formatos que acepta el backend, en orden de preferencia (Safari solo graba mp4). */
const FORMATOS = ['audio/webm;codecs=opus', 'audio/webm', 'audio/mp4', 'audio/ogg;codecs=opus']

function formatoDeGrabacion(): string | undefined {
  return FORMATOS.find((f) => MediaRecorder.isTypeSupported(f))
}

/** Extensión del archivo: el backend reconoce el formato por ella. */
export function extensionDeAudio(tipo: string): string {
  if (tipo.includes('mp4')) return 'mp4'
  if (tipo.includes('ogg')) return 'ogg'
  if (tipo.includes('wav')) return 'wav'
  if (tipo.includes('mpeg')) return 'mp3'
  return 'webm'
}

export type ErrorDictado =
  'permiso' | 'sin_microfono' | 'sin_voz' | 'muy_largo' | 'ia' | 'red' | 'desconocido'

function errorDeCodigo(codigo: string): ErrorDictado {
  if (codigo === 'audio_muy_grande') return 'muy_largo'
  if (codigo === 'ia_no_disponible') return 'ia'
  if (codigo === 'sin_conexion' || codigo === 'servidor_no_disponible') return 'red'
  return 'desconocido'
}

function errorDeMicrofono(e: unknown): ErrorDictado {
  const nombre = e instanceof DOMException ? e.name : ''
  if (nombre === 'NotAllowedError' || nombre === 'SecurityError') return 'permiso'
  if (nombre === 'NotFoundError') return 'sin_microfono'
  return 'desconocido'
}

/**
 * @param alTranscribir recibe el texto dictado, ya revisable por el negocio.
 */
export function useDictado(idioma: 'es' | 'en', alTranscribir: (texto: string) => void) {
  const soportado =
    typeof navigator !== 'undefined' &&
    typeof navigator.mediaDevices?.getUserMedia === 'function' &&
    typeof MediaRecorder !== 'undefined'
  const [fase, setFase] = useState<'inactivo' | 'pidiendo' | 'grabando' | 'transcribiendo'>(
    'inactivo',
  )
  const [error, setError] = useState<ErrorDictado>()
  const grabadora = useRef<MediaRecorder | null>(null)
  const limite = useRef<number | undefined>(undefined)
  const cancelado = useRef(false)
  const avisar = useRef(alTranscribir)
  useEffect(() => {
    avisar.current = alTranscribir
  })

  const detener = useCallback(() => {
    if (grabadora.current?.state === 'recording') grabadora.current.stop()
  }, [])

  const iniciar = useCallback(async () => {
    setError(undefined)
    setFase('pidiendo')
    let flujo: MediaStream
    try {
      flujo = await navigator.mediaDevices.getUserMedia({ audio: true })
    } catch (e) {
      setFase('inactivo')
      setError(errorDeMicrofono(e))
      return
    }
    if (cancelado.current) {
      flujo.getTracks().forEach((pista) => pista.stop())
      return
    }

    const formato = formatoDeGrabacion()
    const g = new MediaRecorder(flujo, formato ? { mimeType: formato } : undefined)
    const trozos: Blob[] = []
    g.ondataavailable = (e) => {
      if (e.data.size > 0) trozos.push(e.data)
    }
    g.onstop = async () => {
      // Apaga el micrófono apenas termina la grabación.
      flujo.getTracks().forEach((pista) => pista.stop())
      window.clearTimeout(limite.current)
      grabadora.current = null
      if (cancelado.current) return

      const tipo = g.mimeType || formato || 'audio/webm'
      const audio = new Blob(trozos, { type: tipo })
      if (audio.size === 0) {
        setFase('inactivo')
        setError('sin_voz')
        return
      }
      setFase('transcribiendo')
      const r = await transcribir(audio, extensionDeAudio(tipo), idioma)
      if (cancelado.current) return
      setFase('inactivo')
      if (r.estado === 'error') setError(errorDeCodigo(r.codigo))
      else if (!r.texto.trim()) setError('sin_voz')
      else avisar.current(r.texto.trim())
    }

    grabadora.current = g
    g.start()
    setFase('grabando')
    limite.current = window.setTimeout(() => {
      if (g.state === 'recording') g.stop()
    }, MAX_SEGUNDOS * 1000)
  }, [idioma])

  // Al salir de la pantalla se corta el micrófono y se descarta lo grabado.
  useEffect(() => {
    cancelado.current = false
    return () => {
      cancelado.current = true
      if (grabadora.current?.state === 'recording') grabadora.current.stop()
    }
  }, [])

  return {
    soportado,
    escuchando: fase === 'grabando',
    ocupado: fase === 'pidiendo' || fase === 'transcribiendo',
    transcribiendo: fase === 'transcribiendo',
    error,
    iniciar,
    detener,
  }
}
