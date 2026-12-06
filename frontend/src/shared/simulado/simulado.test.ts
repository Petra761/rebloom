import { beforeEach, describe, expect, it } from 'vitest'
import { simularNavegador } from '../pruebas/entorno'
import type { Sesion } from '../sesion/sesion'
import { ajustes, CONTRASENA_DEMO, responderSimulado } from './simulado'

ajustes.demoraMs = 0

const entrar = (email: string, contrasena: string) =>
  responderSimulado('POST', '/api/auth/login', { email, contrasena }, null)

describe('simulador de autenticación', () => {
  beforeEach(() => simularNavegador())

  it('entra con una cuenta de demostración y devuelve un SesionDto', async () => {
    const r = await entrar('Reciclador@demo.bo', CONTRASENA_DEMO)
    expect(r.status).toBe(200)
    const sesion = r.datos as Sesion
    expect(sesion.usuario.rol).toBe('RECYCLER')
    expect(Date.parse(sesion.expiraEn)).toBeGreaterThan(Date.now())
  })

  it('rechaza una contraseña incorrecta con credenciales_invalidas', async () => {
    const r = await entrar('generador@demo.bo', 'otra-clave')
    expect(r).toMatchObject({ status: 401, datos: { codigo: 'credenciales_invalidas' } })
  })

  it('registra una cuenta y luego puede entrar con ella', async () => {
    const registro = await responderSimulado(
      'POST',
      '/api/auth/registro',
      { nombre: 'Kiosco Ana', email: 'ana@demo.bo', contrasena: '12345678', rol: 'GENERATOR' },
      null,
    )
    expect(registro.status).toBe(201)
    expect((await entrar('ana@demo.bo', '12345678')).status).toBe(200)
  })

  it('no permite repetir un correo', async () => {
    const r = await responderSimulado(
      'POST',
      '/api/auth/registro',
      { nombre: 'Otro', email: 'generador@demo.bo', contrasena: '12345678', rol: 'RECYCLER' },
      null,
    )
    expect(r).toMatchObject({ status: 409, datos: { codigo: 'email_en_uso' } })
  })

  it('exige los datos del centro a un centro de acopio', async () => {
    const r = await responderSimulado(
      'POST',
      '/api/auth/registro',
      {
        nombre: 'Acopio Sur',
        email: 'sur@demo.bo',
        contrasena: '12345678',
        rol: 'COLLECTION_CENTER',
        centro: { nombre: 'Acopio Sur', zona: 'Plan 3000' },
      },
      null,
    )
    expect(r).toMatchObject({
      status: 400,
      datos: { codigo: 'datos_invalidos', detalle: { campos: ['centro.ubicacion'] } },
    })
  })

  it('responde quién es el usuario del token', async () => {
    const { token } = (await entrar('centro@demo.bo', CONTRASENA_DEMO)).datos as Sesion
    const r = await responderSimulado('GET', '/api/auth/yo', undefined, token)
    expect(r).toMatchObject({ status: 200, datos: { rol: 'COLLECTION_CENTER' } })
    expect((await responderSimulado('GET', '/api/auth/yo', undefined, null)).status).toBe(401)
  })
})
