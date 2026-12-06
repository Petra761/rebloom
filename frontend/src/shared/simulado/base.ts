/* Piezas comunes del modo simulado: cuentas, errores y ajustes. */
import type { Respuesta } from '../http/cliente'
import type { Rol, Sesion, Usuario } from '../sesion/sesion'

export type Peticion = {
  datos: unknown
  token: string | null
  params: string[]
  /** Idempotency-Key de la escritura (en las fotos, es su id). */
  id?: string
}
export type Manejador = (p: Peticion) => Respuesta

export type RutaSimulada = {
  metodo: string
  patron: RegExp
  manejar: Manejador
  /** Demora propia (la IA tarda más que el resto). */
  demora?: () => number
}

export type CuentaSimulada = Usuario & { email: string; contrasena: string }

/** Contraseña de las cuentas de demostración. */
export const CONTRASENA_DEMO = 'demo1234'

/** Cuentas de demostración: las mismas que crea la semilla del backend (backend/Data/SemillaDatos.cs). */
export const CUENTAS_DEMO: readonly CuentaSimulada[] = [
  {
    id: '6f1c2a10-0000-4000-8000-000000000004',
    nombre: 'Administración ReBloom',
    email: 'admin@demo.bo',
    contrasena: CONTRASENA_DEMO,
    rol: 'ADMIN',
    idioma: 'es',
    centroId: null,
  },
  {
    id: '6f1c2a10-0000-4000-8000-000000000001',
    nombre: 'Tienda Demo',
    email: 'generador@demo.bo',
    contrasena: CONTRASENA_DEMO,
    rol: 'GENERATOR',
    idioma: 'es',
    centroId: null,
  },
  {
    id: '6f1c2a10-0000-4000-8000-000000000002',
    nombre: 'Reciclador Demo',
    email: 'reciclador@demo.bo',
    contrasena: CONTRASENA_DEMO,
    rol: 'RECYCLER',
    idioma: 'es',
    centroId: null,
  },
  {
    id: '6f1c2a10-0000-4000-8000-000000000003',
    nombre: 'Acopio Norte',
    email: 'centro@demo.bo',
    contrasena: CONTRASENA_DEMO,
    rol: 'COLLECTION_CENTER',
    idioma: 'es',
    centroId: '7a2d3b20-0000-4000-8000-000000000001',
  },
  {
    id: '6f1c2a10-0000-4000-8000-000000000005',
    nombre: 'Acopio Sur',
    email: 'centro2@demo.bo',
    contrasena: CONTRASENA_DEMO,
    rol: 'COLLECTION_CENTER',
    idioma: 'es',
    centroId: '7a2d3b20-0000-4000-8000-000000000002',
  },
]

/** Ajustes del simulador; las pruebas ponen la demora en 0. */
export const ajustes = { demoraMs: 600, demoraIaMs: 1800 }

export const CLAVE_CUENTAS = 'rebloom.simulado.cuentas'

export function cuentasCreadas(): CuentaSimulada[] {
  try {
    return JSON.parse(localStorage.getItem(CLAVE_CUENTAS) ?? '[]') as CuentaSimulada[]
  } catch {
    return []
  }
}

export function todasLasCuentas() {
  return [...CUENTAS_DEMO, ...cuentasCreadas()]
}

export function buscarPorEmail(email: string) {
  const buscado = email.trim().toLowerCase()
  return todasLasCuentas().find((c) => c.email.toLowerCase() === buscado)
}

export function aUsuario({ id, nombre, rol, idioma, centroId }: CuentaSimulada): Usuario {
  return { id, nombre, rol, idioma, centroId }
}

export function sesionDe(cuenta: CuentaSimulada): Sesion {
  return {
    token: `simulado.${cuenta.id}`,
    expiraEn: new Date(Date.now() + 24 * 3600_000).toISOString(),
    usuario: aUsuario(cuenta),
  }
}

export function error(status: number, codigo: string, detalle?: unknown): Respuesta {
  return { status, datos: { status, codigo, ...(detalle ? { detalle } : {}) } }
}

export function usuarioDelToken(token: string | null) {
  const id = token?.startsWith('simulado.') ? token.slice('simulado.'.length) : null
  return id ? todasLasCuentas().find((c) => c.id === id) : undefined
}

export const ROLES_DE_REGISTRO: Rol[] = ['GENERATOR', 'RECYCLER', 'COLLECTION_CENTER']
export const texto = (v: unknown) => (typeof v === 'string' ? v.trim() : '')

/** Usuario del token con el rol pedido, o el error que daría la API. */
export function exigirRol(token: string | null, rol: Rol): CuentaSimulada | Respuesta {
  const cuenta = usuarioDelToken(token)
  if (!cuenta) return error(401, 'no_autenticado')
  if (cuenta.rol !== rol) return error(403, 'sin_permiso')
  return cuenta
}

export function esRespuesta(v: CuentaSimulada | Respuesta): v is Respuesta {
  return 'status' in v
}

/** Lista guardada en este navegador (lotes, fotos...). */
export function leerLista<T>(clave: string): T[] {
  try {
    return JSON.parse(localStorage.getItem(clave) ?? '[]') as T[]
  } catch {
    return []
  }
}
