import { beforeEach, describe, expect, it } from 'vitest'
import { simularNavegador } from '../pruebas/entorno'
import type { Sesion } from '../sesion/sesion'
import { CLAVE_FORZAR_IA } from './lotes'
import { ajustes, CONTRASENA_DEMO, responderSimulado } from './simulado'

ajustes.demoraMs = 0
ajustes.demoraIaMs = 0

async function tokenDe(email: string) {
  const r = await responderSimulado(
    'POST',
    '/api/auth/login',
    { email, contrasena: CONTRASENA_DEMO },
    null,
  )
  return (r.datos as Sesion).token
}

const LOTE = {
  id: 'lote-1',
  fotoId: 'foto-1',
  clasificacionId: null,
  material: 'PET',
  contaminacion: 'NONE',
  descripcion: '3 bolsas de botellas',
  cantidad: { valor: 3, unidad: 'BAG' },
  kgDeclarados: null,
  ubicacion: { lat: -17.7833, lng: -63.1821 },
}

describe('simulador de lotes e IA', () => {
  let token: string
  beforeEach(async () => {
    simularNavegador()
    token = await tokenDe('generador@demo.bo')
  })

  const subirFoto = () => responderSimulado('POST', '/api/lotes/fotos', {}, token, 'foto-1')

  it('clasifica un texto por sus palabras y no inventa confianza', async () => {
    const r = await responderSimulado(
      'POST',
      '/api/ia/clasificaciones',
      { descripcion: 'tengo botellas algo sucias', idioma: 'es' },
      token,
    )
    expect(r.status).toBe(201)
    expect(r.datos).toMatchObject({ resultado: 'OK', material: 'PET', confianza: null })
  })

  it('un texto sin material reconocible devuelve UNRECOGNIZED', async () => {
    const r = await responderSimulado(
      'POST',
      '/api/ia/clasificaciones',
      { descripcion: 'cosas viejas', idioma: 'es' },
      token,
    )
    expect(r.datos).toMatchObject({ resultado: 'UNRECOGNIZED', material: 'UNKNOWN' })
  })

  it('se puede forzar que la IA no esté disponible', async () => {
    localStorage.setItem(CLAVE_FORZAR_IA, 'NO_DISPONIBLE')
    const r = await responderSimulado('POST', '/api/ia/clasificaciones', { fotoId: 'f1' }, token)
    expect(r).toMatchObject({ status: 503, datos: { codigo: 'ia_no_disponible' } })
  })

  it('crear un lote dos veces con la misma clave no lo duplica', async () => {
    await subirFoto()
    const primero = await responderSimulado('POST', '/api/lotes', LOTE, token)
    const segundo = await responderSimulado('POST', '/api/lotes', LOTE, token)
    expect(primero.status).toBe(201)
    expect(segundo.status).toBe(201)
    const mios = await responderSimulado('GET', '/api/lotes/mios', undefined, token)
    expect(mios.datos).toHaveLength(1)
  })

  it('rechaza un lote incompleto indicando los campos', async () => {
    const r = await responderSimulado(
      'POST',
      '/api/lotes',
      { ...LOTE, fotoId: null, material: 'ORO', ubicacion: {} },
      token,
    )
    expect(r).toMatchObject({
      status: 400,
      datos: {
        codigo: 'datos_invalidos',
        detalle: { campos: ['fotoId', 'material', 'ubicacion'] },
      },
    })
  })

  it('como el backend, un lote cuya foto no llegó responde 404', async () => {
    const r = await responderSimulado('POST', '/api/lotes', LOTE, token)
    expect(r).toMatchObject({ status: 404, datos: { codigo: 'no_encontrado' } })
  })

  it('transcribe el audio dictado en el idioma pedido', async () => {
    const audio = { nombreArchivo: 'voz.webm', tamano: 2048, tipo: 'audio/webm' }
    const r = await responderSimulado(
      'POST',
      '/api/ia/transcripciones',
      { audio, idioma: 'en' },
      token,
    )
    expect(r.status).toBe(200)
    expect(r.datos).toMatchObject({ idioma: 'en', texto: expect.stringMatching(/bottles/) })
  })

  it('rechaza un audio de más de 10 MB', async () => {
    const audio = { nombreArchivo: 'voz.webm', tamano: 11 * 1024 * 1024, tipo: 'audio/webm' }
    const r = await responderSimulado(
      'POST',
      '/api/ia/transcripciones',
      { audio, idioma: 'es' },
      token,
    )
    expect(r).toMatchObject({ status: 413, datos: { codigo: 'audio_muy_grande' } })
  })

  it('un reciclador no puede publicar lotes', async () => {
    const otro = await tokenDe('reciclador@demo.bo')
    const r = await responderSimulado('POST', '/api/lotes', LOTE, otro)
    expect(r.status).toBe(403)
  })
})
