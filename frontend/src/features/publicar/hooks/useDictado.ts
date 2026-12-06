import { useCallback, useEffect, useRef, useState } from 'react'

/*
 * Dictado con la API de voz del navegador (Web Speech API), sin dependencias.
 * En Chrome el audio lo procesa el servicio de voz de Google; por eso necesita red.
 * Donde no existe (por ejemplo, Firefox), el botón de dictar no se muestra.
 */

type ResultadoVoz = { isFinal: boolean; 0: { transcript: string } }
type EventoVoz = { resultIndex: number; results: ArrayLike<ResultadoVoz> }
type ErrorVoz = { error: string }

type Reconocedor = {
  lang: string
  continuous: boolean
  interimResults: boolean
  onresult: ((e: EventoVoz) => void) | null
  onerror: ((e: ErrorVoz) => void) | null
  onend: (() => void) | null
  start: () => void
  stop: () => void
  abort: () => void
}

type ConstructorReconocedor = new () => Reconocedor

function constructor(): ConstructorReconocedor | undefined {
  const w = window as unknown as {
    SpeechRecognition?: ConstructorReconocedor
    webkitSpeechRecognition?: ConstructorReconocedor
  }
  return w.SpeechRecognition ?? w.webkitSpeechRecognition
}

export type ErrorDictado = 'permiso' | 'red' | 'sin_voz' | 'desconocido'

/**
 * @param alCambiar recibe el texto completo (lo que había + lo dictado) mientras se habla.
 */
export function useDictado(idioma: 'es' | 'en', alCambiar: (texto: string) => void) {
  const soportado = typeof window !== 'undefined' && constructor() !== undefined
  const [escuchando, setEscuchando] = useState(false)
  const [error, setError] = useState<ErrorDictado>()
  const reconocedor = useRef<Reconocedor | null>(null)
  const avisar = useRef(alCambiar)
  useEffect(() => {
    avisar.current = alCambiar
  })

  const detener = useCallback(() => reconocedor.current?.stop(), [])

  const iniciar = useCallback(
    (textoPrevio: string) => {
      const Clase = constructor()
      if (!Clase) return
      const r = new Clase()
      r.lang = idioma === 'en' ? 'en-US' : 'es-BO'
      r.continuous = true
      r.interimResults = true
      const base = textoPrevio.trim() ? `${textoPrevio.trim()} ` : ''

      r.onresult = (e) => {
        let dicho = ''
        for (let i = 0; i < e.results.length; i++) dicho += e.results[i][0].transcript
        avisar.current(base + dicho.trimStart())
      }
      r.onerror = (e) => {
        setError(
          e.error === 'not-allowed' || e.error === 'service-not-allowed'
            ? 'permiso'
            : e.error === 'network'
              ? 'red'
              : e.error === 'no-speech'
                ? 'sin_voz'
                : 'desconocido',
        )
      }
      r.onend = () => {
        setEscuchando(false)
        reconocedor.current = null
      }

      setError(undefined)
      reconocedor.current = r
      r.start()
      setEscuchando(true)
    },
    [idioma],
  )

  // Al salir de la pantalla se corta el micrófono.
  useEffect(() => () => reconocedor.current?.abort(), [])

  return { soportado, escuchando, error, iniciar, detener }
}
