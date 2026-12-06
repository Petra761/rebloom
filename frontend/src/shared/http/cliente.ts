import { db, type CampoGuardado, type CuerpoGuardado, type Pendiente } from '../offline/db'
import { expirarSesion, obtenerToken } from '../sesion/sesion'
import { responderSimulado, tieneSimulacion } from '../simulado/simulado'
import { aFormData } from './formulario'

const API_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

/** Sin VITE_API_URL la app responde con datos simulados que respetan el contrato. */
export const MODO_SIMULADO = !API_URL

type Metodo = Pendiente['metodo'] | 'GET'

/** Evento que se emite al guardar algo en la cola. */
export const EVENTO_COLA = 'rebloom:cola'

/** Respuesta ya leída: estado HTTP y cuerpo JSON (null si no hay). */
export type Respuesta = { status: number; datos: unknown }

export type ResultadoEnvio<T> =
  | { estado: 'enviado'; id: string; datos: T }
  | { estado: 'pendiente'; id: string }
  /** Modo simulado sin respuesta preparada para esa ruta (por ejemplo, la foto). */
  | { estado: 'simulado'; id: string }
  | { estado: 'error'; id: string; codigo: string }

export type ResultadoLectura<T> =
  | {
      estado: 'ok'
      datos: T
      /** Cuándo se recibieron del servidor (ms desde epoch). */
      guardadoEn: number
      /** true si no hubo red y se muestra la última copia guardada. */
      desdeCopia: boolean
    }
  | { estado: 'error'; codigo: string }

/** Campos multipart para el simulador: los textos tal cual y de cada archivo, su nombre y tamaño. */
function camposSimulados(campos: CampoGuardado[]) {
  return Object.fromEntries(
    campos.map((c) => [
      c.nombre,
      typeof c.valor === 'string'
        ? c.valor
        : { nombreArchivo: c.nombreArchivo, tamano: c.valor.size, tipo: c.valor.type },
    ]),
  )
}

function codigoDe(r: Respuesta): string {
  const codigo = (r.datos as { codigo?: unknown } | null)?.codigo
  return typeof codigo === 'string' ? codigo : `http_${r.status}`
}

/**
 * Hace una llamada a la API (o al simulador). Pone el token, el idioma y,
 * en las escrituras, la Idempotency-Key. Devuelve 'red' si no hubo respuesta.
 * Un 401 con token significa que venció: se pide entrar de nuevo.
 */
export async function mandar(
  metodo: Metodo,
  ruta: string,
  cuerpo?: CuerpoGuardado,
  id?: string,
): Promise<Respuesta | 'red'> {
  const token = obtenerToken()
  let respuesta: Respuesta | 'red'

  if (MODO_SIMULADO) {
    const datos =
      cuerpo?.tipo === 'json'
        ? cuerpo.datos
        : cuerpo?.tipo === 'multipart'
          ? camposSimulados(cuerpo.campos)
          : undefined
    respuesta = await responderSimulado(metodo, ruta, datos, token, id)
  } else {
    const cabeceras = new Headers({ 'Accept-Language': document.documentElement.lang || 'es' })
    if (token) cabeceras.set('Authorization', `Bearer ${token}`)
    if (id) cabeceras.set('Idempotency-Key', id)
    let body: BodyInit | undefined
    if (cuerpo?.tipo === 'json') {
      cabeceras.set('Content-Type', 'application/json')
      body = JSON.stringify(cuerpo.datos)
    } else if (cuerpo?.tipo === 'multipart') {
      body = aFormData(cuerpo.campos)
    }

    try {
      const r = await fetch(`${API_URL}${ruta}`, { method: metodo, headers: cabeceras, body })
      const datos = r.status === 204 ? null : await r.json().catch(() => null)
      respuesta = { status: r.status, datos }
    } catch {
      respuesta = 'red'
    }
  }

  if (respuesta !== 'red' && respuesta.status === 401 && token) expirarSesion()
  return respuesta
}

type Escritura = {
  metodo: Pendiente['metodo']
  ruta: string
  cuerpo: CuerpoGuardado
  /** UUID de la acción; si no se da, se crea uno. Se usa como Idempotency-Key. */
  id?: string
  /** false para acciones que no esperan a la red (entrar, registrarse). */
  encolable?: boolean
}

async function escribir<T>({
  metodo,
  ruta,
  cuerpo,
  id = crypto.randomUUID(),
  encolable = true,
}: Escritura): Promise<ResultadoEnvio<T>> {
  if (MODO_SIMULADO && !tieneSimulacion(metodo, ruta)) return { estado: 'simulado', id }

  const encolar = async (codigoSiNo: string): Promise<ResultadoEnvio<T>> => {
    if (!encolable) return { estado: 'error', id, codigo: codigoSiNo }
    const ahora = Date.now()
    await db.pendientes.put({
      id,
      metodo,
      ruta,
      cuerpo,
      creadoEn: ahora,
      intentos: 0,
      proximoIntento: ahora,
      estado: 'pendiente',
    })
    // Avisa al sincronizador (escucha este evento) para que intente enviar.
    window.dispatchEvent(new Event(EVENTO_COLA))
    return { estado: 'pendiente', id }
  }

  if (!navigator.onLine) return encolar('sin_conexion')
  // Si ya hay acciones esperando, esta va detrás: así se respeta el orden
  // (por ejemplo, el lote nunca llega antes que su foto).
  if (encolable && (await db.pendientes.where('estado').equals('pendiente').count()) > 0)
    return encolar('sin_conexion')

  const r = await mandar(metodo, ruta, cuerpo, id)
  if (r === 'red') return encolar('servidor_no_disponible')
  if (r.status >= 200 && r.status < 300) return { estado: 'enviado', id, datos: r.datos as T }
  if (r.status >= 500) {
    if (encolable) return encolar('servidor_no_disponible')
    // Lo que no se encola conserva el código del backend (por ejemplo, 503 ia_no_disponible).
    const codigo = codigoDe(r)
    return {
      estado: 'error',
      id,
      codigo: codigo.startsWith('http_') ? 'servidor_no_disponible' : codigo,
    }
  }
  return { estado: 'error', id, codigo: codigoDe(r) }
}

/**
 * Envía una escritura multipart (fotos, audio).
 * - Sin red, fallo de red o 5xx: la guarda en la cola y responde "pendiente".
 *   Con encolable: false (por ejemplo, el audio a transcribir) responde "error".
 * - 4xx: responde "error" con el código del backend.
 */
export function enviar<T>(peticion: {
  metodo: Pendiente['metodo']
  ruta: string
  cuerpo: CampoGuardado[]
  id?: string
  encolable?: boolean
}): Promise<ResultadoEnvio<T>> {
  return escribir<T>({ ...peticion, cuerpo: { tipo: 'multipart', campos: peticion.cuerpo } })
}

/** Envía una escritura JSON. Mismas reglas que `enviar`; con encolable: false no usa la cola. */
export function pedir<T>(peticion: {
  metodo: Pendiente['metodo']
  ruta: string
  datos: unknown
  id?: string
  encolable?: boolean
}): Promise<ResultadoEnvio<T>> {
  const { datos, ...resto } = peticion
  return escribir<T>({ ...resto, cuerpo: { tipo: 'json', datos } })
}

/**
 * Lee datos (GET). Con respuesta guarda una copia; sin red o si el servidor
 * no responde, devuelve la última copia con su fecha.
 */
export async function leer<T>(ruta: string): Promise<ResultadoLectura<T>> {
  const copia = async (codigoSiNo: string): Promise<ResultadoLectura<T>> => {
    const guardada = await db.lecturas.get(ruta)
    return guardada
      ? {
          estado: 'ok',
          datos: guardada.datos as T,
          guardadoEn: guardada.guardadoEn,
          desdeCopia: true,
        }
      : { estado: 'error', codigo: codigoSiNo }
  }

  if (!navigator.onLine) return copia('sin_conexion')

  const r = await mandar('GET', ruta)
  if (r === 'red' || r.status >= 500) return copia('servidor_no_disponible')
  if (r.status >= 200 && r.status < 300) {
    const guardadoEn = Date.now()
    await db.lecturas.put({ ruta, datos: r.datos, guardadoEn })
    return { estado: 'ok', datos: r.datos as T, guardadoEn, desdeCopia: false }
  }
  return { estado: 'error', codigo: codigoDe(r) }
}

export { codigoDe }
