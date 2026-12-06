/*
 * Modo simulado: sin VITE_API_URL, el cliente HTTP responde desde aquí con datos
 * que respetan docs/arquitectura/contrato.md, para avanzar sin backend.
 * Las cuentas creadas se guardan en este navegador. Cada bloque suma sus rutas.
 */
import type { Respuesta } from '../http/cliente'
import {
  ajustes,
  aUsuario,
  buscarPorEmail,
  CLAVE_CUENTAS,
  cuentasCreadas,
  error,
  ROLES_DE_REGISTRO,
  sesionDe,
  texto,
  usuarioDelToken,
  type CuentaSimulada,
  type Manejador,
  type RutaSimulada,
} from './base'
import { RUTAS_LOTES } from './lotes'
import type { Rol } from '../sesion/sesion'

export { ajustes, CONTRASENA_DEMO, CUENTAS_DEMO } from './base'

const registrar: Manejador = ({ datos }) => {
  const d = (datos ?? {}) as Record<string, unknown>
  const centro = (d.centro ?? {}) as Record<string, unknown>
  const ubicacion = (centro.ubicacion ?? {}) as Record<string, unknown>
  const rol = d.rol as Rol

  const campos: string[] = []
  if (!texto(d.nombre)) campos.push('nombre')
  if (!/^[^\s@]+@[^\s@]+$/.test(texto(d.email))) campos.push('email')
  if (texto(d.contrasena).length < 8) campos.push('contrasena')
  if (!ROLES_DE_REGISTRO.includes(rol)) campos.push('rol')
  if (rol === 'COLLECTION_CENTER') {
    if (!texto(centro.nombre)) campos.push('centro.nombre')
    if (!texto(centro.zona)) campos.push('centro.zona')
    if (typeof ubicacion.lat !== 'number' || typeof ubicacion.lng !== 'number')
      campos.push('centro.ubicacion')
  }
  if (campos.length) return error(400, 'datos_invalidos', { campos })
  if (buscarPorEmail(texto(d.email))) return error(409, 'email_en_uso')

  const cuenta: CuentaSimulada = {
    id: crypto.randomUUID(),
    nombre: texto(d.nombre),
    email: texto(d.email),
    contrasena: texto(d.contrasena),
    rol,
    idioma: d.idioma === 'en' ? 'en' : 'es',
    centroId: rol === 'COLLECTION_CENTER' ? crypto.randomUUID() : null,
  }
  localStorage.setItem(CLAVE_CUENTAS, JSON.stringify([...cuentasCreadas(), cuenta]))
  return { status: 201, datos: sesionDe(cuenta) }
}

const entrar: Manejador = ({ datos }) => {
  const d = (datos ?? {}) as Record<string, unknown>
  const cuenta = buscarPorEmail(texto(d.email))
  if (!cuenta || cuenta.contrasena !== d.contrasena) return error(401, 'credenciales_invalidas')
  return { status: 200, datos: sesionDe(cuenta) }
}

const yo: Manejador = ({ token }) => {
  const cuenta = usuarioDelToken(token)
  return cuenta ? { status: 200, datos: aUsuario(cuenta) } : error(401, 'no_autenticado')
}

const RUTAS: RutaSimulada[] = [
  {
    metodo: 'GET',
    patron: /^\/api\/salud$/,
    manejar: () => ({ status: 200, datos: { estado: 'ok' } }),
  },
  { metodo: 'POST', patron: /^\/api\/auth\/registro$/, manejar: registrar },
  { metodo: 'POST', patron: /^\/api\/auth\/login$/, manejar: entrar },
  { metodo: 'GET', patron: /^\/api\/auth\/yo$/, manejar: yo },
  ...RUTAS_LOTES,
]

function buscar(metodo: string, ruta: string) {
  const camino = ruta.split('?')[0]
  for (const r of RUTAS) {
    const coincide = r.metodo === metodo && r.patron.exec(camino)
    if (coincide) return { ruta: r, params: coincide.slice(1) }
  }
  return undefined
}

/** true si el simulador sabe responder esa ruta. */
export function tieneSimulacion(metodo: string, ruta: string) {
  return buscar(metodo, ruta) !== undefined
}

/** Responde como lo haría la API, con una pequeña demora para que se vean los estados de carga. */
export async function responderSimulado(
  metodo: string,
  ruta: string,
  datos: unknown,
  token: string | null,
  id?: string,
): Promise<Respuesta> {
  const encontrada = buscar(metodo, ruta)
  const demora = encontrada?.ruta.demora?.() ?? ajustes.demoraMs
  if (demora > 0) await new Promise((fin) => setTimeout(fin, demora))
  if (!encontrada) return error(404, 'no_encontrado')
  // Copia del cuerpo, como si hubiera viajado por la red.
  const copia = datos === undefined ? undefined : structuredClone(datos)
  return encontrada.ruta.manejar({ datos: copia, token, params: encontrada.params, id })
}
