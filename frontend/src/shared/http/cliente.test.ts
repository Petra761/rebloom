import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { simularNavegador } from '../pruebas/entorno'

// La base local se reemplaza por tablas en memoria (Node no tiene IndexedDB).
const tablas = vi.hoisted(() => ({
  pendientes: new Map<string, unknown>(),
  lecturas: new Map<string, { ruta: string; datos: unknown; guardadoEn: number }>(),
}))
vi.mock('../offline/db', () => ({
  db: {
    pendientes: {
      put: async (p: { id: string }) => void tablas.pendientes.set(p.id, p),
      where: () => ({
        equals: (estado: string) => ({
          count: async () =>
            [...tablas.pendientes.values()].filter(
              (p) => (p as { estado: string }).estado === estado,
            ).length,
        }),
      }),
    },
    lecturas: {
      get: async (ruta: string) => tablas.lecturas.get(ruta),
      put: async (l: { ruta: string; datos: unknown; guardadoEn: number }) =>
        void tablas.lecturas.set(l.ruta, l),
    },
  },
  borrarDatosLocales: async () => {
    tablas.pendientes.clear()
    tablas.lecturas.clear()
  },
}))

const SESION = {
  token: 'abc',
  expiraEn: new Date(Date.now() + 3600_000).toISOString(),
  usuario: { id: 'u1', nombre: 'Pepe', rol: 'GENERATOR', idioma: 'es', centroId: null },
}

function respuestaJson(status: number, cuerpo: unknown) {
  return new Response(JSON.stringify(cuerpo), {
    status,
    headers: { 'Content-Type': 'application/json' },
  })
}

/** Carga el cliente contra un backend real (no simulado) y con sesión. */
async function cargar({ enLinea = true, conSesion = true } = {}) {
  vi.resetModules()
  vi.stubEnv('VITE_API_URL', 'http://api.test/')
  simularNavegador({ enLinea })
  vi.stubGlobal('window', { dispatchEvent: vi.fn() })
  const sesion = await import('../sesion/sesion')
  if (conSesion) await sesion.guardarSesion(SESION as never)
  const cliente = await import('./cliente')
  return { ...cliente, sesion }
}

describe('cliente HTTP', () => {
  beforeEach(() => {
    tablas.pendientes.clear()
    tablas.lecturas.clear()
  })
  afterEach(() => {
    vi.unstubAllEnvs()
    vi.unstubAllGlobals()
  })

  it('manda JSON con token, idioma e Idempotency-Key', async () => {
    const fetch = vi.fn(async () => respuestaJson(201, { id: 'l1' }))
    const { pedir } = await cargar()
    vi.stubGlobal('fetch', fetch)

    const r = await pedir({ metodo: 'POST', ruta: '/api/lotes', datos: { a: 1 }, id: 'clave-1' })

    expect(r).toEqual({ estado: 'enviado', id: 'clave-1', datos: { id: 'l1' } })
    const [url, init] = fetch.mock.calls[0] as unknown as [string, RequestInit]
    expect(url).toBe('http://api.test/api/lotes')
    const cabeceras = init.headers as Headers
    expect(cabeceras.get('Authorization')).toBe('Bearer abc')
    expect(cabeceras.get('Accept-Language')).toBe('es')
    expect(cabeceras.get('Idempotency-Key')).toBe('clave-1')
    expect(cabeceras.get('Content-Type')).toBe('application/json')
    expect(init.body).toBe('{"a":1}')
  })

  it('sin red guarda la escritura en la cola', async () => {
    const { pedir } = await cargar({ enLinea: false })
    const r = await pedir({ metodo: 'POST', ruta: '/api/reservas', datos: {}, id: 'r1' })
    expect(r).toEqual({ estado: 'pendiente', id: 'r1' })
    expect(tablas.pendientes.get('r1')).toMatchObject({
      ruta: '/api/reservas',
      cuerpo: { tipo: 'json', datos: {} },
    })
  })

  it('con acciones en cola, la siguiente espera su turno aunque haya red', async () => {
    const { pedir, enviar } = await cargar({ enLinea: false })
    await enviar({ metodo: 'POST', ruta: '/api/lotes/fotos', cuerpo: [], id: 'foto-1' })

    simularNavegador({ enLinea: true })
    const fetch = vi.fn(async () => respuestaJson(201, {}))
    vi.stubGlobal('fetch', fetch)
    const r = await pedir({ metodo: 'POST', ruta: '/api/lotes', datos: {}, id: 'lote-1' })

    expect(r).toEqual({ estado: 'pendiente', id: 'lote-1' })
    expect(fetch).not.toHaveBeenCalled()
    expect([...tablas.pendientes.keys()]).toEqual(['foto-1', 'lote-1'])
  })

  it('sin red no encola lo que no es encolable (entrar)', async () => {
    const { pedir } = await cargar({ enLinea: false, conSesion: false })
    const r = await pedir({ metodo: 'POST', ruta: '/api/auth/login', datos: {}, encolable: false })
    expect(r).toMatchObject({ estado: 'error', codigo: 'sin_conexion' })
    expect(tablas.pendientes.size).toBe(0)
  })

  it('un 4xx devuelve el código del ProblemDetails', async () => {
    const { pedir } = await cargar()
    vi.stubGlobal('fetch', async () => respuestaJson(409, { codigo: 'lote_no_disponible' }))
    const r = await pedir({ metodo: 'POST', ruta: '/api/reservas', datos: {} })
    expect(r).toMatchObject({ estado: 'error', codigo: 'lote_no_disponible' })
  })

  it('un 5xx de algo no encolable conserva el código del backend', async () => {
    const { enviar } = await cargar()
    vi.stubGlobal('fetch', async () => respuestaJson(503, { codigo: 'ia_no_disponible' }))
    const r = await enviar({
      metodo: 'POST',
      ruta: '/api/ia/transcripciones',
      cuerpo: [],
      encolable: false,
    })
    expect(r).toMatchObject({ estado: 'error', codigo: 'ia_no_disponible' })
    expect(tablas.pendientes.size).toBe(0)

    vi.stubGlobal('fetch', async () => new Response('Bad Gateway', { status: 502 }))
    const sinCodigo = await enviar({
      metodo: 'POST',
      ruta: '/api/ia/transcripciones',
      cuerpo: [],
      encolable: false,
    })
    expect(sinCodigo).toMatchObject({ estado: 'error', codigo: 'servidor_no_disponible' })
  })

  it('un 5xx de algo encolable lo guarda en la cola', async () => {
    const { pedir } = await cargar()
    vi.stubGlobal('fetch', async () => respuestaJson(503, { codigo: 'ia_no_disponible' }))
    const r = await pedir({ metodo: 'POST', ruta: '/api/lotes', datos: {}, id: 'lote-5' })
    expect(r).toEqual({ estado: 'pendiente', id: 'lote-5' })
    expect(tablas.pendientes.has('lote-5')).toBe(true)
  })

  it('guarda una copia de cada lectura y la usa si falla la red', async () => {
    const { leer } = await cargar()
    vi.stubGlobal('fetch', async () => respuestaJson(200, [{ id: 'c1' }]))
    const primera = await leer('/api/centros')
    expect(primera).toMatchObject({ estado: 'ok', desdeCopia: false, datos: [{ id: 'c1' }] })

    vi.stubGlobal('fetch', async () => {
      throw new TypeError('Failed to fetch')
    })
    const segunda = await leer('/api/centros')
    expect(segunda).toMatchObject({ estado: 'ok', desdeCopia: true, datos: [{ id: 'c1' }] })
  })

  it('sin red y sin copia, la lectura devuelve sin_conexion', async () => {
    const { leer } = await cargar({ enLinea: false })
    expect(await leer('/api/impacto')).toEqual({ estado: 'error', codigo: 'sin_conexion' })
  })

  it('un 401 con token cierra la sesión vencida', async () => {
    const { leer, sesion } = await cargar()
    vi.stubGlobal('fetch', async () => respuestaJson(401, { codigo: 'no_autenticado' }))
    const r = await leer('/api/auth/yo')
    expect(r).toEqual({ estado: 'error', codigo: 'no_autenticado' })
    expect(sesion.obtenerSesion()).toBeNull()
  })
})
